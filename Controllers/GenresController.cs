using Microsoft.AspNetCore.Mvc;
using MiniBookstoreCatalogMVC.Services;

namespace MiniBookstoreCatalogMVC.Controllers
{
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
