using MiniBookstoreCatalogMVC.ViewModels;

namespace MiniBookstoreCatalogMVC.Services
{
    // Lab06: ghi AuditLog xuống bảng DB thật (thay thế đọc file log Serilog cũ).
    public interface IAuditLogService
    {
        // userName: truyền rõ khi muốn ghi đè (vd: Login lấy từ Form vì lúc đó
        // HttpContext.User CHƯA đăng nhập xong); nếu để null sẽ tự lấy từ HttpContext hiện tại.
        Task LogAsync(string action, string entityName, string? entityId, string result,
            string? userName = null, string? note = null);

        // Feature 3 (Câu 2): tìm kiếm AuditLog theo nhiều điều kiện kết hợp (LINQ, AsNoTracking).
        Task<List<AuditLogEntryViewModel>> SearchAsync(AuditLogSearchViewModel filter);

        // Feature 3 (Câu 2): số liệu bảo mật cho Dashboard (chỉ Admin xem).
        Task<SecurityDashboardStatsViewModel> GetSecurityStatsAsync();
    }
}
