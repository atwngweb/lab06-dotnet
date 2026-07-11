namespace MiniBookstoreCatalogMVC.ViewModels
{
    // Dữ liệu hiển thị cho màn hình /DataHealth
    public class DataHealthViewModel
    {
        public bool DatabaseConnected { get; set; }
        public string CurrentDatabase { get; set; } = string.Empty;
        public int AppliedMigrationsCount { get; set; }
        public List<string> AppliedMigrations { get; set; } = new();
        public List<string> PendingMigrations { get; set; } = new();

        public string ApplicationName { get; set; } = string.Empty;
        public string SupportEmail { get; set; } = string.Empty;
        public bool EnableSeedData { get; set; }
        public int LowStockThreshold { get; set; }

        public int TotalBooks { get; set; }
        public int TotalGenres { get; set; }
        public int TotalPublishers { get; set; }
        public int TotalSales { get; set; }
    }
}
