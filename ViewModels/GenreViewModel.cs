namespace MiniBookstoreCatalogMVC.ViewModels
{
    // Genre Report - liệt kê thể loại + số lượng sách (đọc bằng AsNoTracking)
    public class GenreViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int BookCount { get; set; }
    }
}
