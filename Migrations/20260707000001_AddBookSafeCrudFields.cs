using System;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using MiniBookstoreCatalogMVC.Data;

#nullable disable

namespace MiniBookstoreCatalogMVC.Migrations
{
    // Migration 4 - Lab05: AddBookSafeCrudFields.
    // - Đổi tên LastUpdated -> UpdatedAt (nullable) để khớp field mới trong Model.
    // - Thêm CreatedAt (audit), IsDeleted/DeletedAt (soft delete), RowVersion (optimistic concurrency).
    // Migration này được soạn thủ công (môi trường chỉnh sửa không có sẵn .NET SDK để chạy
    // `dotnet ef migrations add`), cùng cách làm với Migration 2 và 3 trước đó. Khi chạy ở máy
    // có .NET SDK, có thể dùng thẳng file này với `dotnet ef database update`.
    [DbContext(typeof(BookStoreDbContext))]
    [Migration("20260707000001_AddBookSafeCrudFields")]
    public partial class AddBookSafeCrudFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Đổi tên cột LastUpdated -> UpdatedAt, đồng thời cho phép NULL (Model đổi thành DateTime?)
            migrationBuilder.RenameColumn(
                name: "LastUpdated",
                table: "Books",
                newName: "UpdatedAt");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "Books",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETDATE()");

            // CreatedAt - audit. defaultValue tạm để không vi phạm NOT NULL trên dòng cũ,
            // sau đó UPDATE bên dưới gán lại giá trị chuẩn (FixedDate) cho 10 sách đã seed.
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Books",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Books",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Books",
                type: "datetime2",
                nullable: true);

            // RowVersion - SQL Server tự sinh + tự tăng giá trị này ở mỗi lần UPDATE,
            // không cần (và không thể) gán defaultValue thủ công.
            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "Books",
                type: "rowversion",
                rowVersion: true,
                nullable: false);

            // Update Seed: đồng bộ CreatedAt cho 10 sách đã seed ở Migration 2 - SeedInitialData
            // về đúng FixedDate (2026-01-01) khớp với BookStoreDbContextModelSnapshot.
            migrationBuilder.Sql(@"
                UPDATE Books SET CreatedAt = '2026-01-01' WHERE Id BETWEEN 1 AND 10;
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "RowVersion", table: "Books");
            migrationBuilder.DropColumn(name: "DeletedAt", table: "Books");
            migrationBuilder.DropColumn(name: "IsDeleted", table: "Books");
            migrationBuilder.DropColumn(name: "CreatedAt", table: "Books");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "Books",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "Books",
                newName: "LastUpdated");
        }
    }
}
