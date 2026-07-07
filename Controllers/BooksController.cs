using Microsoft.AspNetCore.Mvc;
using MiniBookstoreCatalogMVC.Services;
using MiniBookstoreCatalogMVC.ViewModels;

namespace MiniBookstoreCatalogMVC.Controllers
{
    // Controller CHỈ gọi Service, không query DbContext, không new Repository, không xử lý business.
    public class BooksController : Controller
    {
        private readonly IBookService _bookService;
        private readonly IGenreService _genreService;
        private readonly IPublisherService _publisherService;

        public BooksController(
            IBookService bookService,
            IGenreService genreService,
            IPublisherService publisherService)
        {
            _bookService = bookService;
            _genreService = genreService;
            _publisherService = publisherService;
        }

        // GET: /Books
        public async Task<IActionResult> Index()
        {
            var books = await _bookService.GetAllBooksAsync();
            return View(books);
        }

        // GET: /Books/Detail/1
        public async Task<IActionResult> Detail(int id)
        {
            var book = await _bookService.GetBookDetailAsync(id);
            if (book == null)
                return View("NotFound");

            return View(book);
        }

        // GET: /Books/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new BookCreateViewModel
            {
                GenreOptions = await _genreService.GetGenreOptionsAsync(),
                PublisherOptions = await _publisherService.GetPublisherOptionsAsync()
            };
            return View(model);
        }

        // POST: /Books/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.GenreOptions = await _genreService.GetGenreOptionsAsync();
                model.PublisherOptions = await _publisherService.GetPublisherOptionsAsync();
                return View(model);
            }

            try
            {
                await _bookService.CreateAsync(model);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(model.BookCode), ex.Message);
                model.GenreOptions = await _genreService.GetGenreOptionsAsync();
                model.PublisherOptions = await _publisherService.GetPublisherOptionsAsync();
                return View(model);
            }

            TempData["SuccessMessage"] = $"Đã thêm sách '{model.Title}' thành công!";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Books/Search
        [HttpGet]
        public async Task<IActionResult> Search(SearchBookViewModel model)
        {
            model.GenreOptions = await _genreService.GetGenreOptionsAsync();

            bool hasFilter = !string.IsNullOrWhiteSpace(model.Keyword)
                        || model.GenreId.HasValue
                        || model.MinPrice.HasValue;

            if (hasFilter)
            {
                model.Results = await _bookService.SearchAsync(model.Keyword, model.GenreId, model.MinPrice);
            }

            return View(model);
        }

        // GET: /Books/Filter  (Feature 2)
        [HttpGet]
        public async Task<IActionResult> Filter(BookFilterViewModel model)
        {
            model.GenreOptions = await _genreService.GetGenreOptionsAsync();
            model.PublisherOptions = await _publisherService.GetPublisherOptionsAsync();
            model.Results = await _bookService.FilterAsync(model);
            return View(model);
        }

        // GET: /Books/Stats
        public async Task<IActionResult> Stats()
        {
            var viewModel = await _bookService.GetStatsAsync();
            return View(viewModel);
        }

        // GET: /Books/Welcome — demo Content()
        public IActionResult Welcome()
        {
            return Content("Chào mừng đến với Mini Bookstore Catalog MVC!");
        }

        // GET: /Books/BookJson — demo Json()
        public async Task<IActionResult> BookJson()
        {
            var books = await _bookService.GetAllBooksAsync();
            return Json(books.Select(b => new { b.Id, b.Title, b.Author, b.Price, b.QuantityInStock }));
        }

        // GET: /Books/GoToStats — demo RedirectToAction()
        public IActionResult GoToStats() => RedirectToAction(nameof(Stats));

        // GET: /Books/Force404 — demo NotFound()
        public IActionResult Force404() => NotFound("Trang này không tồn tại (demo NotFound).");
    }
}
