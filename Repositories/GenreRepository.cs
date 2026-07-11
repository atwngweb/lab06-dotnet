using Microsoft.EntityFrameworkCore;
using MiniBookstoreCatalogMVC.Data;
using MiniBookstoreCatalogMVC.Models;

namespace MiniBookstoreCatalogMVC.Repositories
{
    // Repository chỉ truy cập dữ liệu, KHÔNG chứa business logic
    public class GenreRepository : IGenreRepository
    {
        private readonly BookStoreDbContext _context;

        public GenreRepository(BookStoreDbContext context)
        {
            _context = context;
        }

        // Màn hình Genre Report chỉ đọc dữ liệu -> dùng AsNoTracking để tăng hiệu năng,
        // vì EF Core không cần theo dõi thay đổi (Change Tracker) cho dữ liệu chỉ hiển thị.
        public async Task<List<Genre>> GetAllAsync()
            => await _context.Genres
                .AsNoTracking()
                .Include(g => g.Books)
                .OrderBy(g => g.Name)
                .ToListAsync();

        public async Task<Genre?> GetByIdAsync(int id)
            => await _context.Genres
                .AsNoTracking()
                .FirstOrDefaultAsync(g => g.Id == id);
    }
}
