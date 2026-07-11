using Microsoft.AspNetCore.Mvc.Rendering;

namespace MiniBookstoreCatalogMVC.ViewModels
{
    // Feature 2 - Books/Filter
    public class BookFilterViewModel
    {
        public int? GenreId { get; set; }
        public int? PublisherId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }

        public List<SelectListItem> GenreOptions { get; set; } = new();
        public List<SelectListItem> PublisherOptions { get; set; } = new();

        public List<BookListItemViewModel> Results { get; set; } = new();
    }
}
