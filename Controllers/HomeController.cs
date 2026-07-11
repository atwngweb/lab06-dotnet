using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniBookstoreCatalogMVC.Models;
using MiniBookstoreCatalogMVC.Services;
using System.Diagnostics;

namespace MiniBookstoreCatalogMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly IBookService _bookService;
        private readonly IAuditLogService _auditLogService;

        public HomeController(IBookService bookService, IAuditLogService auditLogService)
        {
            _bookService = bookService;
            _auditLogService = auditLogService;
        }

        // GET: /  hoặc  /Home/Index
        // Trang chủ giới thiệu hệ thống + Dashboard tổng quan (Lab05).
        // Lab06: yêu cầu đăng nhập (Bước 7) - Anonymous gõ "/" sẽ bị redirect về /Account/Login.
        [Authorize]
        public async Task<IActionResult> Index()
        {
            var dashboard = await _bookService.GetDashboardStatsAsync();

            // Feature 3 (Câu 2): số liệu bảo mật CHỈ tính và hiển thị cho Admin - Staff/User
            // không cần (và không nên) thấy số liệu AccessDenied/upload bị từ chối của người khác.
            if (User.IsInRole("Admin"))
            {
                dashboard.SecurityStats = await _auditLogService.GetSecurityStatsAsync();
            }

            return View(dashboard);
        }

        // GET: /Home/StatusCode?code=404 - render lại khi có mã lỗi HTTP không kèm exception
        // (UseStatusCodePagesWithReExecute trong Program.cs). KHÔNG lộ chi tiết kỹ thuật.
        // Đặt tên khác StatusCode() vì ControllerBase đã có sẵn method StatusCode(int) (helper
        // trả về HTTP status code) - trùng tên sẽ che khuất (hide) method gốc, gây warning CS0114.
        // [Route] vẫn giữ đúng URL "/Home/StatusCode" như Program.cs đã cấu hình.
        [AllowAnonymous]
        [Route("/Home/StatusCode")]
        public IActionResult ShowStatusCode(int code)
        {
            ViewData["Code"] = code;
            return View("StatusCode");
        }

        [AllowAnonymous]
        public IActionResult Privacy()
        {
            return View();
        }

        // Lab05: điểm đến của app.UseExceptionHandler("/Home/Error") khi Production.
        // Không hiển thị stack trace / connection string - chỉ hiển thị RequestId để tra log.
        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
