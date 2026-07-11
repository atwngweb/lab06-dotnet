using MiniBookstoreCatalogMVC.Models;

namespace MiniBookstoreCatalogMVC.Repositories
{
    public interface IBookRepository
    {
        // Đọc danh sách / chi tiết -> AsNoTracking (không cần theo dõi thay đổi)
        Task<List<Book>> GetAllAsync();
        Task<Book?> GetByIdAsync(int id);

        // Đọc để CHỈNH SỬA (Edit / Stock update) -> có Tracking để EF theo dõi thay đổi entity
        Task<Book?> GetByIdForUpdateAsync(int id);

        // Feature 1 (demo Lab05 nâng cao): thêm minQuantity/maxQuantity để lọc theo tình trạng
        // tồn kho (StockStatus). Repository CHỈ nhận biên số đã tính sẵn, KHÔNG tự biết
        // "low stock" nghĩa là gì (đó là business rule -> BookService quyết định biên số).
        Task<List<Book>> SearchAsync(string? keyword, int? genreId, decimal? minPrice,
            int? minQuantity = null, int? maxQuantity = null);

        Task<List<Book>> FilterAsync(int? genreId, int? publisherId, decimal? minPrice, decimal? maxPrice);

        // Lab05: excludeId dùng khi Edit - kiểm tra trùng BookCode với CÁC sách KHÁC, bỏ qua chính nó.
        // Dùng IgnoreQueryFilters() bên trong vì unique index trên DB áp dụng cho cả Book đã soft-delete.
        Task<bool> BookCodeExistsAsync(string bookCode, int? excludeId = null);

        Task AddAsync(Book book);

        void Update(Book book);

        Task<int> SaveChangesAsync();

        // ── Lab05: Soft Delete / Trash / Concurrency ───────────────────────
        // Soft Delete dùng lại GetByIdForUpdateAsync() đã có (Book cần xóa vẫn đang
        // IsDeleted = false nên Global Query Filter chưa loại nó ra).

        // Trash: chỉ lấy Book ĐÃ xóa mềm, bỏ qua Global Query Filter
        Task<List<Book>> GetTrashAsync();

        // Restore: cần tracking + bỏ qua Global Query Filter (vì Book đang IsDeleted = true,
        // nếu không IgnoreQueryFilters() thì sẽ không tìm thấy)
        Task<Book?> GetDeletedByIdForUpdateAsync(int id);

        // Gán giá trị RowVersion gốc (lấy từ hidden field trên Form) vào OriginalValue của EF
        // Change Tracker, để SaveChangesAsync() so sánh với giá trị hiện có trong DB và ném
        // DbUpdateConcurrencyException nếu có người khác đã sửa bản ghi này trước đó.
        void SetOriginalRowVersion(Book book, byte[] rowVersion);
    }
}
