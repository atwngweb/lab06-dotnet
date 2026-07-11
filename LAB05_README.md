# Lab05 — Mini Bookstore: Product CRUD, Validation, Soft Delete & Observability
(áp dụng cho entity **Book**, dựa trên project Lab04 có sẵn)

## Tóm tắt các quyết định thiết kế quan trọng

1. **`LastUpdated` → `UpdatedAt`**: đổi tên hẳn (không giữ cả 2), thêm mới `CreatedAt`.
   Lý do: tránh 2 field trùng ý nghĩa "lần sửa gần nhất". Migration
   `20260707000001_AddBookSafeCrudFields` dùng `RenameColumn` (không mất dữ liệu cũ) +
   backfill `CreatedAt = 2026-01-01` cho 10 sách đã seed.

2. **BookCode unique kể cả với sách đã soft-delete**: index `IsUnique()` giữ nguyên trên
   toàn bảng, KHÔNG lọc theo `IsDeleted`. Hệ quả bắt buộc:
   `BookRepository.BookCodeExistsAsync()` phải dùng `.IgnoreQueryFilters()` để kiểm tra
   đúng với constraint thật của DB (nếu không sẽ có trường hợp code "tưởng" hợp lệ nhưng
   `SaveChangesAsync()` ném `DbUpdateException` do vi phạm unique index).

3. **Optimistic Concurrency**: `Book.RowVersion` ([Timestamp], cột `rowversion` trong SQL
   Server). Luồng Edit: `BookEditViewModel.RowVersion` (base64, hidden field) →
   `BookRepository.SetOriginalRowVersion()` gán vào `Entry().OriginalValue` →
   `SaveChangesAsync()` tự so sánh, ném `DbUpdateConcurrencyException` nếu khác →
   **Controller** bắt exception này (Service chỉ throw), hiển thị lỗi vào `ModelState`.

4. **3 ViewModel mới**: `BookEditViewModel`, `BookDeleteViewModel` (không tái dùng
   `BookDetailViewModel` — tách riêng cho gọn, đúng mục đích màn hình), `BookTrashItemViewModel`.

5. **Soft Delete**: Global Query Filter `HasQueryFilter(b => !b.IsDeleted)` trên
   `BookStoreDbContext`. Mọi truy vấn qua Repository (List/Search/Filter/Detail) tự động
   chỉ thấy sách chưa xóa. Trash/Restore/kiểm tra trùng BookCode dùng
   `.IgnoreQueryFilters()` tường minh.

6. **Kiến trúc giữ nguyên**: Controller → Service → Repository. Chỉ riêng
   `GET /api/books/{id:int}` dùng Minimal API (theo đúng yêu cầu bài), truy vấn thẳng
   `BookStoreDbContext` (AsNoTracking + map DTO gọn `BookApiResponse`, không trả entity).

## File mới / thay đổi chính

| Khu vực | File |
|---|---|
| Model | `Models/Book.cs` (CreatedAt, UpdatedAt, IsDeleted, DeletedAt, RowVersion) |
| DbContext | `Data/BookStoreDbContext.cs` (query filter, rowversion, index) |
| Migration | `Migrations/20260707000001_AddBookSafeCrudFields.cs` |
| ViewModel | `BookEditViewModel`, `BookDeleteViewModel`, `BookTrashItemViewModel`, `DashboardViewModel`, `AuditLogEntryViewModel` |
| Repository | `IBookRepository` / `BookRepository` — `BookCodeExistsAsync(excludeId)`, `GetTrashAsync`, `GetDeletedByIdForUpdateAsync`, `SetOriginalRowVersion` |
| Service | `IBookService` / `BookService` — `GetEditAsync`, `UpdateAsync`, `SoftDeleteAsync`, `GetDeleteConfirmAsync`, `GetTrashAsync`, `RestoreAsync`, `GetDashboardStatsAsync` + `ILogger<BookService>` |
| Controller | `BooksController` — `Edit` (GET/POST), `Delete` (GET/POST), `Trash`, `Restore`; `HomeController` — Dashboard + `StatusCode` + `Error`; `AuditLogsController` (tuỳ chọn) |
| View | `Books/Edit.cshtml`, `Books/Delete.cshtml`, `Books/Trash.cshtml`, `Home/StatusCode.cshtml`, `AuditLogs/Index.cshtml`; cập nhật `Index`, `Detail`, `_BookCard`, `_Layout`, `Home/Index` |
| Hạ tầng | `Program.cs` (Serilog, Health Check, ProblemDetails, Minimal API, exception handling theo môi trường), `appsettings.json` (section `Serilog`), `.csproj` (packages mới), `.gitignore` |

## Chạy project (máy có .NET SDK)

```bash
cd lab-04-dotnet-main
dotnet restore
dotnet ef database update      # áp dụng migration AddBookSafeCrudFields
dotnet build
dotnet run
```

Kiểm tra nhanh:
- `/Books` → CRUD, Edit, Delete, Trash, Restore.
- `/Books/Trash` → danh sách đã xóa mềm.
- `/health/live`, `/health/ready` → Healthy.
- `/api/books/9999` → JSON lỗi `{ title, status, traceId, timestamp }`.
- `logs/lab05-yyyyMMdd.txt` → log Create/Edit/SoftDelete/Restore/concurrency error.
- `/AuditLogs` → xem log gần nhất (đọc trực tiếp file, không cần bảng DB riêng).
- Mở Edit 2 tab, lưu tab A rồi lưu tab B → tab B báo lỗi concurrency (đúng checklist bài).

## Lưu ý môi trường

Migration `20260707000001_AddBookSafeCrudFields.cs` được soạn thủ công (không có sẵn
`dotnet ef` trong môi trường chỉnh sửa) — cùng cách làm với Migration 2, 3 trước đó của
project. Nếu muốn EF tự sinh lại từ đầu, xóa file migration + snapshot cũ và chạy
`dotnet ef migrations add AddBookSafeCrudFields` trên máy có SDK, rồi so sánh/đối chiếu
lại nội dung với file đã có ở đây.
