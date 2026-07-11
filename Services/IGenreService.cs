using MiniBookstoreCatalogMVC.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MiniBookstoreCatalogMVC.Services
{
    public interface IGenreService
    {
        Task<List<GenreViewModel>> GetGenreReportAsync();
        Task<List<SelectListItem>> GetGenreOptionsAsync();
    }
}
