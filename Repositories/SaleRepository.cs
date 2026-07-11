using Microsoft.EntityFrameworkCore;
using MiniBookstoreCatalogMVC.Data;
using MiniBookstoreCatalogMVC.Models;

namespace MiniBookstoreCatalogMVC.Repositories
{
    public class SaleRepository : ISaleRepository
    {
        private readonly BookStoreDbContext _context;

        public SaleRepository(BookStoreDbContext context)
        {
            _context = context;
        }

        // Sale History -> chỉ hiển thị -> AsNoTracking
        public async Task<List<Sale>> GetAllWithItemsAsync()
            => await _context.Sales
                .AsNoTracking()
                .Include(s => s.SaleItems)
                    .ThenInclude(si => si.Book)
                .OrderByDescending(s => s.SaleDate)
                .ToListAsync();

        public async Task<Sale?> GetByIdAsync(int id)
            => await _context.Sales
                .AsNoTracking()
                .Include(s => s.SaleItems)
                .FirstOrDefaultAsync(s => s.Id == id);

        // Sale Transaction -> KHÔNG dùng AsNoTracking vì Sale/SaleItem vừa tạo
        // cần được EF theo dõi để insert đúng trong transaction.
        public async Task AddAsync(Sale sale)
            => await _context.Sales.AddAsync(sale);

        public async Task<int> SaveChangesAsync()
            => await _context.SaveChangesAsync();
    }
}
