using Microsoft.EntityFrameworkCore;
using MiniBookstoreCatalogMVC.Models;

namespace MiniBookstoreCatalogMVC.Data
{
    // DbContext trung tâm - đại diện cho 1 "phiên làm việc" với SQL Server
    // Đăng ký lifetime Scoped trong Program.cs (xem giải thích tại đó)
    public class BookStoreDbContext : DbContext
    {
        public BookStoreDbContext(DbContextOptions<BookStoreDbContext> options)
            : base(options)
        {
        }

        public DbSet<Book> Books => Set<Book>();
        public DbSet<Genre> Genres => Set<Genre>();
        public DbSet<Publisher> Publishers => Set<Publisher>();
        public DbSet<Sale> Sales => Set<Sale>();
        public DbSet<SaleItem> SaleItems => Set<SaleItem>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ── Genre ─────────────────────────────────────────
            modelBuilder.Entity<Genre>(entity =>
            {
                entity.HasKey(g => g.Id);

                entity.Property(g => g.Name)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(g => g.Description)
                      .HasMaxLength(500);

                // Genre 1 - N Book
                entity.HasMany(g => g.Books)
                      .WithOne(b => b.Genre)
                      .HasForeignKey(b => b.GenreId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ── Publisher ─────────────────────────────────────
            modelBuilder.Entity<Publisher>(entity =>
            {
                entity.HasKey(p => p.Id);

                entity.Property(p => p.Name)
                      .IsRequired()
                      .HasMaxLength(150);

                entity.Property(p => p.Address)
                      .HasMaxLength(300);

                // Publisher 1 - N Book
                entity.HasMany(p => p.Books)
                      .WithOne(b => b.Publisher)
                      .HasForeignKey(b => b.PublisherId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ── Book ──────────────────────────────────────────
            modelBuilder.Entity<Book>(entity =>
            {
                entity.HasKey(b => b.Id);

                entity.Property(b => b.BookCode)
                      .IsRequired()
                      .HasMaxLength(20);

                entity.HasIndex(b => b.BookCode)
                      .IsUnique();

                entity.Property(b => b.ISBN)
                      .HasMaxLength(20);

                entity.Property(b => b.Title)
                      .IsRequired()
                      .HasMaxLength(250);

                entity.Property(b => b.Author)
                      .IsRequired()
                      .HasMaxLength(150);

                entity.Property(b => b.Price)
                      .HasColumnType("decimal(18,2)");

                entity.Property(b => b.LastUpdated)
                      .HasDefaultValueSql("GETDATE()");
            });

            // ── Sale ──────────────────────────────────────────
            modelBuilder.Entity<Sale>(entity =>
            {
                entity.HasKey(s => s.Id);

                entity.Property(s => s.TotalAmount)
                      .HasColumnType("decimal(18,2)");

                entity.Property(s => s.CustomerName)
                      .HasMaxLength(150);

                // Sale 1 - N SaleItem
                entity.HasMany(s => s.SaleItems)
                      .WithOne(si => si.Sale)
                      .HasForeignKey(si => si.SaleId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ── SaleItem ──────────────────────────────────────
            modelBuilder.Entity<SaleItem>(entity =>
            {
                entity.HasKey(si => si.Id);

                entity.Property(si => si.UnitPrice)
                      .HasColumnType("decimal(18,2)");

                // Book 1 - N SaleItem (không cascade delete để tránh xóa lịch sử bán hàng)
                entity.HasOne(si => si.Book)
                      .WithMany(b => b.SaleItems)
                      .HasForeignKey(si => si.BookId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ── Seed dữ liệu tĩnh qua Fluent API HasData ───────
            // (Insert thực tế được thực hiện ở Migration 2 - SeedInitialData
            //  và cập nhật BookCode ở Migration 3 - AddBookCode)
            SeedData.Seed(modelBuilder);
        }
    }
}
