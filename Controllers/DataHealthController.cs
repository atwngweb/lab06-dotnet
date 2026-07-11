using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniBookstoreCatalogMVC.Services;

namespace MiniBookstoreCatalogMVC.Controllers
{
    // Lab06 (Bước 7): trang quản trị nội bộ, hiển thị chi tiết tình trạng dữ liệu/DB
    // -> giới hạn chỉ Admin xem được (không public vì có thể lộ thông tin vận hành nội bộ).
    [Authorize(Roles = "Admin")]
    public class DataHealthController : Controller
    {
        private readonly IDataHealthService _dataHealthService;

        public DataHealthController(IDataHealthService dataHealthService)
        {
            _dataHealthService = dataHealthService;
        }

        // GET: /DataHealth
        public async Task<IActionResult> Index()
        {
            var model = await _dataHealthService.GetHealthAsync();
            return View(model);
        }
    }
}
