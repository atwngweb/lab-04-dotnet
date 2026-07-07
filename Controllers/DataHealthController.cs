using Microsoft.AspNetCore.Mvc;
using MiniBookstoreCatalogMVC.Services;

namespace MiniBookstoreCatalogMVC.Controllers
{
    public class DataHealthController : Controller
    {
        private readonly IDataHealthService _dataHealthService;

        public DataHealthController(IDataHealthService dataHealthService)
        {
            _dataHealthService = dataHealthService;
        }

        // GET: /DataHealth
        public async Task<IActionResult> Index()
        {
            var model = await _dataHealthService.GetHealthAsync();
            return View(model);
        }
    }
}
