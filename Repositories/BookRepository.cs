using Microsoft.EntityFrameworkCore;
using MiniBookstoreCatalogMVC.Data;
using MiniBookstoreCatalogMVC.Models;

namespace MiniBookstoreCatalogMVC.Repositories
{
    // Repository chỉ chứa truy vấn dữ liệu thuần túy (Data Access).
    // KHÔNG chứa business rule (ví dụ: không tự tính low-stock ở đây, việc đó thuộc về Service).
    public class BookRepository : IBookRepository
    {
        private readonly BookStoreDbContext _context;

        public BookRepository(BookStoreDbContext context)
        {
            _context = context;
        }

        // Book List -> chỉ hiển thị, dùng AsNoTracking để giảm chi phí Change Tracker
        public async Task<List<Book>> GetAllAsync()
            => await _context.Books
                .AsNoTracking()
                .Include(b => b.Genre)
                .Include(b => b.Publisher)
                .OrderBy(b => b.Title)
                .ToListAsync();

        // Book Detail -> chỉ hiển thị -> AsNoTracking
        public async Task<Book?> GetByIdAsync(int id)
            => await _context.Books
                .AsNoTracking()
                .Include(b => b.Genre)
                .Include(b => b.Publisher)
                .FirstOrDefaultAsync(b => b.Id == id);

        // Book Edit / Stock Update -> CÓ tracking vì sau đó Service sẽ thay đổi thuộc tính
        // rồi gọi SaveChangesAsync; EF cần theo dõi entity để biết cột nào đã đổi.
        public async Task<Book?> GetByIdForUpdateAsync(int id)
            => await _context.Books
                .Include(b => b.Genre)
                .Include(b => b.Publisher)
                .FirstOrDefaultAsync(b => b.Id == id);

        // Feature 1: kết hợp >= 2 điều kiện (keyword + tình trạng tồn kho) trên cùng 1 query.
        // AsNoTracking() vì đây là truy vấn chỉ đọc. Toàn bộ điều kiện dùng LINQ Where với
        // tham số đã được EF Core parameterize -> KHÔNG nối chuỗi SQL thô từ input người dùng.
        // Global Query Filter (!IsDeleted) tự động áp dụng nên kết quả luôn chỉ gồm sách đang
        // hoạt động (IsDeleted = false), không cần lọc thủ công thêm ở đây.
        public async Task<List<Book>> SearchAsync(string? keyword, int? genreId, decimal? minPrice,
            int? minQuantity = null, int? maxQuantity = null)
        {
            var query = _context.Books
                .AsNoTracking()
                .Include(b => b.Genre)
                .Include(b => b.Publisher)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
                query = query.Where(b =>
                    b.BookCode.Contains(keyword) ||
                    b.Title.Contains(keyword) ||
                    b.Author.Contains(keyword));

            if (genreId.HasValue)
                query = query.Where(b => b.GenreId == genreId.Value);

            if (minPrice.HasValue)
                query = query.Where(b => b.Price >= minPrice.Value);

            // Biên số tồn kho (minQuantity/maxQuantity) do BookService tính sẵn từ StockStatus.
            if (minQuantity.HasValue)
                query = query.Where(b => b.QuantityInStock >= minQuantity.Value);

            if (maxQuantity.HasValue)
                query = query.Where(b => b.QuantityInStock <= maxQuantity.Value);

            return await query.OrderBy(b => b.Title).ToListAsync();
        }

        // Feature 2 - Books/Filter: Repository -> AsNoTracking -> Service -> ViewModel
        public async Task<List<Book>> FilterAsync(int? genreId, int? publisherId, decimal? minPrice, decimal? maxPrice)
        {
            var query = _context.Books
                .AsNoTracking()
                .Include(b => b.Genre)
                .Include(b => b.Publisher)
                .AsQueryable();

            if (genreId.HasValue)
                query = query.Where(b => b.GenreId == genreId.Value);

            if (publisherId.HasValue)
                query = query.Where(b => b.PublisherId == publisherId.Value);

            if (minPrice.HasValue)
                query = query.Where(b => b.Price >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(b => b.Price <= maxPrice.Value);

            return await query.OrderBy(b => b.Title).ToListAsync();
        }

        // Lab05: dùng IgnoreQueryFilters() vì unique index BookCode trên DB áp dụng cho
        // TOÀN BỘ bảng (kể cả Book đã soft-delete) - nếu chỉ AnyAsync bình thường (có Global
        // Query Filter !IsDeleted), code sẽ "tưởng" BookCode chưa tồn tại rồi cho Create/Update
        // đi tiếp, và SaveChangesAsync() sẽ ném DbUpdateException do vi phạm unique index thật.
        public async Task<bool> BookCodeExistsAsync(string bookCode, int? excludeId = null)
            => await _context.Books
                .IgnoreQueryFilters()
                .AnyAsync(b => b.BookCode == bookCode && (!excludeId.HasValue || b.Id != excludeId.Value));

        public async Task AddAsync(Book book)
            => await _context.Books.AddAsync(book);

        public void Update(Book book)
            => _context.Books.Update(book);

        public async Task<int> SaveChangesAsync()
            => await _context.SaveChangesAsync();

        // ── Lab05: Soft Delete / Trash / Concurrency ───────────────────────

        public async Task<List<Book>> GetTrashAsync()
            => await _context.Books
                .IgnoreQueryFilters()
                .Where(b => b.IsDeleted)
                .AsNoTracking()
                .OrderByDescending(b => b.DeletedAt)
                .ToListAsync();

        public async Task<Book?> GetDeletedByIdForUpdateAsync(int id)
            => await _context.Books
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(b => b.Id == id && b.IsDeleted);

        public void SetOriginalRowVersion(Book book, byte[] rowVersion)
            => _context.Entry(book).Property(b => b.RowVersion).OriginalValue = rowVersion;
    }
}
