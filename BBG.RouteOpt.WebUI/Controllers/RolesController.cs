using System.Security.Claims;
using BBG.RouteOpt.Application.Authorization;
using BBG.RouteOpt.Persistence.Context;
using BBG.RouteOpt.Persistence.Identity;
using BBG.RouteOpt.WebUI.Authorization;
using BBG.RouteOpt.WebUI.Models.Roles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AppPermissions = BBG.RouteOpt.Application.Authorization.Permissions;

namespace BBG.RouteOpt.WebUI.Controllers;

[Authorize]
public class RolesController : Controller
{
    private readonly RoleManager<AppRole> _roleManager;
    private readonly UserManager<AppUser> _userManager;
    private readonly RouteOptDbContext _dbContext;
    private readonly ILogger<RolesController> _logger;

    public RolesController(
        RoleManager<AppRole> roleManager,
        UserManager<AppUser> userManager,
        RouteOptDbContext dbContext,
        ILogger<RolesController> logger)
    {
        _roleManager = roleManager;
        _userManager = userManager;
        _dbContext = dbContext;
        _logger = logger;
    }

    [HttpGet]
    [HasPermission(AppPermissions.Roles.View)]
    public async Task<IActionResult> Index()
    {
        var roles = await _roleManager.Roles.OrderBy(r => r.Name).ToListAsync();
        var viewModels = new List<RoleItemViewModel>();

        foreach (var role in roles)
        {
            var userCount = await _dbContext.UserRoles.CountAsync(ur => ur.RoleId == role.Id);
            viewModels.Add(new RoleItemViewModel
            {
                Id = role.Id,
                Name = role.Name ?? string.Empty,
                DisplayName = role.DisplayName,
                Description = role.Description,
                UserCount = userCount,
                IsSystemRole = SystemRoles.IsSystemRole(role.Name)
            });
        }

        return View(viewModels);
    }

    [HttpGet]
    [HasPermission(AppPermissions.Roles.Manage)]
    public IActionResult Create()
    {
        return View(new CreateRoleViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(AppPermissions.Roles.Manage)]
    public async Task<IActionResult> Create(CreateRoleViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var normalizedName = model.Name.Trim();
        if (await _roleManager.RoleExistsAsync(normalizedName))
        {
            ModelState.AddModelError(nameof(model.Name), "Bu teknik ada sahip bir rol zaten mevcuttur.");
            return View(model);
        }

        var role = new AppRole
        {
            Name = normalizedName,
            DisplayName = model.DisplayName.Trim(),
            Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        var result = await _roleManager.CreateAsync(role);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(model);
        }

        TempData["SuccessMessage"] = $"'{role.DisplayName}' rolü başarıyla oluşturuldu.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [HasPermission(AppPermissions.Roles.Manage)]
    public async Task<IActionResult> Edit(Guid id)
    {
        var role = await _roleManager.FindByIdAsync(id.ToString());
        if (role == null)
        {
            return NotFound();
        }

        var model = new EditRoleViewModel
        {
            Id = role.Id,
            Name = role.Name ?? string.Empty,
            DisplayName = role.DisplayName,
            Description = role.Description,
            IsSystemRole = SystemRoles.IsSystemRole(role.Name)
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(AppPermissions.Roles.Manage)]
    public async Task<IActionResult> Edit(EditRoleViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var role = await _roleManager.FindByIdAsync(model.Id.ToString());
        if (role == null)
        {
            return NotFound();
        }

        var isSystemRole = SystemRoles.IsSystemRole(role.Name);

        // Sistem rollerinin teknik Name değeri değiştirilemez
        if (!isSystemRole && !string.Equals(role.Name, model.Name.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            var exists = await _roleManager.RoleExistsAsync(model.Name.Trim());
            if (exists)
            {
                ModelState.AddModelError(nameof(model.Name), "Bu teknik ada sahip başka bir rol mevcuttur.");
                model.IsSystemRole = false;
                return View(model);
            }
            role.Name = model.Name.Trim();
        }

        role.DisplayName = model.DisplayName.Trim();
        role.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();

        var result = await _roleManager.UpdateAsync(role);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            model.IsSystemRole = isSystemRole;
            return View(model);
        }

        TempData["SuccessMessage"] = $"'{role.DisplayName}' rol bilgileri güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [HasPermission(AppPermissions.Roles.PermissionsManage)]
    public async Task<IActionResult> Permissions(Guid id)
    {
        var role = await _roleManager.FindByIdAsync(id.ToString());
        if (role == null)
        {
            return NotFound();
        }

        var currentClaims = await _roleManager.GetClaimsAsync(role);
        var currentPermissionKeys = currentClaims
            .Where(c => c.Type == CustomClaimTypes.Permission)
            .Select(c => c.Value)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var groupedCatalog = PermissionCatalog.GetGrouped();
        var groupedViewModels = new Dictionary<string, List<PermissionItemViewModel>>();

        foreach (var group in groupedCatalog)
        {
            groupedViewModels[group.Key] = group.Value.Select(p => new PermissionItemViewModel
            {
                Key = p.Key,
                DisplayName = p.DisplayName,
                Description = p.Description,
                IsSelected = currentPermissionKeys.Contains(p.Key)
            }).ToList();
        }

        var model = new RolePermissionsViewModel
        {
            RoleId = role.Id,
            RoleName = role.Name ?? string.Empty,
            RoleDisplayName = role.DisplayName,
            IsAdminRole = string.Equals(role.Name, SystemRoles.Admin, StringComparison.OrdinalIgnoreCase),
            GroupedPermissions = groupedViewModels
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(AppPermissions.Roles.PermissionsManage)]
    public async Task<IActionResult> Permissions(RolePermissionsViewModel model)
    {
        var role = await _roleManager.FindByIdAsync(model.RoleId.ToString());
        if (role == null)
        {
            return NotFound();
        }

        var isAdminRole = string.Equals(role.Name, SystemRoles.Admin, StringComparison.OrdinalIgnoreCase);

        // Katalog dışı anahtarları filtrele/reddet
        var distinctKeys = (model.SelectedPermissions ?? new List<string>())
            .Where(k => !string.IsNullOrWhiteSpace(k))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var invalidKeys = distinctKeys.Where(k => !PermissionCatalog.IsValid(k)).ToList();
        if (invalidKeys.Any())
        {
            ModelState.AddModelError(string.Empty, $"Katalogda tanımlı olmayan yetki anahtarları tespit edildi: {string.Join(", ", invalidKeys)}");
            return await ReloadPermissionsViewAsync(role);
        }

        // Güvenlik Kuralı: Admin rolünün yetkileri tamamen kaldırılarak sistem yönetilemez hale getirilemez
        if (isAdminRole && distinctKeys.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "Sistem Yöneticisi (Admin) rolünün tüm yetkileri kaldırılamaz.");
            return await ReloadPermissionsViewAsync(role);
        }

        // Atomik RoleClaim güncellemesi
        using var transaction = await _dbContext.Database.BeginTransactionAsync();
        try
        {
            // Mevcut role claim'leri kaldır
            var existingClaims = await _dbContext.RoleClaims
                .Where(rc => rc.RoleId == role.Id && rc.ClaimType == CustomClaimTypes.Permission)
                .ToListAsync();

            _dbContext.RoleClaims.RemoveRange(existingClaims);

            // Yeni yetkileri ekle
            foreach (var key in distinctKeys)
            {
                _dbContext.RoleClaims.Add(new IdentityRoleClaim<Guid>
                {
                    RoleId = role.Id,
                    ClaimType = CustomClaimTypes.Permission,
                    ClaimValue = key
                });
            }

            await _dbContext.SaveChangesAsync();
            await transaction.CommitAsync();

            _logger.LogInformation("'{RoleName}' rolünün yetkileri başarıyla güncellendi. Toplam izin sayısı: {Count}", role.Name, distinctKeys.Count);

            // Oturum güncelliği: Bu role sahip kullanıcıların SecurityStamp'lerini güncelle
            var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name!);
            foreach (var user in usersInRole)
            {
                await _userManager.UpdateSecurityStampAsync(user);
            }

            TempData["SuccessMessage"] = $"'{role.DisplayName}' rolünün yetkileri başarıyla güncellendi.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "'{RoleName}' rol yetkileri güncellenirken hata oluştu.", role.Name);
            ModelState.AddModelError(string.Empty, "Yetkiler kaydedilirken beklenmeyen bir hata oluştu.");
            return await ReloadPermissionsViewAsync(role);
        }
    }

    private async Task<IActionResult> ReloadPermissionsViewAsync(AppRole role)
    {
        var currentClaims = await _roleManager.GetClaimsAsync(role);
        var currentPermissionKeys = currentClaims
            .Where(c => c.Type == CustomClaimTypes.Permission)
            .Select(c => c.Value)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var groupedCatalog = PermissionCatalog.GetGrouped();
        var groupedViewModels = new Dictionary<string, List<PermissionItemViewModel>>();

        foreach (var group in groupedCatalog)
        {
            groupedViewModels[group.Key] = group.Value.Select(p => new PermissionItemViewModel
            {
                Key = p.Key,
                DisplayName = p.DisplayName,
                Description = p.Description,
                IsSelected = currentPermissionKeys.Contains(p.Key)
            }).ToList();
        }

        var model = new RolePermissionsViewModel
        {
            RoleId = role.Id,
            RoleName = role.Name ?? string.Empty,
            RoleDisplayName = role.DisplayName,
            IsAdminRole = string.Equals(role.Name, SystemRoles.Admin, StringComparison.OrdinalIgnoreCase),
            GroupedPermissions = groupedViewModels
        };

        return View(model);
    }
}
