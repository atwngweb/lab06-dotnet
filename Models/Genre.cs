namespace MiniBookstoreCatalogMVC.Models
{
    // Thể loại sách (Fiction, Technology, Self-Help...)
    // Quan hệ: 1 Genre - N Book
    public class Genre
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        // Navigation property - danh sách sách thuộc thể loại này
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
