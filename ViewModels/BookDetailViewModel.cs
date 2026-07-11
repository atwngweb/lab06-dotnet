namespace MiniBookstoreCatalogMVC.ViewModels
{
    public class BookDetailViewModel
    {
        public int Id { get; set; }
        public string BookCode { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string GenreName { get; set; } = string.Empty;
        public string PublisherName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int QuantityInStock { get; set; }
        public int PublishedYear { get; set; }
        public DateTime LastUpdated { get; set; }
        public bool IsLowStock { get; set; }

        // Lab06: ảnh bìa sách, null nếu chưa upload
        public string? CoverImageUrl { get; set; }
    }
}
