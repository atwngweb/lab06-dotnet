using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MiniBookstoreCatalogMVC.ViewModels
{
    public class BookCreateViewModel
    {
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

        // Dùng để đổ dropdown trong View, không phải dữ liệu người dùng nhập
        public List<SelectListItem> GenreOptions { get; set; } = new();
        public List<SelectListItem> PublisherOptions { get; set; } = new();
    }
}
