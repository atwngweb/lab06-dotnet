namespace MiniBookstoreCatalogMVC.ViewModels
{
    // Lab05: số liệu tổng quan hiển thị ở Trang chủ (HomeController.Index)
    public class DashboardViewModel
    {
        public int TotalBooks { get; set; }        // tất cả Book, kể cả đã xóa mềm
        public int ActiveBooks { get; set; }        // IsDeleted = false
        public int DeletedBooks { get; set; }        // IsDeleted = true (trong Trash)
        public int LogLinesToday { get; set; }        // số dòng log Serilog ghi trong ngày hôm nay

        // Feature 3 (Câu 2): null khi người xem không phải Admin (HomeController không tính
        // toán/lộ số liệu bảo mật cho Staff/User).
        public SecurityDashboardStatsViewModel? SecurityStats { get; set; }
    }
}
