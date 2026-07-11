namespace MiniBookstoreCatalogMVC.ViewModels
{
    // Feature 3 (Câu 2): điều kiện lọc cho /AuditLogs. Toàn bộ field đều optional (Nullable/empty
    // = không lọc theo điều kiện đó). Đây là input GET query string -> Razor tự HTML-encode khi
    // hiển thị lại (asp-for="...") nên không cần xử lý gì thêm để chống XSS.
    public class AuditLogSearchViewModel
    {
        public string? UserName { get; set; }

        // QUAN TRỌNG: KHÔNG được đặt tên property này là "Action". ASP.NET Core routing
        // luôn set RouteValues["action"] = tên action method hiện tại (ở đây là "Index").
        // Khi model binding, RouteValueProvider được ưu tiên trước QueryStringValueProvider,
        // nên nếu property trùng tên (không phân biệt hoa/thường) với "action", giá trị sẽ luôn
        // bị route đè thành "Index" thay vì giá trị người dùng chọn trên dropdown -> lọc sai,
        // luôn ra 0 kết quả vì không có AuditLog nào có Action = "Index".
        public string? ActionType { get; set; }
        public string? Result { get; set; } // "Success" | "Failed" | null (tất cả)
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        public List<AuditLogEntryViewModel> Results { get; set; } = new();

        // Danh sách Action có sẵn trong hệ thống để đổ vào dropdown lọc (tránh gõ tự do sai chính tả)
        public List<string> ActionOptions { get; set; } = new();
    }
}
