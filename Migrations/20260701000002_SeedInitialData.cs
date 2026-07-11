using System;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using MiniBookstoreCatalogMVC.Data;

#nullable disable

namespace MiniBookstoreCatalogMVC.Migrations
{
    // Migration 2 - SeedInitialData.
    // Dùng SQL thuần (migrationBuilder.Sql) thay vì InsertData/UpdateData vì các API đó cần
    // EF tra cứu "model" tương ứng với đúng thời điểm của migration này để suy ra kiểu cột;
    // do các migration ở project này được soạn thủ công (không có file Designer đi kèm mà
    // `dotnet ef migrations add` thường tự sinh), EF không có đủ thông tin đó và sẽ báo lỗi
    // "There is no entity type mapped to the table ...". SQL thuần không phụ thuộc vào model
    // nên luôn chạy đúng, đồng thời vẫn đảm bảo đúng thứ tự Migration 1 → 2 → 3.
    [DbContext(typeof(BookStoreDbContext))]
    [Migration("20260701000002_SeedInitialData")]
    public partial class SeedInitialData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                SET IDENTITY_INSERT Genres ON;
                INSERT INTO Genres (Id, Name, Description) VALUES
                    (1, N'Technology', N'Sách công nghệ, lập trình'),
                    (2, N'Self-Help', N'Sách kỹ năng, phát triển bản thân'),
                    (3, N'Fiction', N'Tiểu thuyết, văn học');
                SET IDENTITY_INSERT Genres OFF;
            ");

            migrationBuilder.Sql(@"
                SET IDENTITY_INSERT Publishers ON;
                INSERT INTO Publishers (Id, Name, Address) VALUES
                    (1, N'Addison-Wesley', N'Boston, USA'),
                    (2, N'O''Reilly Media', N'California, USA'),
                    (3, N'Manning Publications', N'New York, USA'),
                    (4, N'Avery', N'New York, USA');
                SET IDENTITY_INSERT Publishers OFF;
            ");

            migrationBuilder.Sql(@"
                SET IDENTITY_INSERT Books ON;
                INSERT INTO Books (Id, ISBN, Title, Author, Price, QuantityInStock, PublishedYear, LastUpdated, GenreId, PublisherId) VALUES
                    (1,  N'9780132350884', N'Clean Code', N'Robert C. Martin', 350000, 12, 2008, '2026-01-01', 1, 1),
                    (2,  N'9780135957059', N'The Pragmatic Programmer', N'Andrew Hunt', 320000, 3, 1999, '2026-01-01', 1, 1),
                    (3,  N'9781617294617', N'ASP.NET Core in Action', N'Andrew Lock', 520000, 8, 2018, '2026-01-01', 1, 3),
                    (4,  N'9780596007126', N'Head First Design Patterns', N'Eric Freeman', 420000, 0, 2004, '2026-01-01', 1, 2),
                    (5,  N'9780134757599', N'Refactoring', N'Martin Fowler', 380000, 2, 1999, '2026-01-01', 1, 1),
                    (6,  N'9781617294532', N'C# in Depth', N'Jon Skeet', 450000, 15, 2019, '2026-01-01', 1, 3),
                    (7,  N'9780134685991', N'Effective Java', N'Joshua Bloch', 390000, 0, 2017, '2026-01-01', 1, 1),
                    (8,  N'9780262046305', N'Introduction to Algorithms', N'Thomas H. Cormen', 680000, 6, 2022, '2026-01-01', 1, 2),
                    (9,  N'9780735211292', N'Atomic Habits', N'James Clear', 220000, 35, 2018, '2026-01-01', 2, 4),
                    (10, N'9781455586691', N'Deep Work', N'Cal Newport', 195000, 4, 2016, '2026-01-01', 2, 4);
                SET IDENTITY_INSERT Books OFF;
            ");

            migrationBuilder.Sql(@"
                SET IDENTITY_INSERT Sales ON;
                INSERT INTO Sales (Id, SaleDate, TotalAmount, CustomerName) VALUES
                    (1, '2026-01-01', 670000, N'Khách lẻ'),
                    (2, '2026-01-02', 220000, N'Khách lẻ');
                SET IDENTITY_INSERT Sales OFF;
            ");

            migrationBuilder.Sql(@"
                SET IDENTITY_INSERT SaleItems ON;
                INSERT INTO SaleItems (Id, SaleId, BookId, Quantity, UnitPrice) VALUES
                    (1, 1, 1, 1, 350000),
                    (2, 1, 5, 1, 320000),
                    (3, 2, 9, 1, 220000);
                SET IDENTITY_INSERT SaleItems OFF;
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM SaleItems WHERE Id IN (1, 2, 3);");
            migrationBuilder.Sql("DELETE FROM Sales WHERE Id IN (1, 2);");
            migrationBuilder.Sql("DELETE FROM Books WHERE Id BETWEEN 1 AND 10;");
            migrationBuilder.Sql("DELETE FROM Publishers WHERE Id IN (1, 2, 3, 4);");
            migrationBuilder.Sql("DELETE FROM Genres WHERE Id IN (1, 2, 3);");
        }
    }
}
