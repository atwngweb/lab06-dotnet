namespace MiniBookstoreCatalogMVC.ViewModels
{
    // Lab05: ViewModel riêng cho trang xác nhận xóa (GET /Books/Delete/{id}).
    // Quyết định: KHÔNG tái dùng BookDetailViewModel vì trang confirm chỉ cần hiển thị
    // vài thông tin tóm tắt để người dùng xác nhận, không cần đầy đủ field như trang Detail
    // (giữ ViewModel gọn, đúng mục đích sử dụng - tách biệt theo từng màn hình).
    public class BookDeleteViewModel
    {
        public int Id { get; set; }
        public string BookCode { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int QuantityInStock { get; set; }
    }
}
