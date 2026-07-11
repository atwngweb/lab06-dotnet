using Microsoft.AspNetCore.Http;

namespace MiniBookstoreCatalogMVC.Services
{
    public interface IFileUploadService
    {
        // Trả về (thành công, đường dẫn tương đối để lưu vào DB, thông báo lỗi nếu có)
        Task<(bool Success, string? RelativePath, string? ErrorMessage)> UploadBookCoverAsync(IFormFile file);

        // Feature 2 (Câu 2): xóa file ảnh vật lý cũ SAU KHI đã chắc chắn DB đã lưu ảnh mới
        // thành công. "Best-effort" — không throw ra ngoài nếu file không tồn tại/đã bị xóa,
        // vì đây chỉ là dọn dẹp, không phải nghiệp vụ chính.
        void DeletePhysicalCover(string? relativePath);
    }
}
