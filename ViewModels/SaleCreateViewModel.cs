using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MiniBookstoreCatalogMVC.ViewModels
{
    public class SaleCreateViewModel
    {
        public string? CustomerName { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn sách")]
        public int BookId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0")]
        public int Quantity { get; set; } = 1;

        public List<SelectListItem> BookOptions { get; set; } = new();
    }
}
