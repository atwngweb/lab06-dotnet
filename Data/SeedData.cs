using Microsoft.EntityFrameworkCore;
using MiniBookstoreCatalogMVC.Models;

namespace MiniBookstoreCatalogMVC.Data
{
    // Dữ liệu seed tĩnh cho HasData. Giá trị ngày tháng phải cố định (không dùng DateTime.Now)
    // để EF Core không tạo migration mới mỗi lần build do giá trị seed "thay đổi".
    public static class SeedData
    {
        private static readonly DateTime FixedDate = new DateTime(2026, 1, 1);

        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Genre>().HasData(
                new Genre { Id = 1, Name = "Technology", Description = "Sách công nghệ, lập trình" },
                new Genre { Id = 2, Name = "Self-Help", Description = "Sách kỹ năng, phát triển bản thân" },
                new Genre { Id = 3, Name = "Fiction", Description = "Tiểu thuyết, văn học" }
            );

            modelBuilder.Entity<Publisher>().HasData(
                new Publisher { Id = 1, Name = "Addison-Wesley", Address = "Boston, USA" },
                new Publisher { Id = 2, Name = "O'Reilly Media", Address = "California, USA" },
                new Publisher { Id = 3, Name = "Manning Publications", Address = "New York, USA" },
                new Publisher { Id = 4, Name = "Avery", Address = "New York, USA" }
            );

            // Lab05: mỗi Book seed cần CreatedAt/UpdatedAt cố định (FixedDate) + IsDeleted = false
            // để tránh vi phạm NOT NULL và tránh EF tạo migration mới do giá trị "thay đổi".
            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, BookCode = "BK001", ISBN = "9780132350884", Title = "Clean Code", Author = "Robert C. Martin", Price = 350000, QuantityInStock = 12, PublishedYear = 2008, GenreId = 1, PublisherId = 1, CreatedAt = FixedDate, UpdatedAt = FixedDate, IsDeleted = false },
                new Book { Id = 2, BookCode = "BK002", ISBN = "9780135957059", Title = "The Pragmatic Programmer", Author = "Andrew Hunt", Price = 320000, QuantityInStock = 3, PublishedYear = 1999, GenreId = 1, PublisherId = 1, CreatedAt = FixedDate, UpdatedAt = FixedDate, IsDeleted = false },
                new Book { Id = 3, BookCode = "BK003", ISBN = "9781617294617", Title = "ASP.NET Core in Action", Author = "Andrew Lock", Price = 520000, QuantityInStock = 8, PublishedYear = 2018, GenreId = 1, PublisherId = 3, CreatedAt = FixedDate, UpdatedAt = FixedDate, IsDeleted = false },
                new Book { Id = 4, BookCode = "BK004", ISBN = "9780596007126", Title = "Head First Design Patterns", Author = "Eric Freeman", Price = 420000, QuantityInStock = 0, PublishedYear = 2004, GenreId = 1, PublisherId = 2, CreatedAt = FixedDate, UpdatedAt = FixedDate, IsDeleted = false },
                new Book { Id = 5, BookCode = "BK005", ISBN = "9780134757599", Title = "Refactoring", Author = "Martin Fowler", Price = 380000, QuantityInStock = 2, PublishedYear = 1999, GenreId = 1, PublisherId = 1, CreatedAt = FixedDate, UpdatedAt = FixedDate, IsDeleted = false },
                new Book { Id = 6, BookCode = "BK006", ISBN = "9781617294532", Title = "C# in Depth", Author = "Jon Skeet", Price = 450000, QuantityInStock = 15, PublishedYear = 2019, GenreId = 1, PublisherId = 3, CreatedAt = FixedDate, UpdatedAt = FixedDate, IsDeleted = false },
                new Book { Id = 7, BookCode = "BK007", ISBN = "9780134685991", Title = "Effective Java", Author = "Joshua Bloch", Price = 390000, QuantityInStock = 0, PublishedYear = 2017, GenreId = 1, PublisherId = 1, CreatedAt = FixedDate, UpdatedAt = FixedDate, IsDeleted = false },
                new Book { Id = 8, BookCode = "BK008", ISBN = "9780262046305", Title = "Introduction to Algorithms", Author = "Thomas H. Cormen", Price = 680000, QuantityInStock = 6, PublishedYear = 2022, GenreId = 1, PublisherId = 2, CreatedAt = FixedDate, UpdatedAt = FixedDate, IsDeleted = false },
                new Book { Id = 9, BookCode = "BK009", ISBN = "9780735211292", Title = "Atomic Habits", Author = "James Clear", Price = 220000, QuantityInStock = 35, PublishedYear = 2018, GenreId = 2, PublisherId = 4, CreatedAt = FixedDate, UpdatedAt = FixedDate, IsDeleted = false },
                new Book { Id = 10, BookCode = "BK010", ISBN = "9781455586691", Title = "Deep Work", Author = "Cal Newport", Price = 195000, QuantityInStock = 4, PublishedYear = 2016, GenreId = 2, PublisherId = 4, CreatedAt = FixedDate, UpdatedAt = FixedDate, IsDeleted = false }
            );

            modelBuilder.Entity<Sale>().HasData(
                new Sale { Id = 1, SaleDate = FixedDate, TotalAmount = 670000, CustomerName = "Khách lẻ" },
                new Sale { Id = 2, SaleDate = FixedDate.AddDays(1), TotalAmount = 220000, CustomerName = "Khách lẻ" }
            );

            modelBuilder.Entity<SaleItem>().HasData(
                new SaleItem { Id = 1, SaleId = 1, BookId = 1, Quantity = 1, UnitPrice = 350000 },
                new SaleItem { Id = 2, SaleId = 1, BookId = 5, Quantity = 1, UnitPrice = 320000 },
                new SaleItem { Id = 3, SaleId = 2, BookId = 9, Quantity = 1, UnitPrice = 220000 }
            );
        }
    }
}
