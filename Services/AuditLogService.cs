using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MiniBookstoreCatalogMVC.Data;
using MiniBookstoreCatalogMVC.Models;
using MiniBookstoreCatalogMVC.ViewModels;

namespace MiniBookstoreCatalogMVC.Services
{
    public class AuditLogService : IAuditLogService
    {
        private readonly BookStoreDbContext _db;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<AuditLogService> _logger;

        public AuditLogService(
            BookStoreDbContext db,
            IHttpContextAccessor httpContextAccessor,
            ILogger<AuditLogService> logger)
        {
            _db = db;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        public async Task LogAsync(string action, string entityName, string? entityId, string result,
            string? userName = null, string? note = null)
        {
            var httpContext = _httpContextAccessor.HttpContext;

            var resolvedUserName = userName
                ?? httpContext?.User?.Identity?.Name
                ?? "Anonymous";

            var entry = new AuditLog
            {
                Action = action,
                EntityName = entityName,
                EntityId = entityId,
                UserName = resolvedUserName,
                IpAddress = httpContext?.Connection?.RemoteIpAddress?.ToString(),
                Result = result,
                CreatedAt = DateTime.UtcNow,
                Note = note
            };

            _db.AuditLogs.Add(entry);

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // Ghi AuditLog không được phép làm request chính thất bại (vd: tạo Sale
                // vẫn phải thành công dù ghi audit log gặp lỗi tạm thời) -> chỉ log kỹ thuật
                // qua Serilog, KHÔNG throw lại.
                _logger.LogError(ex, "Không thể ghi AuditLog cho action {Action}", action);
            }
        }

        // Feature 3 (Câu 2): tìm kiếm kết hợp nhiều điều kiện. Toàn bộ điều kiện dùng LINQ
        // (Where/Contains) do EF Core dịch sang SQL tham số hóa - KHÔNG có chuỗi SQL nào được
        // nối tay ở đây. AsNoTracking() vì đây thuần là truy vấn chỉ đọc để hiển thị.
        public async Task<List<AuditLogEntryViewModel>> SearchAsync(AuditLogSearchViewModel filter)
        {
            var query = _db.AuditLogs.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.UserName))
                query = query.Where(a => a.UserName.Contains(filter.UserName));

            if (!string.IsNullOrWhiteSpace(filter.ActionType))
                query = query.Where(a => a.Action == filter.ActionType);

            if (!string.IsNullOrWhiteSpace(filter.Result))
                query = query.Where(a => a.Result == filter.Result);

            if (filter.FromDate.HasValue)
                query = query.Where(a => a.CreatedAt >= filter.FromDate.Value.Date);

            if (filter.ToDate.HasValue)
                // Lấy trọn ngày ToDate (đến 23:59:59) thay vì chỉ tới 00:00 của ngày đó.
                query = query.Where(a => a.CreatedAt < filter.ToDate.Value.Date.AddDays(1));

            return await query
                .OrderByDescending(a => a.CreatedAt)
                .Take(200)
                .Select(a => new AuditLogEntryViewModel
                {
                    Id = a.Id,
                    Action = a.Action,
                    EntityName = a.EntityName,
                    EntityId = a.EntityId,
                    UserName = a.UserName,
                    IpAddress = a.IpAddress,
                    Result = a.Result,
                    CreatedAt = a.CreatedAt,
                    Note = a.Note
                })
                .ToListAsync();
        }

        // Feature 3 (Câu 2): dùng chung 1 mốc "hôm nay" (UTC) cho cả 3 số liệu để nhất quán.
        private static readonly string[] SensitiveActions =
        {
            "Login", "Register", "CreateBook", "EditBook", "SoftDeleteBook", "RestoreBook",
            "AdjustStock", "ReplaceBookCover", "CreateSale"
        };

        public async Task<SecurityDashboardStatsViewModel> GetSecurityStatsAsync()
        {
            var todayStart = DateTime.UtcNow.Date;
            var tomorrowStart = todayStart.AddDays(1);

            var baseQuery = _db.AuditLogs.AsNoTracking()
                .Where(a => a.CreatedAt >= todayStart && a.CreatedAt < tomorrowStart);

            var accessDenied = await baseQuery.CountAsync(a => a.Action == "AccessDenied");

            var sensitive = await baseQuery.CountAsync(a => SensitiveActions.Contains(a.Action));

            var rejectedUploads = await baseQuery.CountAsync(
                a => a.Action == "ReplaceBookCover" && a.Result == "Failed");

            return new SecurityDashboardStatsViewModel
            {
                AccessDeniedTodayCount = accessDenied,
                SensitiveActionsTodayCount = sensitive,
                RejectedUploadsTodayCount = rejectedUploads
            };
        }
    }
}
