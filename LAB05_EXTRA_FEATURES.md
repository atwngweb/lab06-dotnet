# Lab05 — 3 Feature bổ sung (chứng minh hiểu bài, không chỉ làm theo mẫu)

Toàn bộ dựa trên entity **Book** (dự án MiniBookstoreCatalogMVC). Cả 3 feature đều
đi đúng luồng **Controller → Service → Repository/DbContext**, giữ nguyên các nguyên tắc
đã học ở Lab05: validation, structured logging (Serilog), soft delete (Global Query Filter
`!IsDeleted`), optimistic concurrency (RowVersion), ProblemDetails.

---

## Feature 1 — Tìm kiếm và lọc theo ≥ 2 điều kiện (Keyword + StockStatus)

**Route:** `GET /Books/Search?keyword=harry&stockStatus=low`
(`stockStatus` ∈ `in` | `low` | `out`, kết hợp AND với `keyword`, `genreId`, `minPrice` đã có sẵn)

**Layer & lý do đặt ở đó:**
| Layer | Việc gì | Vì sao |
|---|---|---|
| `BooksController.Search()` | Nhận query string, gọi `_bookService.SearchAsync(...)` | Controller không tự query DB |
| `BookService.SearchAsync()` | Quy đổi `stockStatus` ("out"/"low"/"in") → biên số `minQuantity`/`maxQuantity` dựa trên `BookStoreSettings.LowStockThreshold` (Options Pattern); ghi log `LogInformation` số kết quả | Đây là **business rule** ("low" nghĩa là gì phụ thuộc ngưỡng cấu hình) → phải nằm ở Service, không phải Repository |
| `BookRepository.SearchAsync()` | Build LINQ `Where` theo keyword/genreId/minPrice/minQuantity/maxQuantity, `.AsNoTracking()` | Chỉ đọc dữ liệu thuần túy, không biết ý nghĩa nghiệp vụ của "low stock" |

**Đảm bảo yêu cầu:**
- ≥ 2 điều kiện kết hợp: keyword + stockStatus (+ genreId, minPrice nếu có).
- Global Query Filter tự động lọc `IsDeleted = false` (không cần code thêm).
- Toàn bộ điều kiện dùng LINQ `Where` được EF Core parameterize hoá — không có nối chuỗi SQL thủ công.
- Không có kết quả → View hiển thị `<div class="alert alert-warning">Không tìm thấy sách phù hợp.</div>` (đã có sẵn từ bản gốc, vẫn đúng khi thêm điều kiện mới).

**Cách kiểm tra:**
1. `GET /Books/Search?keyword=&stockStatus=out` → chỉ ra sách `QuantityInStock = 0`.
2. `GET /Books/Search?keyword=BK&stockStatus=low` → sách có `0 < QuantityInStock < LowStockThreshold` và mã chứa "BK".
3. `GET /Books/Search?keyword=zzz-not-exist` → thông báo "Không tìm thấy sách phù hợp."

---

## Feature 2 — Điều chỉnh nhanh tồn kho bằng RowVersion

**Route:** `GET /Books/AdjustStock/{id}` (form), `POST /Books/AdjustStock/{id}` (áp dụng)

**Layer & lý do đặt ở đó:**
| Layer | Việc gì | Vì sao |
|---|---|---|
| `BooksController.AdjustStock()` (GET/POST) | Hiển thị form, bắt `InvalidOperationException` (âm kho) và `DbUpdateConcurrencyException` (xung đột) để hiển thị lỗi | Controller chỉ lo trình bày/HTTP, không tự tính toán |
| `BookService.AdjustStockAsync()` | Tính `newQuantity = current + delta`; nếu < 0 → `throw InvalidOperationException`; gán `SetOriginalRowVersion` rồi `SaveChangesAsync()`; cập nhật `UpdatedAt`; `LogInformation`/`LogWarning` | Business rule "không cho âm kho" + audit field + concurrency handling đều là nghiệp vụ |
| `BookRepository` (tái sử dụng `GetByIdForUpdateAsync`, `SetOriginalRowVersion`, `Update`, `SaveChangesAsync`) | Truy vấn có tracking, set OriginalValue RowVersion | Không đổi gì ở Repository — tái dùng cơ chế Optimistic Concurrency đã có từ Edit |

**Đảm bảo yêu cầu:**
- `BookAdjustStockViewModel` **chỉ có** `AdjustmentAmount` (input được sửa) + `RowVersion` (hidden) — các field khác (`BookCode`, `Title`, `CurrentQuantityInStock`) chỉ hiển thị, không dùng để cập nhật entity → chặn over-posting.
- Chặn kết quả âm: ném `InvalidOperationException` trước khi `SaveChangesAsync`.
- Bắt `DbUpdateConcurrencyException` ở Controller khi 2 tab cùng sửa 1 Book.
- Thành công → `book.UpdatedAt = DateTime.Now` + `_logger.LogInformation(...)`.

**Cách kiểm tra 2 tab (RowVersion):**
1. Mở `/Books/AdjustStock/1` ở Tab A và Tab B (cùng lấy RowVersion V1).
2. Tab A: nhập `+5`, Submit → thành công, RowVersion trong DB đổi thành V2.
3. Tab B: nhập `-2`, Submit (đang mang RowVersion V1 cũ) → `DbUpdateConcurrencyException` →
   hiển thị "Dữ liệu đã được người khác cập nhật... Vui lòng tải lại trang và thử lại."
4. Test validation âm kho: nếu tồn kho hiện tại = 3, nhập `-10` → bị chặn với thông báo rõ lý do.

---

## Feature 3 — Nâng cấp Health Check & ProblemDetails

**`GET /health/ready`** — `Program.cs` gắn `ResponseWriter = WriteHealthCheckResponseAsync`,
trả JSON:
```json
{
  "status": "Healthy",
  "totalDurationMs": 12.34,
  "checks": [
    { "name": "database", "status": "Healthy", "description": "OK", "durationMs": 10.1 }
  ]
}
```
Không đưa `Exception`, connection string, hay SQL query vào response — chỉ dùng `Description`
do health check tự khai báo.

**ProblemDetails + errorCode** — `GET /api/books/{id}` (Minimal API) khi không tìm thấy sách
(hoặc đã soft-delete) trả về:
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.4",
  "title": "Book not found",
  "status": 404,
  "detail": "Không tìm thấy sách với Id = 999 (hoặc đã bị xóa).",
  "instance": "/api/books/999",
  "errorCode": "BOOK_NOT_FOUND",
  "traceId": "0HN...",
  "timestamp": "2026-07-09T10:00:00.000Z"
}
```
`traceId`/`timestamp` đã có sẵn từ `CustomizeProblemDetails` (Lab05 gốc); `errorCode` là phần
bổ sung, gắn qua tham số `extensions` của `Results.Problem(...)`.

**Layer:** đây là cấu hình pipeline/middleware (`Program.cs`) và Minimal API — không thuộc
luồng Controller→Service→Repository của MVC, đúng với vai trò cross-cutting/observability
(giống cách Lab05 gốc đã đặt Health Check và ProblemDetails).

**Cách kiểm tra:**
1. `GET /health/ready` → xem JSON có `status`, `checks[]`, `durationMs`.
2. Tắt SQL Server (hoặc sai connection string) → `GET /health/ready` → `status: "Unhealthy"`,
   không lộ connection string trong `description`.
3. `GET /api/books/999999` (id không tồn tại) → 404 + `errorCode: "BOOK_NOT_FOUND"` + `traceId`.

---

## Tổng hợp file đã thêm/sửa

| File | Thay đổi |
|---|---|
| `Repositories/IBookRepository.cs`, `BookRepository.cs`, `Fakes/FakeBookRepository.cs` | `SearchAsync` thêm `minQuantity`/`maxQuantity` |
| `Services/IBookService.cs`, `BookService.cs` | `SearchAsync` thêm `stockStatus`; thêm `GetAdjustStockAsync`/`AdjustStockAsync` |
| `ViewModels/SearchBookViewModel.cs` | Thêm `StockStatus`, `StockStatusOptions` |
| `ViewModels/BookAdjustStockViewModel.cs` | **Mới** |
| `Controllers/BooksController.cs` | `Search` nhận `stockStatus`; thêm action `AdjustStock` (GET/POST) |
| `Views/Books/Search.cshtml` | Thêm dropdown StockStatus |
| `Views/Books/AdjustStock.cshtml` | **Mới** |
| `Views/Books/Detail.cshtml` | Thêm link "📦 Điều chỉnh tồn kho" |
| `Program.cs` | `/health/ready` custom JSON writer; `errorCode` trong ProblemDetails của `/api/books/{id}` |
