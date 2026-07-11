using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MiniBookstoreCatalogMVC.Data;
using MiniBookstoreCatalogMVC.Options;
using MiniBookstoreCatalogMVC.ViewModels;

namespace MiniBookstoreCatalogMVC.Services
{
    // Ghi chú: đây là màn hình CHẨN ĐOÁN HẠ TẦNG (Migration, Connection...), không phải
    // nghiệp vụ Book/Sale, nên Service này là ngoại lệ duy nhất được phép cầm trực tiếp
    // BookStoreDbContext thay vì đi qua Repository - vì các API như GetAppliedMigrationsAsync(),
    // CanConnectAsync() là API hạ tầng của EF Core, không phải dữ liệu nghiệp vụ.
    public class DataHealthService : IDataHealthService
    {
        private readonly BookStoreDbContext _context;
        private readonly BookStoreSettings _settings;

        public DataHealthService(BookStoreDbContext context, IOptions<BookStoreSettings> settings)
        {
            _context = context;
            _settings = settings.Value;
        }

        public async Task<DataHealthViewModel> GetHealthAsync()
        {
            var canConnect = await _context.Database.CanConnectAsync();
            var applied = (await _context.Database.GetAppliedMigrationsAsync()).ToList();
            var pending = (await _context.Database.GetPendingMigrationsAsync()).ToList();

            return new DataHealthViewModel
            {
                DatabaseConnected = canConnect,
                CurrentDatabase = _context.Database.GetDbConnection().Database,
                AppliedMigrationsCount = applied.Count,
                AppliedMigrations = applied,
                PendingMigrations = pending,

                ApplicationName = _settings.ApplicationName,
                SupportEmail = _settings.SupportEmail,
                EnableSeedData = _settings.EnableSeedData,
                LowStockThreshold = _settings.LowStockThreshold,

                TotalBooks = await _context.Books.AsNoTracking().CountAsync(),
                TotalGenres = await _context.Genres.AsNoTracking().CountAsync(),
                TotalPublishers = await _context.Publishers.AsNoTracking().CountAsync(),
                TotalSales = await _context.Sales.AsNoTracking().CountAsync()
            };
        }
    }
}
