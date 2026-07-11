using System.ComponentModel.DataAnnotations;

namespace MiniBookstoreCatalogMVC.ViewModels
{
    // Feature 2: form nhỏ chỉ cho phép điều chỉnh số lượng tồn kho (không sửa các field khác
    // như Edit đầy đủ). RowVersion đi kèm để bảo vệ Optimistic Concurrency giống Edit.
    public class BookAdjustStockViewModel
    {
        public int Id { get; set; }

        // Chỉ hiển thị (read-only trên View), không bind ngược để tránh over-posting.
        public string BookCode { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public int CurrentQuantityInStock { get; set; }

        // Số lượng THAY ĐỔI (delta), có thể âm (xuất kho) hoặc dương (nhập kho).
        // Business rule "kết quả không được âm" được kiểm tra ở BookService, không phải ở đây,
        // vì cần biết CurrentQuantityInStock mới nhất từ DB (tránh race condition đọc model cũ).
        [Required(ErrorMessage = "Vui lòng nhập số lượng điều chỉnh.")]
        [Range(-100000, 100000, ErrorMessage = "Số lượng điều chỉnh không hợp lệ.")]
        [Display(Name = "Số lượng điều chỉnh (+/-)")]
        public int AdjustmentAmount { get; set; }

        [Required]
        public string RowVersion { get; set; } = string.Empty;
    }
}
