using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniBookstoreCatalogMVC.Services;
using MiniBookstoreCatalogMVC.ViewModels;

namespace MiniBookstoreCatalogMVC.Controllers
{
    // Controller CHỈ gọi Service, không query DbContext, không new Repository, không xử lý business.
    // Lab06: class-level yêu cầu policy CanViewBook (Admin + Staff); các action làm thay đổi
    // dữ liệu (Create/Edit/Delete/Restore) gắn thêm CanManageBook (chỉ Admin).
    [Authorize(Policy = "CanViewBook")]
    public class BooksController : Controller
    {
        private readonly IBookService _bookService;
        private readonly IGenreService _genreService;
        private readonly IPublisherService _publisherService;
        private readonly IFileUploadService _fileUploadService;
        private readonly IAuditLogService _auditLogService;

        public BooksController(
            IBookService bookService,
            IGenreService genreService,
            IPublisherService publisherService,
            IFileUploadService fileUploadService,
            IAuditLogService auditLogService)
        {
            _bookService = bookService;
            _genreService = genreService;
            _publisherService = publisherService;
            _fileUploadService = fileUploadService;
            _auditLogService = auditLogService;
        }

        // GET: /Books
        public async Task<IActionResult> Index()
        {
            var books = await _bookService.GetAllBooksAsync();
            return View(books);
        }

        // GET: /Books/Detail/1
        public async Task<IActionResult> Detail(int id)
        {
            var book = await _bookService.GetBookDetailAsync(id);
            if (book == null)
                return View("NotFound");

            return View(book);
        }

        // GET: /Books/Create
        [HttpGet]
        [Authorize(Policy = "CanManageBook")]
        public async Task<IActionResult> Create()
        {
            var model = new BookCreateViewModel
            {
                GenreOptions = await _genreService.GetGenreOptionsAsync(),
                PublisherOptions = await _publisherService.GetPublisherOptionsAsync()
            };
            return View(model);
        }

        // POST: /Books/Create
        [HttpPost]
        [Authorize(Policy = "CanManageBook")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.GenreOptions = await _genreService.GetGenreOptionsAsync();
                model.PublisherOptions = await _publisherService.GetPublisherOptionsAsync();
                return View(model);
            }

            try
            {
                await _bookService.CreateAsync(model);
                await _auditLogService.LogAsync("CreateBook", "Book", model.BookCode, "Success");
            }
            catch (InvalidOperationException ex)
            {
                await _auditLogService.LogAsync("CreateBook", "Book", model.BookCode, "Failed", note: ex.Message);
                ModelState.AddModelError(nameof(model.BookCode), ex.Message);
                model.GenreOptions = await _genreService.GetGenreOptionsAsync();
                model.PublisherOptions = await _publisherService.GetPublisherOptionsAsync();
                return View(model);
            }

            TempData["SuccessMessage"] = $"Đã thêm sách '{model.Title}' thành công!";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Books/Edit/1
        [HttpGet]
        [Authorize(Policy = "CanManageBook")]
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _bookService.GetEditAsync(id);
            if (model == null)
                return View("NotFound");

            model.GenreOptions = await _genreService.GetGenreOptionsAsync();
            model.PublisherOptions = await _publisherService.GetPublisherOptionsAsync();
            return View(model);
        }

        // POST: /Books/Edit/1
        [HttpPost]
        [Authorize(Policy = "CanManageBook")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BookEditViewModel model)
        {
            if (id != model.Id)
                return View("NotFound");

            if (!ModelState.IsValid)
            {
                model.GenreOptions = await _genreService.GetGenreOptionsAsync();
                model.PublisherOptions = await _publisherService.GetPublisherOptionsAsync();
                return View(model);
            }

            try
            {
                var updated = await _bookService.UpdateAsync(model);
                if (!updated)
                    return View("NotFound");

                await _auditLogService.LogAsync("EditBook", "Book", model.Id.ToString(), "Success");
            }
            catch (InvalidOperationException ex)
            {
                await _auditLogService.LogAsync("EditBook", "Book", model.Id.ToString(), "Failed", note: ex.Message);
                ModelState.AddModelError(nameof(model.BookCode), ex.Message);
                model.GenreOptions = await _genreService.GetGenreOptionsAsync();
                model.PublisherOptions = await _publisherService.GetPublisherOptionsAsync();
                return View(model);
            }
            catch (DbUpdateConcurrencyException)
            {
                await _auditLogService.LogAsync("EditBook", "Book", model.Id.ToString(), "Failed", note: "Concurrency conflict");
                ModelState.AddModelError(string.Empty,
                    "Dữ liệu đã được người khác cập nhật trong lúc bạn đang sửa. Vui lòng tải lại trang và thử lại.");
                model.GenreOptions = await _genreService.GetGenreOptionsAsync();
                model.PublisherOptions = await _publisherService.GetPublisherOptionsAsync();
                return View(model);
            }

            TempData["SuccessMessage"] = $"Đã cập nhật sách '{model.Title}' thành công!";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Books/Delete/1 - trang xác nhận, KHÔNG xóa ngay
        [HttpGet]
        [Authorize(Policy = "CanManageBook")]
        public async Task<IActionResult> Delete(int id)
        {
            var model = await _bookService.GetDeleteConfirmAsync(id);
            if (model == null)
                return View("NotFound");

            return View(model);
        }

        // POST: /Books/Delete/1 - soft delete thật sự
        [HttpPost, ActionName("Delete")]
        [Authorize(Policy = "CanManageBook")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var deleted = await _bookService.SoftDeleteAsync(id);
            if (!deleted)
                return View("NotFound");

            await _auditLogService.LogAsync("SoftDeleteBook", "Book", id.ToString(), "Success");
            TempData["SuccessMessage"] = "Đã chuyển sách vào Thùng rác.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Books/Trash - danh sách sách đã xóa mềm
        [HttpGet]
        [Authorize(Policy = "CanManageBook")]
        public async Task<IActionResult> Trash()
        {
            var trashedBooks = await _bookService.GetTrashAsync();
            return View(trashedBooks);
        }

        // POST: /Books/Restore/1
        [HttpPost]
        [Authorize(Policy = "CanManageBook")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restore(int id)
        {
            var restored = await _bookService.RestoreAsync(id);
            if (!restored)
                return View("NotFound");

            await _auditLogService.LogAsync("RestoreBook", "Book", id.ToString(), "Success");
            TempData["SuccessMessage"] = "Đã khôi phục sách thành công.";
            return RedirectToAction(nameof(Trash));
        }

        // POST: /Books/UploadCover/1 (Lab06 - Bước 12 / Feature 2 - Câu 2: thay ảnh an toàn)
        // Thứ tự bắt buộc: (1) validate + lưu file MỚI ra đĩa với tên ngẫu nhiên
        //                  (2) cập nhật DB trỏ sang ảnh mới
        //                  (3) CHỈ SAU KHI (2) thành công mới xóa file CŨ.
        // Nếu (1) thất bại -> chưa đụng gì tới DB/ảnh cũ, sách vẫn giữ nguyên ảnh cũ.
        // Nếu (2) thất bại (vd. sách đã bị xóa) -> xóa file MỚI vừa lưu (tránh rác), ảnh cũ (nếu
        // sách còn tồn tại) không bị đụng tới vì chưa từng bị xóa.
        [HttpPost]
        [Authorize(Policy = "CanUploadBookCover")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadCover(int id, IFormFile? coverFile)
        {
            if (coverFile == null)
            {
                await _auditLogService.LogAsync("ReplaceBookCover", "Book", id.ToString(), "Failed", note: "Không có file được gửi lên.");
                TempData["Error"] = "Vui lòng chọn một file ảnh.";
                return RedirectToAction(nameof(Detail), new { id });
            }

            // Bước 1: validate whitelist extension + size limit + đổi tên file ngẫu nhiên
            // (KHÔNG dùng coverFile.FileName gốc) - toàn bộ nằm trong FileUploadService.
            var (success, newRelativePath, errorMessage) = await _fileUploadService.UploadBookCoverAsync(coverFile);
            if (!success || newRelativePath == null)
            {
                // File không hợp lệ (.exe, quá 2MB...) -> KHÔNG đụng gì tới ảnh cũ, báo lỗi rõ ràng.
                await _auditLogService.LogAsync("ReplaceBookCover", "Book", id.ToString(), "Failed", note: errorMessage);
                TempData["Error"] = errorMessage;
                return RedirectToAction(nameof(Detail), new { id });
            }

            // Bước 2: cập nhật DB trỏ sang ảnh mới, lấy lại đường dẫn ảnh CŨ để dọn dẹp sau.
            var (updated, oldCoverImageUrl) = await _bookService.ReplaceCoverImageAsync(id, newRelativePath);
            if (!updated)
            {
                // Sách không tồn tại (vd. vừa bị Admin khác xóa) -> DB CHƯA đổi gì -> xóa file MỚI
                // vừa lưu để tránh rác ổ đĩa, giữ nguyên báo lỗi 404.
                _fileUploadService.DeletePhysicalCover(newRelativePath);
                await _auditLogService.LogAsync("ReplaceBookCover", "Book", id.ToString(), "Failed", note: "Không tìm thấy sách.");
                return View("NotFound");
            }

            // Bước 3: DB đã cập nhật thành công -> giờ mới an toàn để xóa ảnh CŨ (best-effort,
            // không làm hỏng request nếu xóa thất bại - xem FileUploadService.DeletePhysicalCover).
            _fileUploadService.DeletePhysicalCover(oldCoverImageUrl);

            await _auditLogService.LogAsync("ReplaceBookCover", "Book", id.ToString(), "Success",
                note: oldCoverImageUrl == null ? "Ảnh đầu tiên" : $"Thay thế ảnh cũ: {oldCoverImageUrl}");
            TempData["SuccessMessage"] = "Đã cập nhật ảnh bìa sách thành công.";
            return RedirectToAction(nameof(Detail), new { id });
        }

        // GET: /Books/Search?keyword=...&stockStatus=low  (Feature 1: >= 2 điều kiện kết hợp)
        [HttpGet]
        public async Task<IActionResult> Search(SearchBookViewModel model)
        {
            model.GenreOptions = await _genreService.GetGenreOptionsAsync();

            bool hasFilter = !string.IsNullOrWhiteSpace(model.Keyword)
                        || model.GenreId.HasValue
                        || model.MinPrice.HasValue
                        || !string.IsNullOrWhiteSpace(model.StockStatus);

            if (hasFilter)
            {
                model.Results = await _bookService.SearchAsync(model.Keyword, model.GenreId, model.MinPrice, model.StockStatus);
            }

            return View(model);
        }

        // GET: /Books/Filter  (Feature 2)
        [HttpGet]
        public async Task<IActionResult> Filter(BookFilterViewModel model)
        {
            model.GenreOptions = await _genreService.GetGenreOptionsAsync();
            model.PublisherOptions = await _publisherService.GetPublisherOptionsAsync();
            model.Results = await _bookService.FilterAsync(model);
            return View(model);
        }

        // GET: /Books/AdjustStock/1  (Feature 2 Lab05 / Feature 1 Câu2)
        // Feature 1 (Câu 2): CanAdjustStock cho phép cả Admin lẫn Staff — TÁCH RIÊNG khỏi
        // CanManageBook (chỉ Admin) vốn dùng cho Create/Edit (sửa giá)/Delete/Restore.
        [HttpGet]
        [Authorize(Policy = "CanAdjustStock")]
        public async Task<IActionResult> AdjustStock(int id)
        {
            var model = await _bookService.GetAdjustStockAsync(id);
            if (model == null)
                return View("NotFound");

            return View(model);
        }

        // POST: /Books/AdjustStock/1  (Feature 2)
        // Form chỉ nhận AdjustmentAmount + RowVersion - KHÔNG cho sửa field khác (over-posting
        // được chặn vì BookAdjustStockViewModel không có field nào khác ngoài các field hiển thị).
        [HttpPost]
        [Authorize(Policy = "CanAdjustStock")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdjustStock(int id, BookAdjustStockViewModel model)
        {
            if (id != model.Id)
                return View("NotFound");

            if (!ModelState.IsValid)
            {
                await ReloadAdjustStockDisplayFieldsAsync(model);
                return View(model);
            }

            try
            {
                var adjusted = await _bookService.AdjustStockAsync(model);
                if (!adjusted)
                    return View("NotFound");

                // Feature 1 (Câu 2): ghi audit log THÀNH CÔNG kèm delta để tra soát ai đã
                // nhập/xuất kho bao nhiêu — quan trọng vì giờ cả Staff cũng có quyền này.
                await _auditLogService.LogAsync("AdjustStock", "Book", model.Id.ToString(), "Success",
                    note: $"Delta={model.AdjustmentAmount:+#;-#;0}");
            }
            catch (InvalidOperationException ex)
            {
                await _auditLogService.LogAsync("AdjustStock", "Book", model.Id.ToString(), "Failed", note: ex.Message);
                ModelState.AddModelError(nameof(model.AdjustmentAmount), ex.Message);
                await ReloadAdjustStockDisplayFieldsAsync(model);
                return View(model);
            }
            catch (DbUpdateConcurrencyException)
            {
                await _auditLogService.LogAsync("AdjustStock", "Book", model.Id.ToString(), "Failed",
                    note: "Concurrency conflict");
                ModelState.AddModelError(string.Empty,
                    "Dữ liệu đã được người khác cập nhật trong lúc bạn đang điều chỉnh. Vui lòng tải lại trang và thử lại.");
                await ReloadAdjustStockDisplayFieldsAsync(model);
                return View(model);
            }

            TempData["SuccessMessage"] = $"Đã điều chỉnh tồn kho sách '{model.Title}' thành công.";
            return RedirectToAction(nameof(Detail), new { id });
        }

        // Sau khi lỗi validation/concurrency, nạp lại CurrentQuantityInStock + RowVersion MỚI
        // NHẤT từ DB để hiển thị đúng số liệu thật (không dùng dữ liệu cũ trên Form đã submit lỗi).
        private async Task ReloadAdjustStockDisplayFieldsAsync(BookAdjustStockViewModel model)
        {
            var fresh = await _bookService.GetAdjustStockAsync(model.Id);
            if (fresh == null) return;

            model.BookCode = fresh.BookCode;
            model.Title = fresh.Title;
            model.CurrentQuantityInStock = fresh.CurrentQuantityInStock;
            model.RowVersion = fresh.RowVersion;
        }

        // GET: /Books/Stats
        public async Task<IActionResult> Stats()
        {
            var viewModel = await _bookService.GetStatsAsync();
            return View(viewModel);
        }

        // GET: /Books/Welcome — demo Content()
        public IActionResult Welcome()
        {
            return Content("Chào mừng đến với Mini Bookstore Catalog MVC!");
        }

        // GET: /Books/BookJson — demo Json()
        public async Task<IActionResult> BookJson()
        {
            var books = await _bookService.GetAllBooksAsync();
            return Json(books.Select(b => new { b.Id, b.Title, b.Author, b.Price, b.QuantityInStock }));
        }

        // GET: /Books/GoToStats — demo RedirectToAction()
        public IActionResult GoToStats() => RedirectToAction(nameof(Stats));

        // GET: /Books/Force404 — demo NotFound()
        public IActionResult Force404() => NotFound("Trang này không tồn tại (demo NotFound).");
    }
}
