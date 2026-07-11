using MiniBookstoreCatalogMVC.Models;

namespace MiniBookstoreCatalogMVC.Repositories
{
    public interface ISaleRepository
    {
        // Sale History -> chỉ đọc -> AsNoTracking
        Task<List<Sale>> GetAllWithItemsAsync();

        Task<Sale?> GetByIdAsync(int id);

        Task AddAsync(Sale sale);

        Task<int> SaveChangesAsync();
    }
}
