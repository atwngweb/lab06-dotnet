namespace MiniBookstoreCatalogMVC.Models
{
    // Lab06: AuditLog là ENTITY/BẢNG DB THẬT (thay thế hoàn toàn cách đọc file log Serilog
    // cũ của Lab05). Ghi lại các hành vi nghiệp vụ quan trọng: ai (UserName) làm gì (Action)
    // trên đối tượng nào (EntityName/EntityId), kết quả ra sao (Result), lúc nào (CreatedAt),
    // từ IP nào (IpAddress). Việc ghi log được thực hiện qua AuditLogService.
    public class AuditLog
    {
        public int Id { get; set; }

        // Ví dụ: "Login", "CreateBook", "EditBook", "SoftDeleteBook", "RestoreBook",
        // "UploadBookCover", "CreateSale", "AccessDenied"
        public string Action { get; set; } = string.Empty;

        // Ví dụ: "Book", "Sale", "User"
        public string EntityName { get; set; } = string.Empty;

        // Id/khóa của đối tượng bị tác động (dạng string vì có thể là email khi Login)
        public string? EntityId { get; set; }

        // Tên đăng nhập/email của người thực hiện hành vi (hoặc "Anonymous")
        public string UserName { get; set; } = string.Empty;

        public string? IpAddress { get; set; }

        // "Success" | "Failed"
        public string Result { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Ghi chú thêm (vd: lý do thất bại, giá trị trước/sau...)
        public string? Note { get; set; }
    }
}
