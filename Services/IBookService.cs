using MiniBookstoreCatalogMVC.Models;
using MiniBookstoreCatalogMVC.ViewModels;

namespace MiniBookstoreCatalogMVC.Services
{
    // Controller chỉ được gọi qua interface này. Toàn bộ business rule nằm ở BookService.
    public interface IBookService
    {
        Task<List<BookListItemViewModel>> GetAllBooksAsync();

        Task<BookDetailViewModel?> GetBookDetailAsync(int id);

        // Feature 1: stockStatus nhận "out" | "low" | "in" (hoặc null/"" = tất cả).
        // Việc quy đổi stockStatus -> biên số (minQuantity/maxQuantity) là business rule,
        // nên nằm ở Service (dùng LowStockThreshold từ Options Pattern), không đẩy xuống Repository.
        Task<List<BookListItemViewModel>> SearchAsync(string? keyword, int? genreId, decimal? minPrice, string? stockStatus = null);

        Task<List<BookListItemViewModel>> FilterAsync(BookFilterViewModel filter);

        Task CreateAsync(BookCreateViewModel model);

        Task<int> GetTotalBooksAsync();

        Task<int> GetTotalStockAsync();

        Task<List<BookListItemViewModel>> GetOutOfStockBooksAsync();

        // Ngưỡng lấy từ BookStoreSettings.LowStockThreshold (Options Pattern), không hardcode
        Task<List<BookListItemViewModel>> GetLowStockBooksAsync();

        Task<BookStatsViewModel> GetStatsAsync();

        // ── Lab05: Edit / Soft Delete / Trash / Restore ─────────────────────

        Task<BookEditViewModel?> GetEditAsync(int id);

        // Ném DbUpdateConcurrencyException (từ EF Core) nếu RowVersion không khớp -
        // Controller là nơi bắt exception này và hiển thị lỗi cho người dùng (giữ đúng
        // kiến trúc 3 lớp: Service lo nghiệp vụ + validate, Controller lo trình bày/HTTP).
        Task<bool> UpdateAsync(BookEditViewModel model);

        Task<bool> SoftDeleteAsync(int id);

        // Trang xác nhận xóa (GET /Books/Delete/{id})
        Task<BookDeleteViewModel?> GetDeleteConfirmAsync(int id);

        Task<List<BookTrashItemViewModel>> GetTrashAsync();

        Task<bool> RestoreAsync(int id);

        // Lab05: số liệu tổng quan cho Trang chủ (Dashboard)
        Task<DashboardViewModel> GetDashboardStatsAsync();

        // ── Feature 2 (demo Lab05 nâng cao): điều chỉnh nhanh số lượng tồn kho ─────
        // Không đi qua form Edit đầy đủ, chỉ nhận số lượng thay đổi (delta) + RowVersion.

        Task<BookAdjustStockViewModel?> GetAdjustStockAsync(int id);

        // Ném InvalidOperationException nếu kết quả sau điều chỉnh < 0.
        // Ném DbUpdateConcurrencyException (từ EF Core) nếu RowVersion không khớp -
        // Controller bắt 2 exception này để hiển thị lỗi tương ứng, giữ đúng kiến trúc
        // Service lo nghiệp vụ + validate, Controller lo trình bày/HTTP.
        Task<bool> AdjustStockAsync(BookAdjustStockViewModel model);

        // Lab06 (Bước 12): gán CoverImageUrl sau khi upload ảnh bìa sách thành công.
        Task<bool> SetCoverImageAsync(int id, string coverImageUrl);

        // Feature 2 (Câu 2): thay ảnh bìa AN TOÀN - trả về (thành công, ảnh CŨ trước khi thay)
        // để Controller quyết định xóa file vật lý cũ SAU KHI đã chắc chắn DB cập nhật thành công.
        Task<(bool Success, string? OldCoverImageUrl)> ReplaceCoverImageAsync(int id, string newCoverImageUrl);
    }
}
