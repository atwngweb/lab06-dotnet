using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniBookstoreCatalogMVC.Services;

namespace MiniBookstoreCatalogMVC.Controllers
{
    // Lab06: cùng mức quyền xem với Books (Admin + Staff).
    [Authorize(Policy = "CanViewBook")]
    public class GenresController : Controller
    {
        private readonly IGenreService _genreService;

        public GenresController(IGenreService genreService)
        {
            _genreService = genreService;
        }

        // GET: /Genres — Genre Report (AsNoTracking)
        public async Task<IActionResult> Index()
        {
            var report = await _genreService.GetGenreReportAsync();
            return View(report);
        }
    }
}
