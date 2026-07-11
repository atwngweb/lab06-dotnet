using Microsoft.AspNetCore.Identity;
using MiniBookstoreCatalogMVC.Models;

namespace MiniBookstoreCatalogMVC.Data
{
    // Lab06: seed 3 role (Admin/Staff/User) + 3 tài khoản demo tương ứng.
    // Đặt tên khác SeedData.cs (vốn seed Book/Genre/Publisher qua Fluent API HasData)
    // vì Identity KHÔNG dùng HasData cho User (cần hash mật khẩu qua UserManager,
    // HasData chỉ chèn dữ liệu tĩnh không qua business logic).
    public static class IdentitySeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            // ── Seed Role ────────────────────────────────────
            string[] roleNames = { "Admin", "Staff", "User" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // ── Seed tài khoản demo ────────────────────────────
            await EnsureUserAsync(userManager, "admin@bookstore.test", "Admin@123", "Administrator", "Admin");
            await EnsureUserAsync(userManager, "staff@bookstore.test", "Staff@123", "Nhân viên Bán hàng", "Staff");
            await EnsureUserAsync(userManager, "user@bookstore.test", "User@123", "Khách hàng", "User");
        }

        private static async Task EnsureUserAsync(
            UserManager<ApplicationUser> userManager,
            string email,
            string password,
            string fullName,
            string role)
        {
            var existing = await userManager.FindByEmailAsync(email);
            if (existing != null) return;

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = fullName,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(user, password);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, role);
            }
        }
    }
}
