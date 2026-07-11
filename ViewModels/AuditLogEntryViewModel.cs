namespace MiniBookstoreCatalogMVC.ViewModels
{
    // Lab06: 1 dòng AuditLog đọc từ bảng DB thật (thay thế đọc file log Serilog cũ của Lab05).
    public class AuditLogEntryViewModel
    {
        public int Id { get; set; }
        public string Action { get; set; } = string.Empty;
        public string EntityName { get; set; } = string.Empty;
        public string? EntityId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string? IpAddress { get; set; }
        public string Result { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string? Note { get; set; }
    }
}
