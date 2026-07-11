using System.ComponentModel.DataAnnotations;

namespace MiniBookstoreCatalogMVC.Models
{
    // Book entity - ánh xạ tới bảng Books trong SQL Server qua EF Core
    public class Book
    {
        public int Id { get; set; }

        // Mã sách nội bộ, ví dụ BK001 (bổ sung ở Feature 3 - AddBookCode)
        public string BookCode { get; set; } = string.Empty;

        public string ISBN { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string Author { get; set; } = string.Empty;

        public decimal Price { get; set; }

        // Đổi tên từ StockQuantity (Lab03) -> QuantityInStock (Lab04) theo yêu cầu Entity
        public int QuantityInStock { get; set; }

        public int PublishedYear { get; set; }

        // Lab05: đổi tên LastUpdated (Lab04) -> UpdatedAt để không trùng ý nghĩa với CreatedAt mới thêm.
        // Quyết định: chỉ giữ 1 field duy nhất cho "lần sửa gần nhất" (UpdatedAt), tránh 2 field
        // cùng ý nghĩa (LastUpdated vs UpdatedAt) gây nhầm lẫn khi code. Toàn bộ Repository/Service/
        // View/SeedData đã được cập nhật đồng bộ theo tên mới.
        public DateTime? UpdatedAt { get; set; }

        // Lab05: thời điểm tạo bản ghi - phục vụ audit/observability
        public DateTime CreatedAt { get; set; }

        // Lab05: Soft Delete - Book không bao giờ bị xóa vật lý khỏi DB
        public bool IsDeleted { get; set; }

        public DateTime? DeletedAt { get; set; }

        // Lab06: đường dẫn tương đối tới ảnh bìa sách trong wwwroot/uploads/books
        // (vd: "/uploads/books/3f2c1a9e....jpg"), null khi sách chưa có ảnh bìa.
        public string? CoverImageUrl { get; set; }

        // Lab05: Optimistic Concurrency - cột rowversion do SQL Server tự sinh/tự tăng
        // mỗi khi UPDATE. EF Core dùng giá trị này để phát hiện xung đột ghi đè đồng thời.
        [Timestamp]
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();

        // Khóa ngoại - Foreign Key tới Genre
        public int GenreId { get; set; }

        // Khóa ngoại - Foreign Key tới Publisher
        public int PublisherId { get; set; }

        // Navigation properties
        public Genre? Genre { get; set; }

        public Publisher? Publisher { get; set; }

        public ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
    }
}
