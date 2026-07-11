using Microsoft.AspNetCore.Mvc.Rendering;
using MiniBookstoreCatalogMVC.Repositories;
using MiniBookstoreCatalogMVC.ViewModels;

namespace MiniBookstoreCatalogMVC.Services
{
    public class GenreService : IGenreService
    {
        private readonly IGenreRepository _genreRepository;

        public GenreService(IGenreRepository genreRepository)
        {
            _genreRepository = genreRepository;
        }

        // Genre Report - đọc bằng AsNoTracking (đã cấu hình ở Repository)
        public async Task<List<GenreViewModel>> GetGenreReportAsync()
        {
            var genres = await _genreRepository.GetAllAsync();
            return genres.Select(g => new GenreViewModel
            {
                Id = g.Id,
                Name = g.Name,
                Description = g.Description,
                BookCount = g.Books.Count
            }).ToList();
        }

        public async Task<List<SelectListItem>> GetGenreOptionsAsync()
        {
            var genres = await _genreRepository.GetAllAsync();
            return genres.Select(g => new SelectListItem
            {
                Value = g.Id.ToString(),
                Text = g.Name
            }).ToList();
        }
    }
}
