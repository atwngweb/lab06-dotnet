using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MiniBookstoreCatalogMVC.ViewModels
{
    // Lab05: ViewModel cho Edit. Không kế thừa BookCreateViewModel để tránh Controller/View
    // vô tình bind nhầm field không mong muốn - khai báo tường minh từng field (rule chung
    // của Lab05: Controller không bind trực tiếp entity, và ViewModel Edit phải rõ ràng).
    public class BookEditViewModel
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "Mã sách là bắt buộc")]
        [MaxLength(20)]
        public string BookCode { get; set; } = string.Empty;

        [MaxLength(20)]
        public string ISBN { get; set; } = string.Empty;

        [Required]
        [MaxLength(250)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string Author { get; set; } = string.Empty;

        [Required]
        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue)]
        public int QuantityInStock { get; set; }

        public int PublishedYear { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn thể loại")]
        public int GenreId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn nhà xuất bản")]
        public int PublisherId { get; set; }

        // Lab05: RowVersion dạng string (Base64) để đặt vào hidden field trong Form.
        // KHÔNG bao giờ hiển thị cho người dùng sửa tay ngoài hidden field này.
        [Required]
        public string RowVersion { get; set; } = string.Empty;

        // Dùng để đổ dropdown trong View, không phải dữ liệu người dùng nhập
        public List<SelectListItem> GenreOptions { get; set; } = new();
        public List<SelectListItem> PublisherOptions { get; set; } = new();
    }
}
