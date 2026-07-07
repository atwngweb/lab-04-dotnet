using Microsoft.EntityFrameworkCore;
using MiniBookstoreCatalogMVC.Data;
using MiniBookstoreCatalogMVC.Models;

namespace MiniBookstoreCatalogMVC.Repositories
{
    // Repository chỉ chứa truy vấn dữ liệu thuần túy (Data Access).
    // KHÔNG chứa business rule (ví dụ: không tự tính low-stock ở đây, việc đó thuộc về Service).
    public class BookRepository : IBookRepository
    {
        private readonly BookStoreDbContext _context;

        public BookRepository(BookStoreDbContext context)
        {
            _context = context;
        }

        // Book List -> chỉ hiển thị, dùng AsNoTracking để giảm chi phí Change Tracker
        public async Task<List<Book>> GetAllAsync()
            => await _context.Books
                .AsNoTracking()
                .Include(b => b.Genre)
                .Include(b => b.Publisher)
                .OrderBy(b => b.Title)
                .ToListAsync();

        // Book Detail -> chỉ hiển thị -> AsNoTracking
        public async Task<Book?> GetByIdAsync(int id)
            => await _context.Books
                .AsNoTracking()
                .Include(b => b.Genre)
                .Include(b => b.Publisher)
                .FirstOrDefaultAsync(b => b.Id == id);

        // Book Edit / Stock Update -> CÓ tracking vì sau đó Service sẽ thay đổi thuộc tính
        // rồi gọi SaveChangesAsync; EF cần theo dõi entity để biết cột nào đã đổi.
        public async Task<Book?> GetByIdForUpdateAsync(int id)
            => await _context.Books
                .Include(b => b.Genre)
                .Include(b => b.Publisher)
                .FirstOrDefaultAsync(b => b.Id == id);

        public async Task<List<Book>> SearchAsync(string? keyword, int? genreId, decimal? minPrice)
        {
            var query = _context.Books
                .AsNoTracking()
                .Include(b => b.Genre)
                .Include(b => b.Publisher)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
                query = query.Where(b =>
                    b.BookCode.Contains(keyword) ||
                    b.Title.Contains(keyword) ||
                    b.Author.Contains(keyword));

            if (genreId.HasValue)
                query = query.Where(b => b.GenreId == genreId.Value);

            if (minPrice.HasValue)
                query = query.Where(b => b.Price >= minPrice.Value);

            return await query.ToListAsync();
        }

        // Feature 2 - Books/Filter: Repository -> AsNoTracking -> Service -> ViewModel
        public async Task<List<Book>> FilterAsync(int? genreId, int? publisherId, decimal? minPrice, decimal? maxPrice)
        {
            var query = _context.Books
                .AsNoTracking()
                .Include(b => b.Genre)
                .Include(b => b.Publisher)
                .AsQueryable();

            if (genreId.HasValue)
                query = query.Where(b => b.GenreId == genreId.Value);

            if (publisherId.HasValue)
                query = query.Where(b => b.PublisherId == publisherId.Value);

            if (minPrice.HasValue)
                query = query.Where(b => b.Price >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(b => b.Price <= maxPrice.Value);

            return await query.OrderBy(b => b.Title).ToListAsync();
        }

        public async Task<bool> BookCodeExistsAsync(string bookCode)
            => await _context.Books.AnyAsync(b => b.BookCode == bookCode);

        public async Task AddAsync(Book book)
            => await _context.Books.AddAsync(book);

        public void Update(Book book)
            => _context.Books.Update(book);

        public async Task<int> SaveChangesAsync()
            => await _context.SaveChangesAsync();
    }
}
