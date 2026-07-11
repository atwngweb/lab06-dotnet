namespace MiniBookstoreCatalogMVC.ViewModels
{
    public class SaleHistoryLineViewModel
    {
        public string BookTitle { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal => Quantity * UnitPrice;
    }

    // Sale History - đọc bằng AsNoTracking
    public class SaleHistoryViewModel
    {
        public int SaleId { get; set; }
        public DateTime SaleDate { get; set; }
        public string? CustomerName { get; set; }
        public decimal TotalAmount { get; set; }
        public List<SaleHistoryLineViewModel> Items { get; set; } = new();
    }
}
