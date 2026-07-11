using MiniBookstoreCatalogMVC.ViewModels;

namespace MiniBookstoreCatalogMVC.Services
{
    public interface ISaleService
    {
        // Flow: Create Sale -> Create SaleItem -> Decrease QuantityInStock -> Commit
        // Nếu tồn kho không đủ -> Rollback toàn bộ transaction.
        Task CreateSaleAsync(SaleCreateViewModel model);

        Task<List<SaleHistoryViewModel>> GetSaleHistoryAsync();
    }
}
