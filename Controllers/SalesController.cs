using Microsoft.AspNetCore.Mvc;
using MiniBookstoreCatalogMVC.Services;
using MiniBookstoreCatalogMVC.ViewModels;

namespace MiniBookstoreCatalogMVC.Controllers
{
    public class SalesController : Controller
    {
        private readonly ISaleService _saleService;
        private readonly IBookService _bookService;

        public SalesController(ISaleService saleService, IBookService bookService)
        {
            _saleService = saleService;
            _bookService = bookService;
        }

        // GET: /Sales/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var books = await _bookService.GetAllBooksAsync();
            var model = new SaleCreateViewModel
            {
                BookOptions = books.Select(b => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = b.Id.ToString(),
                    Text = $"{b.Title} (còn {b.QuantityInStock})"
                }).ToList()
            };
            return View(model);
        }

        // POST: /Sales/Create — Transaction: Create Sale -> Create SaleItem -> Decrease Stock -> Commit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SaleCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var books = await _bookService.GetAllBooksAsync();
                model.BookOptions = books.Select(b => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = b.Id.ToString(),
                    Text = $"{b.Title} (còn {b.QuantityInStock})"
                }).ToList();
                return View(model);
            }

            try
            {
                await _saleService.CreateSaleAsync(model);
                TempData["Success"] = "Tạo đơn bán thành công!";
                return RedirectToAction(nameof(History));
            }
            catch (InvalidOperationException ex)
            {
                // Rollback đã xảy ra trong Service -> hiển thị thông báo lỗi cho người dùng
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Create));
            }
        }

        // GET: /Sales/History
        public async Task<IActionResult> History()
        {
            var history = await _saleService.GetSaleHistoryAsync();
            return View(history);
        }
    }
}
