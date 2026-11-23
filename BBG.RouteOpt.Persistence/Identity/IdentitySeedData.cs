using BBG.RouteOpt.Application.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BBG.RouteOpt.Persistence.Identity;

/// <summary>
/// RouteOpt başlangıç rolleri, kullanıcıları ve RoleClaim yetkilerini sabit verilerle yapılandıran tohum (seed) sınıfı.
/// </summary>
public static class IdentitySeedData
{
    // Sabit Rol Kimlikleri
    public static readonly Guid AdminRoleId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid WarehouseManagerRoleId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public static readonly Guid ResearcherRoleId = Guid.Parse("33333333-3333-3333-3333-333333333333");
    public static readonly Guid PickerRoleId = Guid.Parse("44444444-4444-4444-4444-444444444444");

    // Sabit Kullanıcı Kimlikleri
    public static readonly Guid AdminUserId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    public static readonly Guid WarehouseManagerUserId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
    public static readonly Guid ResearcherUserId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");
    public static readonly Guid PickerUserId = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd");

    // ASP.NET Core Identity PasswordHasher<AppUser> ile önceden hesaplanmış sabit parola hash'leri
    // admin: admin_123*-*
    public const string AdminPasswordHash = "AQAAAAIAAYagAAAAENig/FW4y6NnDSOuhEY7a+PWWaRJmQqr5Ny1Bu/JDHxFY8KezTrCawyKsa5Nj1P/JA==";
    // warehousemanager: warehousemanager_123*-*
    public const string WarehouseManagerPasswordHash = "AQAAAAIAAYagAAAAEFItkRWL5FclpDWvtD7ozAYbcVaFdJZ8ZwQAZF7OXvQx4zsBQABIXP8WuRJvwHaU0w==";
    // researcher: researcher_123*-*
    public const string ResearcherPasswordHash = "AQAAAAIAAYagAAAAEMeMlMO48hzQ5SyBx1c9ObbPCv0w+UDVMEy079qpq5TsspA9L+49EATvp0NefT0a5A==";
    // picker: picker_123*-*
    public const string PickerPasswordHash = "AQAAAAIAAYagAAAAEG2iHyaNpryhOtspkCUkS9brtvpZAiDMdEpRXPkAqwTsRzv4wCVxmR1woSmdDeUAkg==";

    public static void SeedIdentityData(ModelBuilder builder)
    {
        var fixedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        // 1. Başlangıç Rolleri
        var roles = new[]
        {
            new AppRole
            {
                Id = AdminRoleId,
                Name = SystemRoles.Admin,
                NormalizedName = SystemRoles.Admin.ToUpperInvariant(),
                DisplayName = "Sistem Yöneticisi",
                Description = "Kullanıcıları, rolleri, yetkileri ve tüm sistem modüllerini yönetir.",
                ConcurrencyStamp = "30000000-0000-0000-0000-000000000001",
                CreatedAt = fixedDate
            },
            new AppRole
            {
                Id = WarehouseManagerRoleId,
                Name = SystemRoles.WarehouseManager,
                NormalizedName = SystemRoles.WarehouseManager.ToUpperInvariant(),
                DisplayName = "Depo Yöneticisi",
                Description = "Depoları, ürünleri, toplama noktalarını ve siparişleri yönetir.",
                ConcurrencyStamp = "30000000-0000-0000-0000-000000000002",
                CreatedAt = fixedDate
            },
            new AppRole
            {
                Id = ResearcherRoleId,
                Name = SystemRoles.Researcher,
                NormalizedName = SystemRoles.Researcher.ToUpperInvariant(),
                DisplayName = "Araştırmacı",
                Description = "Rota optimizasyonlarını ve akademik deneyleri yürütür, sonuçları analiz eder.",
                ConcurrencyStamp = "30000000-0000-0000-0000-000000000003",
                CreatedAt = fixedDate
            },
            new AppRole
            {
                Id = PickerRoleId,
                Name = SystemRoles.Picker,
                NormalizedName = SystemRoles.Picker.ToUpperInvariant(),
                DisplayName = "Toplama Personeli",
                Description = "Yetkili olduğu toplama rotalarını görüntüler ve sipariş toplama işlemlerini gerçekleştirir.",
                ConcurrencyStamp = "30000000-0000-0000-0000-000000000004",
                CreatedAt = fixedDate
            }
        };

        builder.Entity<AppRole>().HasData(roles);

        // 2. Başlangıç Kullanıcıları
        var users = new[]
        {
            new AppUser
            {
                Id = AdminUserId,
                UserName = "admin",
                NormalizedUserName = "ADMIN",
                FullName = "Sistem Yöneticisi",
                IsActive = true,
                EmailConfirmed = false,
                SecurityStamp = "10000000-0000-0000-0000-000000000001",
                ConcurrencyStamp = "20000000-0000-0000-0000-000000000001",
                PasswordHash = AdminPasswordHash,
                LockoutEnabled = true,
                CreatedAt = fixedDate
            },
            new AppUser
            {
                Id = WarehouseManagerUserId,
                UserName = "warehousemanager",
                NormalizedUserName = "WAREHOUSEMANAGER",
                FullName = "Depo Yöneticisi",
                IsActive = true,
                EmailConfirmed = false,
                SecurityStamp = "10000000-0000-0000-0000-000000000002",
                ConcurrencyStamp = "20000000-0000-0000-0000-000000000002",
                PasswordHash = WarehouseManagerPasswordHash,
                LockoutEnabled = true,
                CreatedAt = fixedDate
            },
            new AppUser
            {
                Id = ResearcherUserId,
                UserName = "researcher",
                NormalizedUserName = "RESEARCHER",
                FullName = "Araştırmacı",
                IsActive = true,
                EmailConfirmed = false,
                SecurityStamp = "10000000-0000-0000-0000-000000000003",
                ConcurrencyStamp = "20000000-0000-0000-0000-000000000003",
                PasswordHash = ResearcherPasswordHash,
                LockoutEnabled = true,
                CreatedAt = fixedDate
            },
            new AppUser
            {
                Id = PickerUserId,
                UserName = "picker",
                NormalizedUserName = "PICKER",
                FullName = "Depo Toplama Personeli",
                IsActive = true,
                EmailConfirmed = false,
                SecurityStamp = "10000000-0000-0000-0000-000000000004",
                ConcurrencyStamp = "20000000-0000-0000-0000-000000000004",
                PasswordHash = PickerPasswordHash,
                LockoutEnabled = true,
                CreatedAt = fixedDate
            }
        };

        builder.Entity<AppUser>().HasData(users);

        // 3. Kullanıcı-Rol İlişkileri (UserRole)
        var userRoles = new[]
        {
            new IdentityUserRole<Guid> { UserId = AdminUserId, RoleId = AdminRoleId },
            new IdentityUserRole<Guid> { UserId = WarehouseManagerUserId, RoleId = WarehouseManagerRoleId },
            new IdentityUserRole<Guid> { UserId = ResearcherUserId, RoleId = ResearcherRoleId },
            new IdentityUserRole<Guid> { UserId = PickerUserId, RoleId = PickerRoleId }
        };

        builder.Entity<IdentityUserRole<Guid>>().HasData(userRoles);

        // 4. Rol Yetkileri (RoleClaim)
        var roleClaims = new List<IdentityRoleClaim<Guid>>();
        int claimId = 1;

        // Admin: Tüm yetkiler
        foreach (var permission in PermissionCatalog.GetAdminPermissions())
        {
            roleClaims.Add(new IdentityRoleClaim<Guid>
            {
                Id = claimId++,
                RoleId = AdminRoleId,
                ClaimType = CustomClaimTypes.Permission,
                ClaimValue = permission
            });
        }

        // WarehouseManager yetkileri
        foreach (var permission in PermissionCatalog.GetWarehouseManagerPermissions())
        {
            roleClaims.Add(new IdentityRoleClaim<Guid>
            {
                Id = claimId++,
                RoleId = WarehouseManagerRoleId,
                ClaimType = CustomClaimTypes.Permission,
                ClaimValue = permission
            });
        }

        // Researcher yetkileri
        foreach (var permission in PermissionCatalog.GetResearcherPermissions())
        {
            roleClaims.Add(new IdentityRoleClaim<Guid>
            {
                Id = claimId++,
                RoleId = ResearcherRoleId,
                ClaimType = CustomClaimTypes.Permission,
                ClaimValue = permission
            });
        }

        // Picker yetkileri
        foreach (var permission in PermissionCatalog.GetPickerPermissions())
        {
            roleClaims.Add(new IdentityRoleClaim<Guid>
            {
                Id = claimId++,
                RoleId = PickerRoleId,
                ClaimType = CustomClaimTypes.Permission,
                ClaimValue = permission
            });
        }

        builder.Entity<IdentityRoleClaim<Guid>>().HasData(roleClaims);
    }
}
