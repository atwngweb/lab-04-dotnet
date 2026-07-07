namespace MiniBookstoreCatalogMVC.Models
{
    // Book entity - ánh xạ tới bảng Books trong SQL Server qua EF Core
    public class Book
    {
        public int Id { get; set; }

        // Mã sách nội bộ, ví dụ BK001 (bổ sung ở Feature 3 - AddBookCode)
        public string BookCode { get; set; } = string.Empty;

        public string ISBN { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string Author { get; set; } = string.Empty;

        public decimal Price { get; set; }

        // Đổi tên từ StockQuantity (Lab03) -> QuantityInStock (Lab04) theo yêu cầu Entity
        public int QuantityInStock { get; set; }

        public int PublishedYear { get; set; }

        public DateTime LastUpdated { get; set; }

        // Khóa ngoại - Foreign Key tới Genre
        public int GenreId { get; set; }

        // Khóa ngoại - Foreign Key tới Publisher
        public int PublisherId { get; set; }

        // Navigation properties
        public Genre? Genre { get; set; }

        public Publisher? Publisher { get; set; }

        public ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
    }
}
