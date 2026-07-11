using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using MiniBookstoreCatalogMVC.Data;
using MiniBookstoreCatalogMVC.Models;
using MiniBookstoreCatalogMVC.Options;
using MiniBookstoreCatalogMVC.Repositories;
using MiniBookstoreCatalogMVC.Services;
using Serilog;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// ── Lab05: Serilog ───────────────────────────────────────────
// Đọc cấu hình từ section "Serilog" trong appsettings.json (MinimumLevel, Override cho
// Microsoft / Microsoft.EntityFrameworkCore.Database.Command...), ghi log ra Console (khi debug)
// và ra file logs/lab05-yyyyMMdd.txt (rolling theo ngày). Dùng builder.Host.UseSerilog() thay thế
// hoàn toàn hệ thống logging mặc định của ASP.NET Core.
builder.Host.UseSerilog((context, services, configuration) =>
    configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .WriteTo.File(
            path: "logs/lab05-.txt",
            rollingInterval: RollingInterval.Day,
            // Lab05: shared = true để cho phép đọc file log ĐỒNG THỜI khi Serilog vẫn đang ghi
            // (cần thiết cho tính năng AuditLogs - đọc trực tiếp file log). Nếu không bật, sẽ
            // gặp IOException "process cannot access the file" khi có request tới /AuditLogs
            // trong lúc Serilog đang flush ghi log.
            shared: true));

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
           .ConfigureWarnings(w => w.Ignore(
               RelationalEventId.PendingModelChangesWarning,
               // Lab05: SaleItem.BookId là FK bắt buộc nhưng Book có Global Query Filter
               // (soft delete) còn SaleItem thì không - đây là hành vi CHỦ ĐÍCH: lịch sử bán
               // hàng (SaleItem) phải giữ nguyên kể cả khi Book bị xóa mềm sau đó, nên bỏ qua
               // cảnh báo này thay vì thêm filter tương tự cho SaleItem.
               CoreEventId.PossibleIncorrectRequiredNavigationWithQueryFilterInteractionWarning)));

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

// ── Lab06: Identity + Cookie Authentication ──────────────────
// AddIdentity đăng ký UserManager/SignInManager/RoleManager + toàn bộ hạ tầng Cookie
// Authentication mặc định của Identity. AddEntityFrameworkStores trỏ Identity dùng CHUNG
// BookStoreDbContext (đã đổi sang IdentityDbContext<ApplicationUser>) thay vì tạo DbContext riêng.
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        // Giữ yêu cầu mật khẩu ở mức vừa phải cho môi trường học tập/demo.
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
        options.Password.RequiredLength = 6;
    })
    .AddEntityFrameworkStores<BookStoreDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

// ── Lab06: Authorization Policy ───────────────────────────────
// Đặt tên Policy theo domain Bookstore (CanViewBook/CanManageBook...), KHÔNG dùng lại
// tên Product/Order như tài liệu Lab06 Mini Shop mặc định.
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("CanViewBook", policy => policy.RequireRole("Admin", "Staff"));
    options.AddPolicy("CanManageBook", policy => policy.RequireRole("Admin"));
    options.AddPolicy("CanViewAuditLog", policy => policy.RequireRole("Admin"));
    options.AddPolicy("CanUploadBookCover", policy => policy.RequireRole("Admin"));

    // Feature 1 (Câu 2): tách quyền "điều chỉnh tồn kho" ra khỏi CanManageBook.
    // Admin vẫn có toàn quyền (đã RequireRole Admin ở CanManageBook); Staff được thêm quyền
    // này để chỉ điều chỉnh SỐ LƯỢNG tồn kho, KHÔNG được Create/Edit (sửa giá)/Delete/Restore.
    options.AddPolicy("CanAdjustStock", policy => policy.RequireRole("Admin", "Staff"));
});

// ── Lab06: AuditLog (DB) + Upload ảnh bìa sách ────────────────
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IAuditLogService, AuditLogService>();
builder.Services.AddScoped<IFileUploadService, FileUploadService>();

// ── Lab05: ProblemDetails ─────────────────────────────────────
// Chuẩn hóa body lỗi (400/404/500...) theo RFC 7807, gắn thêm traceId + timestamp
// để dễ tra log Serilog tương ứng với request bị lỗi.
builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
    {
        context.ProblemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier;
        context.ProblemDetails.Extensions["timestamp"] = DateTime.UtcNow.ToString("O");
    };
});

// ── Lab05: Health Check ───────────────────────────────────────
// "self" (tag: live) - app đang chạy, không phụ thuộc DB.
// "database" (tag: ready) - app đã sẵn sàng phục vụ request cần DB (kiểm tra kết nối thật).
builder.Services.AddHealthChecks()
    .AddCheck("self", () => HealthCheckResult.Healthy("Application is running."), tags: new[] { "live" })
    .AddDbContextCheck<BookStoreDbContext>("database", tags: new[] { "ready" });

var app = builder.Build();

// ── Áp dụng Migration + Seed khi khởi động (chỉ khi EnableSeedData = true) ───
// EnableSeedData nằm trong Options Pattern -> đổi appsettings.json là bật/tắt được,
// không cần sửa code. Seed dữ liệu thật sự nằm trong Migration 2 (SeedInitialData),
// Migration 3 (AddBookCode) và Migration 4 (AddBookSafeCrudFields); dòng này chỉ quyết định
// có tự động chạy Database.Migrate() lúc khởi động hay không (tiện cho môi trường học tập/demo).
using (var scope = app.Services.CreateScope())
{
    var settings = scope.ServiceProvider.GetRequiredService<IOptions<BookStoreSettings>>().Value;
    if (settings.EnableSeedData)
    {
        var db = scope.ServiceProvider.GetRequiredService<BookStoreDbContext>();
        db.Database.Migrate();

        // Lab06: seed Role (Admin/Staff/User) + 3 tài khoản demo, chạy SAU khi migrate xong
        // (cần bảng AspNetRoles/AspNetUsers đã tồn tại).
        await IdentitySeeder.SeedAsync(scope.ServiceProvider);
    }
}

// ── Middleware Pipeline ──────────────────────────────────────
// Lab05: Development hiển thị chi tiết lỗi (stack trace) để debug; Production giấu hết,
// chỉ hiển thị trang lỗi chung + bật HSTS (bắt buộc HTTPS ở trình duyệt).
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Lab05: các mã lỗi HTTP không có exception (404, 403...) -> render lại qua Home/StatusCode
// thay vì trang trắng mặc định của trình duyệt.
app.UseStatusCodePagesWithReExecute("/Home/StatusCode", "?code={0}");

app.UseSerilogRequestLogging();

app.UseStaticFiles();

app.UseRouting();

// Lab06: UseAuthentication PHẢI đứng TRƯỚC UseAuthorization - Authentication xác định
// "bạn là ai" (đọc cookie -> gán HttpContext.User), Authorization mới quyết định "bạn được
// làm gì" dựa trên User đã xác định ở bước trước. Nếu đảo thứ tự, Authorization luôn thấy
// User rỗng -> mọi request đều bị coi là Anonymous.
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// ── Lab05: Health Check endpoints ────────────────────────────
app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("live")
});
// Feature 3 (demo Lab05 nâng cao): /health/ready trả JSON chi tiết hơn mặc định của
// AddHealthChecks() - gồm status tổng, danh sách từng check (tên/status/mô tả/thời gian chạy)
// thay vì chỉ trả text "Healthy"/"Unhealthy" đơn thuần. Không lộ chi tiết nhạy cảm (connection
// string, exception message nội bộ...) - chỉ dùng Description do health check tự khai báo.
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready"),
    ResponseWriter = WriteHealthCheckResponseAsync
});

// ── Lab05: Minimal API - GET /api/books/{id} ─────────────────
// Đây là điểm DUY NHẤT trong project dùng Minimal API (theo đúng yêu cầu bài Lab05),
// toàn bộ phần còn lại vẫn giữ nguyên kiến trúc Controller -> Service -> Repository.
// Dùng AsNoTracking() (chỉ đọc) + map sang DTO gọn (BookApiResponse) để tránh vòng lặp
// navigation property (Book -> SaleItems -> Book -> ...) khi serialize JSON.
// Global Query Filter (!IsDeleted) tự động áp dụng nên không cần lọc IsDeleted thủ công.
app.MapGet("/api/books/{id:int}", async (int id, BookStoreDbContext db, HttpContext http) =>
{
    var book = await db.Books
        .AsNoTracking()
        .Where(b => b.Id == id)
        .Select(b => new BookApiResponse(
            b.Id, b.BookCode, b.ISBN, b.Title, b.Author, b.Price, b.QuantityInStock, b.PublishedYear))
        .FirstOrDefaultAsync();

    if (book is null)
    {
        // Feature 3: bổ sung errorCode (mã lỗi ổn định, dùng cho client/FE phân biệt loại lỗi
        // mà không cần parse chuỗi "title"/"detail" - vốn có thể đổi ngôn ngữ/nội dung).
        // traceId + timestamp đã được gắn tự động ở CustomizeProblemDetails phía trên.
        return Results.Problem(
            type: "https://tools.ietf.org/html/rfc7231#section-6.5.4",
            title: "Book not found",
            detail: $"Không tìm thấy sách với Id = {id} (hoặc đã bị xóa).",
            statusCode: StatusCodes.Status404NotFound,
            instance: http.Request.Path,
            extensions: new Dictionary<string, object?>
            {
                ["errorCode"] = "BOOK_NOT_FOUND"
            });
    }

    return Results.Ok(book);
});

app.Run();

// Feature 3: ResponseWriter tùy chỉnh cho /health/ready - trả JSON có cấu trúc rõ ràng để
// dễ kiểm tra/truy vết (status tổng + từng check con), thay vì chuỗi text mặc định.
static Task WriteHealthCheckResponseAsync(HttpContext context, HealthReport report)
{
    context.Response.ContentType = "application/json; charset=utf-8";

    var payload = new
    {
        status = report.Status.ToString(),
        totalDurationMs = Math.Round(report.TotalDuration.TotalMilliseconds, 2),
        checks = report.Entries.Select(entry => new
        {
            name = entry.Key,
            status = entry.Value.Status.ToString(),
            // Description do health check tự khai báo (vd: "Application is running.");
            // KHÔNG đưa entry.Value.Exception (có thể chứa connection string/SQL) vào response.
            description = entry.Value.Description ?? (entry.Value.Status == HealthStatus.Healthy
                ? "OK"
                : "Kiểm tra thất bại, xem log server để biết chi tiết."),
            durationMs = Math.Round(entry.Value.Duration.TotalMilliseconds, 2)
        })
    };

    return context.Response.WriteAsync(JsonSerializer.Serialize(payload));
}

// Lab05: DTO gọn cho Minimal API GET /api/books/{id}, không trả thẳng entity Book
// (tránh lộ RowVersion/navigation property vòng lặp).
public record BookApiResponse(
    int Id,
    string BookCode,
    string ISBN,
    string Title,
    string Author,
    decimal Price,
    int QuantityInStock,
    int PublishedYear);
