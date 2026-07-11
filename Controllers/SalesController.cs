using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniBookstoreCatalogMVC.Services;
using MiniBookstoreCatalogMVC.ViewModels;

namespace MiniBookstoreCatalogMVC.Controllers
{
    // Lab06: xem lịch sử bán (History) cho Admin/Staff; tạo Sale (Create, có transaction
    // trừ tồn kho) chỉ dành cho Admin.
    [Authorize(Policy = "CanViewBook")]
    public class SalesController : Controller
    {
        private readonly ISaleService _saleService;
        private readonly IBookService _bookService;
        private readonly IAuditLogService _auditLogService;

        public SalesController(ISaleService saleService, IBookService bookService, IAuditLogService auditLogService)
        {
            _saleService = saleService;
            _bookService = bookService;
            _auditLogService = auditLogService;
        }

        // GET: /Sales/Create
        [HttpGet]
        [Authorize(Policy = "CanManageBook")]
        public async Task<IActionResult> Create()
        {
            var books = await _bookService.GetAllBooksAsync();
            var model = new SaleCreateViewModel
            {
                BookOptions = books.Select(b => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = b.Id.ToString(),
                    Text = $"{b.Title} (còn {b.QuantityInStock})"
                }).ToList()
            };
            return View(model);
        }

        // POST: /Sales/Create — Transaction: Create Sale -> Create SaleItem -> Decrease Stock -> Commit
        [HttpPost]
        [Authorize(Policy = "CanManageBook")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SaleCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var books = await _bookService.GetAllBooksAsync();
                model.BookOptions = books.Select(b => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = b.Id.ToString(),
                    Text = $"{b.Title} (còn {b.QuantityInStock})"
                }).ToList();
                return View(model);
            }

            try
            {
                await _saleService.CreateSaleAsync(model);
                await _auditLogService.LogAsync("CreateSale", "Sale", model.BookId.ToString(), "Success");
                TempData["Success"] = "Tạo đơn bán thành công!";
                return RedirectToAction(nameof(History));
            }
            catch (InvalidOperationException ex)
            {
                // Rollback đã xảy ra trong Service -> hiển thị thông báo lỗi cho người dùng
                await _auditLogService.LogAsync("CreateSale", "Sale", model.BookId.ToString(), "Failed", note: ex.Message);
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Create));
            }
        }

        // GET: /Sales/History
        public async Task<IActionResult> History()
        {
            var history = await _saleService.GetSaleHistoryAsync();
            return View(history);
        }
    }
}
