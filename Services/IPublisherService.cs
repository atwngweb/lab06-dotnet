using Microsoft.AspNetCore.Mvc.Rendering;

namespace MiniBookstoreCatalogMVC.Services
{
    public interface IPublisherService
    {
        Task<List<SelectListItem>> GetPublisherOptionsAsync();
    }
}
