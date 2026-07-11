namespace MiniBookstoreCatalogMVC.ViewModels
{
    // Dữ liệu hiển thị cho 1 dòng trong Book List / kết quả Search / Filter
    public class BookListItemViewModel
    {
        public int Id { get; set; }
        public string BookCode { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string GenreName { get; set; } = string.Empty;
        public string PublisherName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int QuantityInStock { get; set; }
        public bool IsOutOfStock { get; set; }
        public bool IsLowStock { get; set; }
    }
}
