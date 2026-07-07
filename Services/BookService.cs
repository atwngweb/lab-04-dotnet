using Microsoft.Extensions.Options;
using MiniBookstoreCatalogMVC.Models;
using MiniBookstoreCatalogMVC.Options;
using MiniBookstoreCatalogMVC.Repositories;
using MiniBookstoreCatalogMVC.ViewModels;

namespace MiniBookstoreCatalogMVC.Services
{
    // Toàn bộ business logic của Book nằm ở đây. Controller không truy vấn Repository trực tiếp.
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;
        private readonly BookStoreSettings _settings;

        public BookService(
            IBookRepository bookRepository,
            IOptions<BookStoreSettings> settings)
        {
            _bookRepository = bookRepository;
            _settings = settings.Value; // Options Pattern - không đọc Configuration["..."] trực tiếp
        }

        public async Task<List<BookListItemViewModel>> GetAllBooksAsync()
        {
            var books = await _bookRepository.GetAllAsync();
            return books.Select(MapToListItem).ToList();
        }

        public async Task<BookDetailViewModel?> GetBookDetailAsync(int id)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            if (book == null) return null;

            return new BookDetailViewModel
            {
                Id = book.Id,
                BookCode = book.BookCode,
                ISBN = book.ISBN,
                Title = book.Title,
                Author = book.Author,
                GenreName = book.Genre?.Name ?? string.Empty,
                PublisherName = book.Publisher?.Name ?? string.Empty,
                Price = book.Price,
                QuantityInStock = book.QuantityInStock,
                PublishedYear = book.PublishedYear,
                LastUpdated = book.LastUpdated,
                IsLowStock = book.QuantityInStock > 0 && book.QuantityInStock < _settings.LowStockThreshold
            };
        }

        public async Task<List<BookListItemViewModel>> SearchAsync(string? keyword, int? genreId, decimal? minPrice)
        {
            var books = await _bookRepository.SearchAsync(keyword, genreId, minPrice);
            return books.Select(MapToListItem).ToList();
        }

        // Feature 2: Books/Filter -> Repository (AsNoTracking) -> Service -> ViewModel
        public async Task<List<BookListItemViewModel>> FilterAsync(BookFilterViewModel filter)
        {
            var books = await _bookRepository.FilterAsync(
                filter.GenreId, filter.PublisherId, filter.MinPrice, filter.MaxPrice);

            return books.Select(MapToListItem).ToList();
        }

        public async Task CreateAsync(BookCreateViewModel model)
        {
            // Business rule: BookCode phải duy nhất -> kiểm tra ở Service, không phải ở Controller
            if (await _bookRepository.BookCodeExistsAsync(model.BookCode))
                throw new InvalidOperationException($"BookCode '{model.BookCode}' đã tồn tại.");

            var book = new Book
            {
                BookCode = model.BookCode,
                ISBN = model.ISBN,
                Title = model.Title,
                Author = model.Author,
                Price = model.Price,
                QuantityInStock = model.QuantityInStock,
                PublishedYear = model.PublishedYear,
                GenreId = model.GenreId,
                PublisherId = model.PublisherId,
                LastUpdated = DateTime.Now
            };

            await _bookRepository.AddAsync(book);
            await _bookRepository.SaveChangesAsync();
        }

        public async Task<int> GetTotalBooksAsync()
            => (await _bookRepository.GetAllAsync()).Count;

        public async Task<int> GetTotalStockAsync()
            => (await _bookRepository.GetAllAsync()).Sum(b => b.QuantityInStock);

        public async Task<List<BookListItemViewModel>> GetOutOfStockBooksAsync()
        {
            var books = await _bookRepository.GetAllAsync();
            return books.Where(b => b.QuantityInStock == 0).Select(MapToListItem).ToList();
        }

        // Ngưỡng LowStockThreshold lấy từ Options Pattern (appsettings.json), KHÔNG hardcode số 5.
        public async Task<List<BookListItemViewModel>> GetLowStockBooksAsync()
        {
            var books = await _bookRepository.GetAllAsync();
            return books
                .Where(b => b.QuantityInStock > 0 && b.QuantityInStock < _settings.LowStockThreshold)
                .Select(MapToListItem)
                .ToList();
        }

        public async Task<BookStatsViewModel> GetStatsAsync()
        {
            var books = await _bookRepository.GetAllAsync();

            return new BookStatsViewModel
            {
                TotalBooks = books.Count,
                TotalStock = books.Sum(b => b.QuantityInStock),
                OutOfStockCount = books.Count(b => b.QuantityInStock == 0),
                LowStockCount = books.Count(b => b.QuantityInStock > 0 && b.QuantityInStock < _settings.LowStockThreshold),
                OutOfStockBooks = books.Where(b => b.QuantityInStock == 0).Select(MapToListItem).ToList(),
                LowStockBooks = books.Where(b => b.QuantityInStock > 0 && b.QuantityInStock < _settings.LowStockThreshold).Select(MapToListItem).ToList()
            };
        }

        private BookListItemViewModel MapToListItem(Book b) => new()
        {
            Id = b.Id,
            BookCode = b.BookCode,
            Title = b.Title,
            Author = b.Author,
            GenreName = b.Genre?.Name ?? string.Empty,
            PublisherName = b.Publisher?.Name ?? string.Empty,
            Price = b.Price,
            QuantityInStock = b.QuantityInStock,
            IsOutOfStock = b.QuantityInStock == 0,
            IsLowStock = b.QuantityInStock > 0 && b.QuantityInStock < _settings.LowStockThreshold
        };
    }
}
