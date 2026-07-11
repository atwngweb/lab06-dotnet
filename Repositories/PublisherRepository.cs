using Microsoft.EntityFrameworkCore;
using MiniBookstoreCatalogMVC.Data;
using MiniBookstoreCatalogMVC.Models;

namespace MiniBookstoreCatalogMVC.Repositories
{
    public class PublisherRepository : IPublisherRepository
    {
        private readonly BookStoreDbContext _context;

        public PublisherRepository(BookStoreDbContext context)
        {
            _context = context;
        }

        public async Task<List<Publisher>> GetAllAsync()
            => await _context.Publishers
                .AsNoTracking()
                .OrderBy(p => p.Name)
                .ToListAsync();

        public async Task<Publisher?> GetByIdAsync(int id)
            => await _context.Publishers
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);
    }
}
