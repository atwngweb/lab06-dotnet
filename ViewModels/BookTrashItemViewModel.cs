namespace MiniBookstoreCatalogMVC.ViewModels
{
    // Lab05: dữ liệu hiển thị cho 1 dòng trong /Books/Trash (danh sách Book đã xóa mềm)
    public class BookTrashItemViewModel
    {
        public int Id { get; set; }
        public string BookCode { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public DateTime? DeletedAt { get; set; }
    }
}
