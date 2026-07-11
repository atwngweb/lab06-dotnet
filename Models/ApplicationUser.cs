using Microsoft.AspNetCore.Identity;

namespace MiniBookstoreCatalogMVC.Models
{
    // Lab06: mở rộng IdentityUser mặc định (đã có sẵn UserName/Email/PasswordHash...)
    // thêm FullName để hiển thị tên đầy đủ trên giao diện (navbar, AuditLog...).
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
    }
}
