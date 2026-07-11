using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using MiniBookstoreCatalogMVC.Data;

#nullable disable

namespace MiniBookstoreCatalogMVC.Migrations
{
    // Migration 3 - AddBookCode (Feature 3).
    // Bổ sung cột BookCode (Required, MaxLength 20, Unique) vào bảng Books đã có dữ liệu,
    // sau đó cập nhật (Update Seed) giá trị BookCode cho 10 dòng sách đã seed ở Migration 2.
    // UpdateData được thay bằng SQL thuần (Sql()) cùng lý do như Migration 2 - SeedInitialData:
    // tránh lỗi "no entity type mapped" khi các migration được soạn thủ công, không có Designer.
    [DbContext(typeof(BookStoreDbContext))]
    [Migration("20260701000003_AddBookCode")]
    public partial class AddBookCode : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Thêm cột với defaultValue "" để không vi phạm NOT NULL trên các dòng đã tồn tại,
            // sau đó các câu UPDATE bên dưới sẽ điền giá trị thật cho từng dòng.
            migrationBuilder.AddColumn<string>(
                name: "BookCode",
                table: "Books",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            // Update Seed: gán BookCode cho các sách đã seed ở Migration 2 - SeedInitialData
            migrationBuilder.Sql(@"
                UPDATE Books SET BookCode = N'BK001' WHERE Id = 1;
                UPDATE Books SET BookCode = N'BK002' WHERE Id = 2;
                UPDATE Books SET BookCode = N'BK003' WHERE Id = 3;
                UPDATE Books SET BookCode = N'BK004' WHERE Id = 4;
                UPDATE Books SET BookCode = N'BK005' WHERE Id = 5;
                UPDATE Books SET BookCode = N'BK006' WHERE Id = 6;
                UPDATE Books SET BookCode = N'BK007' WHERE Id = 7;
                UPDATE Books SET BookCode = N'BK008' WHERE Id = 8;
                UPDATE Books SET BookCode = N'BK009' WHERE Id = 9;
                UPDATE Books SET BookCode = N'BK010' WHERE Id = 10;
            ");

            migrationBuilder.CreateIndex(
                name: "IX_Books_BookCode",
                table: "Books",
                column: "BookCode",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(name: "IX_Books_BookCode", table: "Books");
            migrationBuilder.DropColumn(name: "BookCode", table: "Books");
        }
    }
}
