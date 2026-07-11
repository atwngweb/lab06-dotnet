using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace MiniBookstoreCatalogMVC.Services
{
    // Lab06 (Bước 12): upload ảnh bìa sách an toàn.
    // - Whitelist extension (không tin content-type do client tự khai báo, chỉ tin đuôi file
    //   SAU KHI đã ép về chữ thường).
    // - Giới hạn dung lượng 2MB.
    // - Đổi tên file bằng Guid.NewGuid() -> chống ghi đè file trùng tên + chống path traversal
    //   (không dùng trực tiếp tên file người dùng upload lên).
    public class FileUploadService : IFileUploadService
    {
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private const long MaxFileSizeBytes = 2 * 1024 * 1024; // 2MB

        private readonly IWebHostEnvironment _env;

        public FileUploadService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<(bool Success, string? RelativePath, string? ErrorMessage)> UploadBookCoverAsync(IFormFile file)
        {
            if (file.Length == 0)
                return (false, null, "Vui lòng chọn một file ảnh.");

            if (file.Length > MaxFileSizeBytes)
                return (false, null, "Kích thước ảnh vượt quá giới hạn 2MB.");

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
                return (false, null, $"Chỉ chấp nhận định dạng: {string.Join(", ", AllowedExtensions)}.");

            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "books");
            Directory.CreateDirectory(uploadsFolder);

            // Tên file mới hoàn toàn ngẫu nhiên - KHÔNG dùng tên gốc người dùng upload lên
            // (chống path traversal / ký tự đặc biệt / trùng tên đè file cũ).
            var safeFileName = $"{Guid.NewGuid()}{extension}";
            var fullPath = Path.Combine(uploadsFolder, safeFileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var relativePath = $"/uploads/books/{safeFileName}";
            return (true, relativePath, null);
        }

        // Feature 2 (Câu 2): chỉ được gọi SAU KHI Book.CoverImageUrl mới đã lưu DB thành công
        // (do BooksController.UploadCover điều phối theo đúng thứ tự: lưu file mới -> cập nhật
        // DB -> mới xóa file cũ). Nếu xóa thất bại (file đang bị khóa, đã xóa tay...) sẽ NUỐT lỗi
        // và log cảnh báo, KHÔNG throw, vì ảnh mới đã hiển thị đúng - chỉ còn rác ổ đĩa, không phải
        // lỗi nghiệp vụ nghiêm trọng cần dừng request.
        public void DeletePhysicalCover(string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath)) return;

            // relativePath luôn có dạng "/uploads/books/{guid}.{ext}" do chính hệ thống sinh ra
            // (xem UploadBookCoverAsync) — KHÔNG BAO GIỜ lấy trực tiếp từ input người dùng, nên
            // Path.GetFileName ở đây chỉ để phòng thủ thêm 1 lớp chống path traversal, không phải
            // nguồn dữ liệu duy nhất được tin tưởng.
            var fileName = Path.GetFileName(relativePath);
            if (string.IsNullOrWhiteSpace(fileName)) return;

            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "books");
            var fullPath = Path.Combine(uploadsFolder, fileName);

            // Đảm bảo đường dẫn thật sự nằm trong thư mục uploads/books (chặn "..", ký tự lạ)
            var normalizedFull = Path.GetFullPath(fullPath);
            var normalizedFolder = Path.GetFullPath(uploadsFolder);
            if (!normalizedFull.StartsWith(normalizedFolder, StringComparison.OrdinalIgnoreCase)) return;

            try
            {
                if (File.Exists(normalizedFull))
                    File.Delete(normalizedFull);
            }
            catch
            {
                // Best-effort dọn rác — không throw để không làm hỏng request chính.
            }
        }
    }
}
