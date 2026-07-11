using MiniBookstoreCatalogMVC.ViewModels;

namespace MiniBookstoreCatalogMVC.Services
{
    public interface IDataHealthService
    {
        Task<DataHealthViewModel> GetHealthAsync();
    }
}
