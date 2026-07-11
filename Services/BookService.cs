using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MiniBookstoreCatalogMVC.Models;
using MiniBookstoreCatalogMVC.Options;
using MiniBookstoreCatalogMVC.Repositories;
using MiniBookstoreCatalogMVC.ViewModels;
using System.IO;

namespace MiniBookstoreCatalogMVC.Services
{
    // Toàn bộ business logic của Book nằm ở đây. Controller không truy vấn Repository trực tiếp.
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;
        private readonly BookStoreSettings _settings;
        private readonly ILogger<BookService> _logger;

        public BookService(
            IBookRepository bookRepository,
            IOptions<BookStoreSettings> settings,
            ILogger<BookService> logger)
        {
            _bookRepository = bookRepository;
            _settings = settings.Value; // Options Pattern - không đọc Configuration["..."] trực tiếp
            _logger = logger;
        }

        public async Task<List<BookListItemViewModel>> GetAllBooksAsync()
        {
            var books = await _bookRepository.GetAllAsync();
            return books.Select(MapToListItem).ToList();
        }

        public async Task<BookDetailViewModel?> GetBookDetailAsync(int id)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            if (book == null) return null;

            return new BookDetailViewModel
            {
                Id = book.Id,
                BookCode = book.BookCode,
                ISBN = book.ISBN,
                Title = book.Title,
                Author = book.Author,
                GenreName = book.Genre?.Name ?? string.Empty,
                PublisherName = book.Publisher?.Name ?? string.Empty,
                Price = book.Price,
                QuantityInStock = book.QuantityInStock,
                PublishedYear = book.PublishedYear,
                LastUpdated = book.UpdatedAt ?? book.CreatedAt,
                IsLowStock = book.QuantityInStock > 0 && book.QuantityInStock < _settings.LowStockThreshold,
                CoverImageUrl = book.CoverImageUrl
            };
        }

        // Lab06 (Bước 12): gán CoverImageUrl sau khi FileUploadService lưu file thành công.
        // Trả về false nếu không tìm thấy sách (đã bị xóa mềm hoặc không tồn tại).
        public async Task<bool> SetCoverImageAsync(int id, string coverImageUrl)
        {
            var book = await _bookRepository.GetByIdForUpdateAsync(id);
            if (book == null) return false;

            book.CoverImageUrl = coverImageUrl;
            book.UpdatedAt = DateTime.Now;
            _bookRepository.Update(book);
            await _bookRepository.SaveChangesAsync();
            return true;
        }

        // Feature 2 (Câu 2): thay ảnh bìa - trả kèm CoverImageUrl CŨ để Controller xóa file vật
        // lý cũ SAU KHI transaction DB này đã commit thành công (không xóa trước, tránh mất ảnh
        // nếu SaveChangesAsync thất bại giữa chừng).
        public async Task<(bool Success, string? OldCoverImageUrl)> ReplaceCoverImageAsync(int id, string newCoverImageUrl)
        {
            var book = await _bookRepository.GetByIdForUpdateAsync(id);
            if (book == null) return (false, null);

            var oldUrl = book.CoverImageUrl;
            book.CoverImageUrl = newCoverImageUrl;
            book.UpdatedAt = DateTime.Now;
            _bookRepository.Update(book);
            await _bookRepository.SaveChangesAsync();
            return (true, oldUrl);
        }

        // Feature 1: quy đổi stockStatus ("out" | "low" | "in") -> biên số (minQuantity/maxQuantity)
        // dựa trên LowStockThreshold (Options Pattern) - business rule nằm ở Service, không phải
        // Repository. "out" = hết hàng (0). "low" = sắp hết (0 < qty < threshold), đồng nhất với
        // IsLowStock ở MapToListItem/GetLowStockBooksAsync. "in" = đủ hàng (qty >= threshold).
        public async Task<List<BookListItemViewModel>> SearchAsync(string? keyword, int? genreId, decimal? minPrice, string? stockStatus = null)
        {
            int? minQuantity = null;
            int? maxQuantity = null;

            switch (stockStatus?.Trim().ToLowerInvariant())
            {
                case "out":
                    minQuantity = 0;
                    maxQuantity = 0;
                    break;
                case "low":
                    minQuantity = 1;
                    maxQuantity = Math.Max(_settings.LowStockThreshold - 1, 0);
                    break;
                case "in":
                    minQuantity = _settings.LowStockThreshold;
                    break;
                // null/"" hoặc giá trị lạ khác -> không lọc theo tồn kho (coi như "Tất cả")
            }

            var books = await _bookRepository.SearchAsync(keyword, genreId, minPrice, minQuantity, maxQuantity);
            _logger.LogInformation(
                "Search Book: keyword={Keyword}, genreId={GenreId}, minPrice={MinPrice}, stockStatus={StockStatus} -> {Count} kết quả",
                keyword, genreId, minPrice, stockStatus, books.Count);

            return books.Select(MapToListItem).ToList();
        }

        // Feature 2: Books/Filter -> Repository (AsNoTracking) -> Service -> ViewModel
        public async Task<List<BookListItemViewModel>> FilterAsync(BookFilterViewModel filter)
        {
            var books = await _bookRepository.FilterAsync(
                filter.GenreId, filter.PublisherId, filter.MinPrice, filter.MaxPrice);

            return books.Select(MapToListItem).ToList();
        }

        public async Task CreateAsync(BookCreateViewModel model)
        {
            // Business rule: BookCode phải duy nhất -> kiểm tra ở Service, không phải ở Controller
            if (await _bookRepository.BookCodeExistsAsync(model.BookCode))
            {
                _logger.LogWarning("Create thất bại: BookCode {BookCode} đã tồn tại", model.BookCode);
                throw new InvalidOperationException($"BookCode '{model.BookCode}' đã tồn tại.");
            }

            var now = DateTime.Now;
            var book = new Book
            {
                BookCode = model.BookCode,
                ISBN = model.ISBN,
                Title = model.Title,
                Author = model.Author,
                Price = model.Price,
                QuantityInStock = model.QuantityInStock,
                PublishedYear = model.PublishedYear,
                GenreId = model.GenreId,
                PublisherId = model.PublisherId,
                CreatedAt = now,
                UpdatedAt = now,
                IsDeleted = false
            };

            await _bookRepository.AddAsync(book);
            await _bookRepository.SaveChangesAsync();

            _logger.LogInformation("Đã tạo Book {BookCode} - {Title} (Id={BookId})", book.BookCode, book.Title, book.Id);
        }

        public async Task<int> GetTotalBooksAsync()
            => (await _bookRepository.GetAllAsync()).Count;

        public async Task<int> GetTotalStockAsync()
            => (await _bookRepository.GetAllAsync()).Sum(b => b.QuantityInStock);

        public async Task<List<BookListItemViewModel>> GetOutOfStockBooksAsync()
        {
            var books = await _bookRepository.GetAllAsync();
            return books.Where(b => b.QuantityInStock == 0).Select(MapToListItem).ToList();
        }

        // Ngưỡng LowStockThreshold lấy từ Options Pattern (appsettings.json), KHÔNG hardcode số 5.
        public async Task<List<BookListItemViewModel>> GetLowStockBooksAsync()
        {
            var books = await _bookRepository.GetAllAsync();
            return books
                .Where(b => b.QuantityInStock > 0 && b.QuantityInStock < _settings.LowStockThreshold)
                .Select(MapToListItem)
                .ToList();
        }

        public async Task<BookStatsViewModel> GetStatsAsync()
        {
            var books = await _bookRepository.GetAllAsync();

            return new BookStatsViewModel
            {
                TotalBooks = books.Count,
                TotalStock = books.Sum(b => b.QuantityInStock),
                OutOfStockCount = books.Count(b => b.QuantityInStock == 0),
                LowStockCount = books.Count(b => b.QuantityInStock > 0 && b.QuantityInStock < _settings.LowStockThreshold),
                OutOfStockBooks = books.Where(b => b.QuantityInStock == 0).Select(MapToListItem).ToList(),
                LowStockBooks = books.Where(b => b.QuantityInStock > 0 && b.QuantityInStock < _settings.LowStockThreshold).Select(MapToListItem).ToList()
            };
        }

        // ── Lab05: Edit / Soft Delete / Trash / Restore ─────────────────────

        public async Task<BookEditViewModel?> GetEditAsync(int id)
        {
            var book = await _bookRepository.GetByIdForUpdateAsync(id);
            if (book == null) return null;

            return new BookEditViewModel
            {
                Id = book.Id,
                BookCode = book.BookCode,
                ISBN = book.ISBN,
                Title = book.Title,
                Author = book.Author,
                Price = book.Price,
                QuantityInStock = book.QuantityInStock,
                PublishedYear = book.PublishedYear,
                GenreId = book.GenreId,
                PublisherId = book.PublisherId,
                RowVersion = Convert.ToBase64String(book.RowVersion)
            };
        }

        // Trả về false nếu không tìm thấy Book (đã bị xóa/không tồn tại) - Controller sẽ trả NotFound.
        // Ném DbUpdateConcurrencyException nếu RowVersion trên Form không khớp DB hiện tại -
        // Controller bắt exception này để hiển thị "Dữ liệu đã được người khác cập nhật...".
        public async Task<bool> UpdateAsync(BookEditViewModel model)
        {
            var book = await _bookRepository.GetByIdForUpdateAsync(model.Id);
            if (book == null)
            {
                _logger.LogWarning("Edit thất bại: không tìm thấy Book Id={BookId}", model.Id);
                return false;
            }

            // Business rule: BookCode phải duy nhất, bỏ qua chính bản ghi đang sửa
            if (await _bookRepository.BookCodeExistsAsync(model.BookCode, model.Id))
            {
                _logger.LogWarning("Edit thất bại: BookCode {BookCode} đã tồn tại (Id={BookId})", model.BookCode, model.Id);
                throw new InvalidOperationException($"BookCode '{model.BookCode}' đã tồn tại.");
            }

            book.BookCode = model.BookCode;
            book.ISBN = model.ISBN;
            book.Title = model.Title;
            book.Author = model.Author;
            book.Price = model.Price;
            book.QuantityInStock = model.QuantityInStock;
            book.PublishedYear = model.PublishedYear;
            book.GenreId = model.GenreId;
            book.PublisherId = model.PublisherId;
            book.UpdatedAt = DateTime.Now;

            // Gán OriginalValue = RowVersion mà Form đã mang theo (giá trị lúc mở trang Edit).
            // Nếu người khác đã lưu bản ghi này trước, giá trị hiện tại trong DB sẽ khác ->
            // SaveChangesAsync() ném DbUpdateConcurrencyException.
            _bookRepository.SetOriginalRowVersion(book, Convert.FromBase64String(model.RowVersion));
            _bookRepository.Update(book);

            try
            {
                await _bookRepository.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.LogWarning(ex, "Edit xung đột concurrency cho Book Id={BookId}", model.Id);
                throw;
            }

            _logger.LogInformation("Đã cập nhật Book {BookCode} (Id={BookId})", book.BookCode, book.Id);
            return true;
        }

        // ── Feature 2: điều chỉnh nhanh số lượng tồn kho (không qua form Edit đầy đủ) ─────

        public async Task<BookAdjustStockViewModel?> GetAdjustStockAsync(int id)
        {
            // Dùng GetByIdForUpdateAsync (có tracking) vì bước POST sau đó cần Update entity
            // này; GET cũng lấy cùng nguồn dữ liệu để RowVersion trả về luôn khớp với DB hiện tại.
            var book = await _bookRepository.GetByIdForUpdateAsync(id);
            if (book == null) return null;

            return new BookAdjustStockViewModel
            {
                Id = book.Id,
                BookCode = book.BookCode,
                Title = book.Title,
                CurrentQuantityInStock = book.QuantityInStock,
                RowVersion = Convert.ToBase64String(book.RowVersion)
            };
        }

        // Trả về false nếu không tìm thấy Book (đã bị xóa/không tồn tại).
        // Ném InvalidOperationException nếu (tồn kho hiện tại + delta) < 0.
        // Ném DbUpdateConcurrencyException nếu RowVersion trên Form không khớp DB hiện tại
        // (ví dụ: 2 tab cùng điều chỉnh 1 sách) - Controller bắt exception để hiển thị lỗi.
        public async Task<bool> AdjustStockAsync(BookAdjustStockViewModel model)
        {
            var book = await _bookRepository.GetByIdForUpdateAsync(model.Id);
            if (book == null)
            {
                _logger.LogWarning("AdjustStock thất bại: không tìm thấy Book Id={BookId}", model.Id);
                return false;
            }

            var newQuantity = book.QuantityInStock + model.AdjustmentAmount;
            if (newQuantity < 0)
            {
                _logger.LogWarning(
                    "AdjustStock bị chặn (âm kho): Book Id={BookId}, hiện tại={Current}, delta={Delta}, kết quả={New}",
                    model.Id, book.QuantityInStock, model.AdjustmentAmount, newQuantity);
                throw new InvalidOperationException(
                    $"Không thể điều chỉnh: tồn kho hiện tại là {book.QuantityInStock}, " +
                    $"sau khi thay đổi {model.AdjustmentAmount:+#;-#;0} sẽ thành {newQuantity} (âm kho, không hợp lệ).");
            }

            book.QuantityInStock = newQuantity;
            book.UpdatedAt = DateTime.Now;

            // Gán OriginalValue = RowVersion mà Form đã mang theo (giá trị lúc mở trang
            // AdjustStock). Nếu người khác đã lưu bản ghi này trước, SaveChangesAsync() sẽ ném
            // DbUpdateConcurrencyException - đúng cơ chế Optimistic Concurrency như Edit.
            _bookRepository.SetOriginalRowVersion(book, Convert.FromBase64String(model.RowVersion));
            _bookRepository.Update(book);

            try
            {
                await _bookRepository.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.LogWarning(ex, "AdjustStock xung đột concurrency cho Book Id={BookId}", model.Id);
                throw;
            }

            _logger.LogInformation(
                "Đã điều chỉnh tồn kho Book {BookCode} (Id={BookId}): delta={Delta:+#;-#;0} -> tồn kho mới={NewQuantity}",
                book.BookCode, book.Id, model.AdjustmentAmount, newQuantity);
            return true;
        }

        public async Task<BookDeleteViewModel?> GetDeleteConfirmAsync(int id)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            if (book == null) return null;

            return new BookDeleteViewModel
            {
                Id = book.Id,
                BookCode = book.BookCode,
                Title = book.Title,
                Author = book.Author,
                Price = book.Price,
                QuantityInStock = book.QuantityInStock
            };
        }

        public async Task<bool> SoftDeleteAsync(int id)
        {
            var book = await _bookRepository.GetByIdForUpdateAsync(id);
            if (book == null)
            {
                _logger.LogWarning("SoftDelete thất bại: không tìm thấy Book Id={BookId}", id);
                return false;
            }

            var now = DateTime.Now;
            book.IsDeleted = true;
            book.DeletedAt = now;
            book.UpdatedAt = now;

            _bookRepository.Update(book);
            await _bookRepository.SaveChangesAsync();

            _logger.LogWarning("Đã xóa mềm Book {BookCode} (Id={BookId})", book.BookCode, book.Id);
            return true;
        }

        public async Task<List<BookTrashItemViewModel>> GetTrashAsync()
        {
            var books = await _bookRepository.GetTrashAsync();
            return books.Select(b => new BookTrashItemViewModel
            {
                Id = b.Id,
                BookCode = b.BookCode,
                Title = b.Title,
                Author = b.Author,
                DeletedAt = b.DeletedAt
            }).ToList();
        }

        public async Task<bool> RestoreAsync(int id)
        {
            var book = await _bookRepository.GetDeletedByIdForUpdateAsync(id);
            if (book == null)
            {
                _logger.LogWarning("Restore thất bại: không tìm thấy Book đã xóa Id={BookId}", id);
                return false;
            }

            book.IsDeleted = false;
            book.DeletedAt = null;
            book.UpdatedAt = DateTime.Now;

            _bookRepository.Update(book);
            await _bookRepository.SaveChangesAsync();

            _logger.LogInformation("Đã khôi phục Book {BookCode} (Id={BookId})", book.BookCode, book.Id);
            return true;
        }

        public async Task<DashboardViewModel> GetDashboardStatsAsync()
        {
            var activeBooks = await _bookRepository.GetAllAsync();
            var trashedBooks = await _bookRepository.GetTrashAsync();

            return new DashboardViewModel
            {
                ActiveBooks = activeBooks.Count,
                DeletedBooks = trashedBooks.Count,
                TotalBooks = activeBooks.Count + trashedBooks.Count,
                LogLinesToday = CountTodayLogLines()
            };
        }

        // Lab05: đếm số dòng trong file log Serilog của ngày hôm nay (approximate observability,
        // không cần bảng DB riêng cho log). Nếu chưa có log hôm nay (app mới khởi động) -> trả 0.
        private static int CountTodayLogLines()
        {
            try
            {
                var fileName = $"logs/lab05-{DateTime.Now:yyyyMMdd}.txt";
                if (!File.Exists(fileName)) return 0;

                // FileShare.ReadWrite: đọc được đồng thời với Serilog đang ghi (sink đã bật shared: true)
                using var stream = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var reader = new StreamReader(stream);
                return reader.ReadToEnd().Split('\n', StringSplitOptions.RemoveEmptyEntries).Length;
            }
            catch
            {
                return 0;
            }
        }

        private BookListItemViewModel MapToListItem(Book b) => new()
        {
            Id = b.Id,
            BookCode = b.BookCode,
            Title = b.Title,
            Author = b.Author,
            GenreName = b.Genre?.Name ?? string.Empty,
            PublisherName = b.Publisher?.Name ?? string.Empty,
            Price = b.Price,
            QuantityInStock = b.QuantityInStock,
            IsOutOfStock = b.QuantityInStock == 0,
            IsLowStock = b.QuantityInStock > 0 && b.QuantityInStock < _settings.LowStockThreshold
        };
    }
}
