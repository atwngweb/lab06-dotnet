# Lab06 Final — Secure Mini Bookstore Catalog

Kế thừa từ Lab05 (`MiniBookstoreCatalogMVC`). Bổ sung: Identity, Cookie Authentication,
Role/Policy Authorization, Audit Log (DB), Anti-Forgery, chống XSS/SQL Injection,
upload ảnh bìa sách an toàn.

## 1. Cách chạy (BẮT BUỘC làm trên máy có .NET SDK — môi trường soạn thảo không có sẵn SDK)

```bash
# 1. Restore package mới (Identity)
dotnet restore

# 2. Áp dụng migration vào DB
dotnet ef database update

# 3. Chạy ứng dụng — lần chạy đầu tiên sẽ tự seed 3 role + 3 tài khoản demo
#    (vì BookStoreSettings.EnableSeedData = true trong appsettings.json)
dotnet run
```

> Nếu `dotnet ef migrations add` báo lỗi liên quan `PendingModelChangesWarning` hoặc snapshot
> lệch, đó là vì snapshot Lab05 được tạo thủ công (không có SDK lúc soạn Lab05). Cứ chạy tiếp
> bình thường — migration mới sẽ tự đồng bộ lại đúng schema.

## 2. Tài khoản demo (seed tự động khi chạy lần đầu)

| Email                | Mật khẩu  | Role  | Quyền                                                                                                      |
| -------------------- | --------- | ----- | ---------------------------------------------------------------------------------------------------------- |
| admin@bookstore.test | Admin@123 | Admin | Toàn quyền: xem/thêm/sửa/xóa mềm/khôi phục sách, upload ảnh bìa, tạo Sale, xem Audit Logs, xem Data Health |
| staff@bookstore.test | Staff@123 | Staff | Chỉ xem sách/Genres, xem lịch sử bán hàng                                                                  |
| user@bookstore.test  | User@123  | User  | Không truy cập được các trang quản lý (bị AccessDenied)                                                    |

Người dùng cũng có thể tự đăng ký tại `/Account/Register` — tài khoản mới luôn thuộc role `User`.

## 3. Policy Authorization

| Policy               | Yêu cầu Role | Áp dụng cho                                                  |
| -------------------- | ------------ | ------------------------------------------------------------ |
| `CanViewBook`        | Admin, Staff | Class-level của `BooksController`, `SalesController` (xem)   |
| `CanManageBook`      | Admin        | Create/Edit/Delete/Restore/AdjustStock (Book), Create (Sale) |
| `CanViewAuditLog`    | Admin        | `AuditLogsController` (toàn bộ)                              |
| `CanUploadBookCover` | Admin        | `POST /Books/UploadCover/{id}`                               |

`DataHealthController` dùng thẳng `[Authorize(Roles = "Admin")]` (trang quản trị nội bộ,
không dùng Policy riêng vì không có nghiệp vụ domain gắn với nó).

`HomeController.Index` (Dashboard) yêu cầu `[Authorize]` (đăng nhập, không cần role cụ thể);
`Privacy`/`Error`/`StatusCode` cho phép Anonymous.

## 4. Test phân quyền — gõ thẳng URL (không chỉ dựa vào ẩn nút UI)

| URL                             | Anonymous       | User         | Staff        | Admin |
| ------------------------------- | --------------- | ------------ | ------------ | ----- |
| `/`                             | Redirect Login  | OK           | OK           | OK    |
| `/Books`                        | Redirect Login  | AccessDenied | OK           | OK    |
| `/Books/Create`                 | Redirect Login  | AccessDenied | AccessDenied | OK    |
| `/Books/Edit/1`                 | Redirect Login  | AccessDenied | AccessDenied | OK    |
| `/Books/Trash`                  | Redirect Login  | AccessDenied | AccessDenied | OK    |
| `/Sales/Create`                 | Redirect Login  | AccessDenied | AccessDenied | OK    |
| `/Sales/History`                | Redirect Login  | AccessDenied | OK           | OK    |
| `/AuditLogs`                    | Redirect Login  | AccessDenied | AccessDenied | OK    |
| `/DataHealth`                   | Redirect Login  | AccessDenied | AccessDenied | OK    |
| `/health/live`, `/health/ready` | OK (public)     | OK           | OK           | OK    |
| `/api/books/{id}`               | OK (public API) | OK           | OK           | OK    |

Điền thêm cột "Kết quả thực tế" khi tự kiểm thử.

## 5. Bảo mật đã áp dụng

- **Anti-Forgery**: mọi `<form method="post">` dùng Tag Helper (`asp-controller`/`asp-action`)
  nên tự sinh `__RequestVerificationToken`; mọi action `[HttpPost]` thay đổi dữ liệu có
  `[ValidateAntiForgeryToken]`.
- **Chống XSS**: không có `@Html.Raw()` nào áp dụng cho dữ liệu người dùng nhập trong
  `Views/Books`, `Views/Sales`, `Views/Genres`. Razor tự HTML-encode qua `@Model.Xxx`.
- **Chống SQL Injection**: toàn bộ truy vấn qua LINQ/EF Core (`Where(b => b.Title.Contains(...))`),
  không có chuỗi SQL nối trực tiếp với input người dùng ở bất kỳ Repository nào.
- **Upload ảnh bìa an toàn**: whitelist đuôi file (`.jpg/.jpeg/.png/.webp`), giới hạn 2MB,
  đổi tên file bằng `Guid.NewGuid()` (chống path traversal/ghi đè), lưu vào `wwwroot/uploads/books`.
- **AuditLog**: bảng DB thật (`AuditLogs`), ghi tối thiểu ở các hành vi Login, AccessDenied,
  CreateBook, EditBook, SoftDeleteBook, RestoreBook, UploadBookCover, CreateSale.
- **Production**: giữ nguyên `app.Environment.IsDevelopment()` branch từ Lab05 — Production
  không hiển thị stack trace/connection string, chỉ `UseExceptionHandler` + `UseHsts`.

## 6. Những phần giữ nguyên 100% từ Lab05 (không viết lại)

- Health Check (`/health/live`, `/health/ready` với readiness kiểm tra DB thật).
- Minimal API `GET /api/books/{id}` trả `ProblemDetails` (RFC7807) kèm `traceId`/`errorCode`.
- Soft Delete + Trash + Restore + Optimistic Concurrency (`RowVersion`) của `Book`.
- Options Pattern (`BookStoreSettings`), Serilog structured logging.

## 7. Quyết định thiết kế cần giải thích được (có AI hỗ trợ)

- **AuditLog tách khỏi Serilog**: Serilog vẫn ghi log kỹ thuật (file `logs/lab05-yyyyMMdd.txt`)
  để debug; AuditLog (bảng DB) chỉ ghi các hành vi NGHIỆP VỤ cần tra cứu bởi Admin qua UI —
  hai mục đích khác nhau nên tách riêng thay vì dùng chung 1 nguồn.
- **AuditLogService không throw khi ghi log thất bại**: một lỗi ghi audit log tạm thời (vd.
  DB tạm khóa) không được phép làm hỏng luồng nghiệp vụ chính (vd. vẫn phải tạo Sale thành
  công) — chỉ log kỹ thuật qua Serilog rồi tiếp tục.
- **DataHealthController giới hạn Admin**: trang này lộ thông tin vận hành nội bộ (tình trạng
  dữ liệu/DB), không nên public.
- **Policy CanViewBook cho cả Admin/Staff, CanManageBook chỉ Admin**: tách biệt rõ "xem" và
  "quản lý" theo đúng yêu cầu đề bài (Staff chỉ xem, Admin toàn quyền).
