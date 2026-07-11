using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniBookstoreCatalogMVC.Services;
using MiniBookstoreCatalogMVC.ViewModels;

namespace MiniBookstoreCatalogMVC.Controllers
{
    // Lab06: AuditLogsController đọc từ bảng AuditLog thật trong DB. Chỉ Admin mới được xem.
    // Feature 3 (Câu 2): hỗ trợ lọc theo UserName/Action/Result/khoảng ngày.
    [Authorize(Policy = "CanViewAuditLog")]
    public class AuditLogsController : Controller
    {
        private readonly IAuditLogService _auditLogService;

        // Danh sách Action cố định để đổ vào dropdown lọc - tránh gõ tự do sai chính tả.
        private static readonly string[] KnownActions =
        {
            "Login", "Logout", "Register", "AccessDenied",
            "CreateBook", "EditBook", "SoftDeleteBook", "RestoreBook",
            "AdjustStock", "ReplaceBookCover", "CreateSale"
        };

        public AuditLogsController(IAuditLogService auditLogService)
        {
            _auditLogService = auditLogService;
        }

        // GET: /AuditLogs?UserName=...&Action=...&Result=...&FromDate=...&ToDate=...
        // Toàn bộ query string được Model Binding tự động vào AuditLogSearchViewModel.
        public async Task<IActionResult> Index(AuditLogSearchViewModel filter)
        {
            filter.ActionOptions = KnownActions.ToList();
            filter.Results = await _auditLogService.SearchAsync(filter);
            return View(filter);
        }
    }
}
