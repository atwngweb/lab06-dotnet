namespace MiniBookstoreCatalogMVC.Models
{
    // Dòng chi tiết trong 1 đơn bán - quan hệ N-1 với Sale và N-1 với Book
    public class SaleItem
    {
        public int Id { get; set; }

        public int SaleId { get; set; }

        public int BookId { get; set; }

        public int Quantity { get; set; }

        // Đơn giá chốt tại thời điểm bán (không phụ thuộc giá Book đổi sau này)
        public decimal UnitPrice { get; set; }

        public Sale? Sale { get; set; }

        public Book? Book { get; set; }
    }
}
