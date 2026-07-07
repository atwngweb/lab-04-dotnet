using MiniBookstoreCatalogMVC.Models;

namespace MiniBookstoreCatalogMVC.Repositories
{
    public interface IBookRepository
    {
        // Đọc danh sách / chi tiết -> AsNoTracking (không cần theo dõi thay đổi)
        Task<List<Book>> GetAllAsync();
        Task<Book?> GetByIdAsync(int id);

        // Đọc để CHỈNH SỬA (Edit / Stock update) -> có Tracking để EF theo dõi thay đổi entity
        Task<Book?> GetByIdForUpdateAsync(int id);

        Task<List<Book>> SearchAsync(string? keyword, int? genreId, decimal? minPrice);

        Task<List<Book>> FilterAsync(int? genreId, int? publisherId, decimal? minPrice, decimal? maxPrice);

        Task<bool> BookCodeExistsAsync(string bookCode);

        Task AddAsync(Book book);

        void Update(Book book);

        Task<int> SaveChangesAsync();
    }
}
