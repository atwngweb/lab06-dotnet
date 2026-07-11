namespace MiniBookstoreCatalogMVC.ViewModels
{
    // Feature 3 (Câu 2): số liệu bảo mật hiển thị trên Dashboard, chỉ Admin xem được.
    public class SecurityDashboardStatsViewModel
    {
        // Số lần bị AccessDenied (thiếu quyền) tính từ 00:00 hôm nay (giờ UTC).
        public int AccessDeniedTodayCount { get; set; }

        // Số thao tác nhạy cảm (Create/Edit/SoftDelete/Restore/AdjustStock/ReplaceBookCover/
        // Login/Register) tính từ 00:00 hôm nay.
        public int SensitiveActionsTodayCount { get; set; }

        // Số lần upload/thay ảnh bìa bị TỪ CHỐI (sai định dạng, quá dung lượng...) hôm nay.
        public int RejectedUploadsTodayCount { get; set; }
    }
}
