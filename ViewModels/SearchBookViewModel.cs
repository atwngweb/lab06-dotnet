using Microsoft.AspNetCore.Mvc.Rendering;

namespace MiniBookstoreCatalogMVC.ViewModels
{
    public class SearchBookViewModel
    {
        public string? Keyword { get; set; }
        public int? GenreId { get; set; }
        public decimal? MinPrice { get; set; }

        // Feature 1: "out" | "low" | "in" | null (Tất cả)
        public string? StockStatus { get; set; }

        public List<SelectListItem> GenreOptions { get; set; } = new();

        public List<SelectListItem> StockStatusOptions { get; } = new()
        {
            new SelectListItem("-- Tất cả tình trạng --", ""),
            new SelectListItem("Đủ hàng", "in"),
            new SelectListItem("Sắp hết hàng", "low"),
            new SelectListItem("Hết hàng", "out"),
        };

        public List<BookListItemViewModel> Results { get; set; } = new();
    }
}
