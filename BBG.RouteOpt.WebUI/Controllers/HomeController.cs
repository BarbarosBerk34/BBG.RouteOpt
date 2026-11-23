using System.Diagnostics;
using BBG.RouteOpt.Application.Authorization;
using BBG.RouteOpt.WebUI.Authorization;
using BBG.RouteOpt.WebUI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BBG.RouteOpt.WebUI.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly IPermissionEvaluator _permissionEvaluator;
    private readonly ILogger<HomeController> _logger;

    public HomeController(
        IPermissionEvaluator permissionEvaluator,
        ILogger<HomeController> logger)
    {
        _permissionEvaluator = permissionEvaluator;
        _logger = logger;
    }

    [HttpGet]
    [HasPermission(Permissions.Dashboard.View)]
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public IActionResult ComingSoon(string page = "Geliştirme Aşamasında", string module = "RouteOpt")
    {
        // Doğrudan URL erişiminde yetki bypass'ını engelle
        var requiredPermission = ResolveRequiredPermission(page, module);
        if (!string.IsNullOrEmpty(requiredPermission) && !_permissionEvaluator.HasPermission(User, requiredPermission))
        {
            _logger.LogWarning("Yetkisiz ComingSoon modül erişim denemesi: Sayfa={Page}, Modül={Module}, Kullanıcı={User}",
                page, module, User.Identity?.Name);
            return Forbid();
        }

        ViewBag.PageTitle = page;
        ViewBag.ModuleTitle = module;
        return View();
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Privacy()
    {
        return View();
    }

    [HttpGet]
    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private static string? ResolveRequiredPermission(string page, string module)
    {
        var normalizedPage = page.Trim();
        return normalizedPage switch
        {
            "Depolar" => Permissions.Warehouses.View,
            "Depo Yerleşimleri" => Permissions.WarehouseLayouts.View,
            "Ürünler" => Permissions.Products.View,
            "Toplama Noktaları" => Permissions.PickingLocations.View,
            "Siparişler" => Permissions.Orders.View,
            "Toplama Rotaları" => Permissions.Picking.View,
            "Optimizasyon Çalışmaları" or "Optimizasyon Sonuçları" => Permissions.Optimizations.View,
            "Deney Senaryoları" or "Deney Sonuçları" => Permissions.Experiments.View,
            "Kullanıcılar" => Permissions.Users.View,
            "Roller" => Permissions.Roles.View,
            _ => null
        };
    }
}
