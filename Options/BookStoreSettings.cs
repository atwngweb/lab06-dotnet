namespace MiniBookstoreCatalogMVC.Options
{
    // POCO ánh xạ section "BookStoreSettings" trong appsettings.json
    // Dùng với Options Pattern (IOptions<BookStoreSettings>) thay vì đọc trực tiếp Configuration["..."]
    public class BookStoreSettings
    {
        public const string SectionName = "BookStoreSettings";

        public string ApplicationName { get; set; } = string.Empty;

        public string SupportEmail { get; set; } = string.Empty;

        // Bật/tắt tự động apply migration + seed dữ liệu khi ứng dụng khởi động
        public bool EnableSeedData { get; set; }

        // Ngưỡng cảnh báo sắp hết hàng, dùng trong BookService thay vì hardcode số 5
        public int LowStockThreshold { get; set; }
    }
}
