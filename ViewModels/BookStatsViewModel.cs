namespace MiniBookstoreCatalogMVC.ViewModels
{
    public class BookStatsViewModel
    {
        public int TotalBooks { get; set; }
        public int TotalStock { get; set; }
        public int OutOfStockCount { get; set; }
        public int LowStockCount { get; set; }
        public List<BookListItemViewModel> OutOfStockBooks { get; set; } = new();
        public List<BookListItemViewModel> LowStockBooks { get; set; } = new();
    }
}
