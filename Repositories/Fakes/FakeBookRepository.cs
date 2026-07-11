using MiniBookstoreCatalogMVC.Models;

namespace MiniBookstoreCatalogMVC.Repositories.Fakes
{
    // Minimal Test Mindset:
    // Vì BookService chỉ phụ thuộc vào IBookRepository (interface), ta có thể thay thế
    // BookRepository (EF Core + SQL Server) bằng FakeBookRepository (in-memory List)
    // khi viết Unit Test cho BookService, mà KHÔNG cần sửa BookService hay cần DB thật.
    //
    // Ví dụ Unit Test (không cần project Test riêng cũng minh họa được ý tưởng):
    //
    //   // Arrange
    //   var fakeRepo = new FakeBookRepository();
    //   var settings = Options.Create(new BookStoreSettings { LowStockThreshold = 5 });
    //   var service = new BookService(fakeRepo, settings);
    //
    //   // Act
    //   var lowStock = await service.GetLowStockBooksAsync();
    //
    //   // Assert
    //   Assert.Single(lowStock); // chỉ có 1 cuốn tồn kho = 2 trong dữ liệu giả lập bên dưới
    public class FakeBookRepository : IBookRepository
    {
        private readonly List<Book> _books = new()
        {
            new Book { Id = 1, BookCode = "BK001", Title = "Fake Book A", Author = "Tester", Price = 100000, QuantityInStock = 2, GenreId = 1, PublisherId = 1 },
            new Book { Id = 2, BookCode = "BK002", Title = "Fake Book B", Author = "Tester", Price = 200000, QuantityInStock = 20, GenreId = 1, PublisherId = 1 },
        };

        public Task<List<Book>> GetAllAsync() => Task.FromResult(_books);

        public Task<Book?> GetByIdAsync(int id)
            => Task.FromResult(_books.FirstOrDefault(b => b.Id == id));

        public Task<Book?> GetByIdForUpdateAsync(int id)
            => Task.FromResult(_books.FirstOrDefault(b => b.Id == id));

        public Task<List<Book>> SearchAsync(string? keyword, int? genreId, decimal? minPrice,
            int? minQuantity = null, int? maxQuantity = null)
            => Task.FromResult(_books);

        public Task<List<Book>> FilterAsync(int? genreId, int? publisherId, decimal? minPrice, decimal? maxPrice)
            => Task.FromResult(_books);

        public Task<bool> BookCodeExistsAsync(string bookCode, int? excludeId = null)
            => Task.FromResult(_books.Any(b => b.BookCode == bookCode && (!excludeId.HasValue || b.Id != excludeId.Value)));

        public Task AddAsync(Book book)
        {
            book.Id = _books.Count == 0 ? 1 : _books.Max(b => b.Id) + 1;
            _books.Add(book);
            return Task.CompletedTask;
        }

        public void Update(Book book)
        {
            var index = _books.FindIndex(b => b.Id == book.Id);
            if (index >= 0) _books[index] = book;
        }

        public Task<int> SaveChangesAsync() => Task.FromResult(1);

        // ── Lab05: Soft Delete / Trash / Concurrency (fake, in-memory) ─────

        public Task<List<Book>> GetTrashAsync()
            => Task.FromResult(_books.Where(b => b.IsDeleted).ToList());

        public Task<Book?> GetDeletedByIdForUpdateAsync(int id)
            => Task.FromResult(_books.FirstOrDefault(b => b.Id == id && b.IsDeleted));

        // Fake không có Change Tracker thật, nên chỉ cần no-op để thỏa interface -
        // Unit Test cho concurrency nên test trực tiếp qua BookRepository + InMemory/SQLite DbContext.
        public void SetOriginalRowVersion(Book book, byte[] rowVersion)
        {
        }
    }
}
