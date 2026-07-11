namespace MiniBookstoreCatalogMVC.Models
{
    // Đơn bán sách (hóa đơn bán). Quan hệ: 1 Sale - N SaleItem
    public class Sale
    {
        public int Id { get; set; }

        public DateTime SaleDate { get; set; }

        // Tổng tiền, được tính lại từ SaleItems khi Commit transaction
        public decimal TotalAmount { get; set; }

        public string? CustomerName { get; set; }

        public ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
    }
}
