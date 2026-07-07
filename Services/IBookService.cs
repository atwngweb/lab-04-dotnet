using MiniBookstoreCatalogMVC.Models;
using MiniBookstoreCatalogMVC.ViewModels;

namespace MiniBookstoreCatalogMVC.Services
{
    // Controller chỉ được gọi qua interface này. Toàn bộ business rule nằm ở BookService.
    public interface IBookService
    {
        Task<List<BookListItemViewModel>> GetAllBooksAsync();

        Task<BookDetailViewModel?> GetBookDetailAsync(int id);

        Task<List<BookListItemViewModel>> SearchAsync(string? keyword, int? genreId, decimal? minPrice);

        Task<List<BookListItemViewModel>> FilterAsync(BookFilterViewModel filter);

        Task CreateAsync(BookCreateViewModel model);

        Task<int> GetTotalBooksAsync();

        Task<int> GetTotalStockAsync();

        Task<List<BookListItemViewModel>> GetOutOfStockBooksAsync();

        // Ngưỡng lấy từ BookStoreSettings.LowStockThreshold (Options Pattern), không hardcode
        Task<List<BookListItemViewModel>> GetLowStockBooksAsync();

        Task<BookStatsViewModel> GetStatsAsync();
    }
}
