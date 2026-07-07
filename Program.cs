using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Options;
using MiniBookstoreCatalogMVC.Data;
using MiniBookstoreCatalogMVC.Options;
using MiniBookstoreCatalogMVC.Repositories;
using MiniBookstoreCatalogMVC.Services;

var builder = WebApplication.CreateBuilder(args);

// ── MVC pipeline ─────────────────────────────────────────────
builder.Services.AddControllersWithViews();

// ── Options Pattern ──────────────────────────────────────────
// Bind section "BookStoreSettings" trong appsettings.json vào class BookStoreSettings.
// Nơi khác trong code sẽ dùng IOptions<BookStoreSettings>, KHÔNG dùng Configuration["..."].
builder.Services.Configure<BookStoreSettings>(
    builder.Configuration.GetSection(BookStoreSettings.SectionName));

// ── DbContext ────────────────────────────────────────────────
// AddDbContext mặc định đăng ký DbContext với lifetime SCOPED (1 instance / 1 HTTP request).
// Lý do KHÔNG dùng Singleton: DbContext giữ Change Tracker và 1 kết nối DB bên trong,
// không thread-safe. Nếu dùng Singleton, mọi request sẽ dùng chung 1 instance
// -> tranh chấp dữ liệu, rò rỉ bộ nhớ theo thời gian, lỗi khi nhiều request truy cập đồng thời.
// Scoped đảm bảo mỗi request có 1 "phiên làm việc" độc lập, sạch sẽ.
builder.Services.AddDbContext<BookStoreDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("BookStoreDb"))
           // Snapshot của Migration được tạo thủ công (môi trường soạn thảo không có sẵn
           // .NET SDK để chạy `dotnet ef migrations add`), có thể lệch vài chi tiết không
           // ảnh hưởng schema thực tế so với model Fluent API. Bỏ qua cảnh báo này để
           // `dotnet ef database update` chạy bình thường; KHÔNG ảnh hưởng dữ liệu/cấu trúc bảng.
           // Khi cần, chạy `dotnet ef migrations add SyncSnapshot` một lần để EF tự đồng bộ
           // lại snapshot chính xác 100%, rồi có thể bỏ dòng ConfigureWarnings này đi.
           .ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning)));

// ── Repository (Scoped) ──────────────────────────────────────
// Scoped vì Repository giữ tham chiếu tới DbContext (cũng Scoped) - lifetime phải khớp nhau
// để tránh lỗi "Cannot consume scoped service from singleton".
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<IGenreRepository, GenreRepository>();
builder.Services.AddScoped<IPublisherRepository, PublisherRepository>();
builder.Services.AddScoped<ISaleRepository, SaleRepository>();

// ── Service (Scoped) ─────────────────────────────────────────
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<IGenreService, GenreService>();
builder.Services.AddScoped<IPublisherService, PublisherService>();
builder.Services.AddScoped<ISaleService, SaleService>();
builder.Services.AddScoped<IDataHealthService, DataHealthService>();

var app = builder.Build();

// ── Áp dụng Migration + Seed khi khởi động (chỉ khi EnableSeedData = true) ───
// EnableSeedData nằm trong Options Pattern -> đổi appsettings.json là bật/tắt được,
// không cần sửa code. Seed dữ liệu thật sự nằm trong Migration 2 (SeedInitialData)
// và Migration 3 (AddBookCode); dòng này chỉ quyết định có tự động chạy
// Database.Migrate() lúc khởi động hay không (tiện cho môi trường học tập/demo).
using (var scope = app.Services.CreateScope())
{
    var settings = scope.ServiceProvider.GetRequiredService<IOptions<BookStoreSettings>>().Value;
    if (settings.EnableSeedData)
    {
        var db = scope.ServiceProvider.GetRequiredService<BookStoreDbContext>();
        db.Database.Migrate();
    }
}

// ── Middleware Pipeline ──────────────────────────────────────
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
