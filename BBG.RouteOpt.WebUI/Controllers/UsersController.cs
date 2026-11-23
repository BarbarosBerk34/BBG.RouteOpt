using BBG.RouteOpt.Application.Authorization;
using BBG.RouteOpt.Persistence.Identity;
using BBG.RouteOpt.WebUI.Authorization;
using BBG.RouteOpt.WebUI.Models.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BBG.RouteOpt.WebUI.Controllers;

[Authorize]
public class UsersController : Controller
{
    private readonly UserManager<AppUser> _userManager;
    private readonly RoleManager<AppRole> _roleManager;
    private readonly ILogger<UsersController> _logger;

    public UsersController(
        UserManager<AppUser> userManager,
        RoleManager<AppRole> roleManager,
        ILogger<UsersController> logger)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _logger = logger;
    }

    [HttpGet]
    [HasPermission(Permissions.Users.View)]
    public async Task<IActionResult> Index()
    {
        var users = await _userManager.Users
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync();

        var viewModels = new List<UserItemViewModel>();
        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            viewModels.Add(new UserItemViewModel
            {
                Id = user.Id,
                UserName = user.UserName ?? string.Empty,
                FullName = user.FullName,
                Email = user.Email,
                IsActive = user.IsActive,
                Roles = roles.ToList(),
                CreatedAt = user.CreatedAt
            });
        }

        return View(viewModels);
    }

    [HttpGet]
    [HasPermission(Permissions.Users.Create)]
    public async Task<IActionResult> Create()
    {
        await LoadAvailableRolesAsync();
        return View(new CreateUserViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(Permissions.Users.Create)]
    public async Task<IActionResult> Create(CreateUserViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadAvailableRolesAsync();
            return View(model);
        }

        var existingUser = await _userManager.FindByNameAsync(model.UserName);
        if (existingUser != null)
        {
            ModelState.AddModelError(nameof(model.UserName), "Bu kullanıcı adı zaten kullanılmaktadır.");
            await LoadAvailableRolesAsync();
            return View(model);
        }

        // Yetki yükseltme koruması: Admin olmayan kullanıcı başka kullanıcıya Admin rolü veremez
        if (model.SelectedRoles.Contains(SystemRoles.Admin, StringComparer.OrdinalIgnoreCase) && !User.IsInRole(SystemRoles.Admin))
        {
            ModelState.AddModelError(string.Empty, "Yönetici (Admin) rolü atamak için Admin yetkisine sahip olmalısınız.");
            await LoadAvailableRolesAsync();
            return View(model);
        }

        var user = new AppUser
        {
            UserName = model.UserName.Trim(),
            FullName = model.FullName.Trim(),
            Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim(),
            IsActive = model.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            await LoadAvailableRolesAsync();
            return View(model);
        }

        if (model.SelectedRoles.Any())
        {
            // Yalnızca sistemde var olan rolleri ekle
            var validRoles = new List<string>();
            foreach (var roleName in model.SelectedRoles)
            {
                if (await _roleManager.RoleExistsAsync(roleName))
                {
                    validRoles.Add(roleName);
                }
            }

            if (validRoles.Any())
            {
                await _userManager.AddToRolesAsync(user, validRoles);
            }
        }

        TempData["SuccessMessage"] = $"'{user.UserName}' kullanıcısı başarıyla oluşturuldu.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [HasPermission(Permissions.Users.Edit)]
    public async Task<IActionResult> Edit(Guid id)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user == null)
        {
            return NotFound();
        }

        var userRoles = await _userManager.GetRolesAsync(user);
        var isLastAdmin = await IsLastActiveAdminAsync(user.Id);

        var model = new EditUserViewModel
        {
            Id = user.Id,
            UserName = user.UserName ?? string.Empty,
            FullName = user.FullName,
            Email = user.Email,
            IsActive = user.IsActive,
            SelectedRoles = userRoles.ToList(),
            IsLastActiveAdmin = isLastAdmin
        };

        await LoadAvailableRolesAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(Permissions.Users.Edit)]
    public async Task<IActionResult> Edit(EditUserViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadAvailableRolesAsync();
            return View(model);
        }

        var user = await _userManager.FindByIdAsync(model.Id.ToString());
        if (user == null)
        {
            return NotFound();
        }

        var isLastAdmin = await IsLastActiveAdminAsync(user.Id);

        // Güvenlik Kuralı: Son aktif Admin hesabı pasifleştirilemez
        if (isLastAdmin && !model.IsActive)
        {
            ModelState.AddModelError(string.Empty, "Sistemdeki son aktif yönetici (Admin) hesabı pasifleştirilemez.");
            model.IsActive = true;
            model.IsLastActiveAdmin = true;
            await LoadAvailableRolesAsync();
            return View(model);
        }

        // Güvenlik Kuralı: Son aktif Admin hesabının Admin rolü kaldırılamaz
        if (isLastAdmin && !model.SelectedRoles.Contains(SystemRoles.Admin, StringComparer.OrdinalIgnoreCase))
        {
            ModelState.AddModelError(string.Empty, "Sistemdeki son aktif yöneticinin Admin rolü kaldırılamaz.");
            model.SelectedRoles.Add(SystemRoles.Admin);
            model.IsLastActiveAdmin = true;
            await LoadAvailableRolesAsync();
            return View(model);
        }

        // Güvenlik Kuralı: Admin olmayan yetkili, başkasına Admin rolü veremez
        if (!User.IsInRole(SystemRoles.Admin) &&
            model.SelectedRoles.Contains(SystemRoles.Admin, StringComparer.OrdinalIgnoreCase) &&
            !(await _userManager.IsInRoleAsync(user, SystemRoles.Admin)))
        {
            ModelState.AddModelError(string.Empty, "Admin rolü atama yetkisine sahip değilsiniz.");
            await LoadAvailableRolesAsync();
            return View(model);
        }

        user.FullName = model.FullName.Trim();
        user.Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim();
        user.IsActive = model.IsActive;
        user.UpdatedAt = DateTime.UtcNow;

        var updateResult = await _userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            foreach (var error in updateResult.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            await LoadAvailableRolesAsync();
            return View(model);
        }

        // Rolleri güncelle
        var currentRoles = await _userManager.GetRolesAsync(user);
        var rolesToAdd = model.SelectedRoles.Except(currentRoles, StringComparer.OrdinalIgnoreCase).ToList();
        var rolesToRemove = currentRoles.Except(model.SelectedRoles, StringComparer.OrdinalIgnoreCase).ToList();

        if (rolesToRemove.Any())
        {
            await _userManager.RemoveFromRolesAsync(user, rolesToRemove);
        }

        if (rolesToAdd.Any())
        {
            await _userManager.AddToRolesAsync(user, rolesToAdd);
        }

        // Oturum güvenliği: Rol ve durum değişikliklerinde kullanıcının SecurityStamp'i yenilenir
        await _userManager.UpdateSecurityStampAsync(user);

        TempData["SuccessMessage"] = $"'{user.UserName}' kullanıcısının bilgileri güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(Permissions.Users.Deactivate)]
    public async Task<IActionResult> ToggleStatus(Guid id)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user == null)
        {
            return NotFound();
        }

        // Güvenlik Kuralı: Son aktif Admin pasifleştirilemez
        if (user.IsActive && await IsLastActiveAdminAsync(user.Id))
        {
            TempData["ErrorMessage"] = "Sistemdeki son aktif yönetici (Admin) hesabı devre dışı bırakılamaz.";
            return RedirectToAction(nameof(Index));
        }

        user.IsActive = !user.IsActive;
        user.UpdatedAt = DateTime.UtcNow;

        await _userManager.UpdateAsync(user);
        await _userManager.UpdateSecurityStampAsync(user);

        TempData["SuccessMessage"] = $"'{user.UserName}' hesabı {(user.IsActive ? "aktif" : "pasif")} duruma getirildi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [HasPermission(Permissions.Users.Edit)]
    public async Task<IActionResult> ResetPassword(Guid id)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user == null)
        {
            return NotFound();
        }

        return View(new AdminResetPasswordViewModel
        {
            UserId = user.Id,
            UserName = user.UserName ?? string.Empty,
            FullName = user.FullName
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(Permissions.Users.Edit)]
    public async Task<IActionResult> ResetPassword(AdminResetPasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.FindByIdAsync(model.UserId.ToString());
        if (user == null)
        {
            return NotFound();
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var resetResult = await _userManager.ResetPasswordAsync(user, token, model.NewPassword);

        if (!resetResult.Succeeded)
        {
            foreach (var error in resetResult.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(model);
        }

        await _userManager.UpdateSecurityStampAsync(user);
        TempData["SuccessMessage"] = $"'{user.UserName}' kullanıcısının parolası başarıyla sıfırlandı.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<bool> IsLastActiveAdminAsync(Guid userId)
    {
        var adminUsers = await _userManager.GetUsersInRoleAsync(SystemRoles.Admin);
        var activeAdmins = adminUsers.Where(u => u.IsActive).ToList();
        return activeAdmins.Count == 1 && activeAdmins[0].Id == userId;
    }

    private async Task LoadAvailableRolesAsync()
    {
        var roles = await _roleManager.Roles.OrderBy(r => r.DisplayName).ToListAsync();
        ViewBag.AvailableRoles = roles;
    }
}
