namespace MiniBookstoreCatalogMVC.Models
{
    // Nhà xuất bản
    // Quan hệ: 1 Publisher - N Book
    public class Publisher
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Address { get; set; }

        // Navigation property - danh sách sách của NXB này
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
