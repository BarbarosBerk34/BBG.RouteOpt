using System.ComponentModel.DataAnnotations;
using BBG.RouteOpt.Application.PickingLocations;
using BBG.RouteOpt.Domain.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BBG.RouteOpt.WebUI.Models.PickingLocations;

public class PickingLocationListViewModel
{
    public Guid? SelectedWarehouseId { get; set; }
    public IReadOnlyList<PickingLocationDto> Locations { get; set; } = Array.Empty<PickingLocationDto>();
    public List<SelectListItem> AvailableWarehouses { get; set; } = new();

    public int TotalLocationsCount => Locations.Count;
    public int ActiveLocationsCount => Locations.Count(l => l.IsActive);
    public int PassiveLocationsCount => Locations.Count(l => !l.IsActive);
    public int TotalProductsAssigned => Locations.Sum(l => l.ProductCount);
    public int TotalAssociatedProductsCount => TotalProductsAssigned;

    public bool CanManage { get; set; }
}

public class CreatePickingLocationViewModel
{
    [Required(ErrorMessage = "Depo seçimi zorunludur.")]
    [Display(Name = "Depo")]
    public Guid WarehouseId { get; set; }

    [Required(ErrorMessage = "Raf hücresi seçimi zorunludur.")]
    [Display(Name = "Raf Hücresi (StorageRack)")]
    public Guid WarehouseCellId { get; set; }

    [Required(ErrorMessage = "Adres/Lokasyon kodu zorunludur.")]
    [StringLength(50, ErrorMessage = "Adres kodu en fazla 50 karakter olabilir.")]
    [Display(Name = "Lokasyon / Adres Kodu")]
    public string LocationCode { get; set; } = string.Empty;

    [StringLength(20, ErrorMessage = "Koridor en fazla 20 karakter olabilir.")]
    [Display(Name = "Koridor Kodu (Aisle)")]
    public string? Aisle { get; set; }

    [StringLength(20, ErrorMessage = "Raf en fazla 20 karakter olabilir.")]
    [Display(Name = "Raf Grubu (Rack)")]
    public string? Rack { get; set; }

    [StringLength(20, ErrorMessage = "Kat en fazla 20 karakter olabilir.")]
    [Display(Name = "Raf Katı (Shelf)")]
    public string? Shelf { get; set; }

    [StringLength(20, ErrorMessage = "Pozisyon en fazla 20 karakter olabilir.")]
    [Display(Name = "Göz / Pozisyon (Position)")]
    public string? Position { get; set; }

    [Display(Name = "Koridora Göre Yön")]
    public LocationSide Side { get; set; } = LocationSide.None;

    [Display(Name = "Aktif")]
    public bool IsActive { get; set; } = true;

    public List<SelectListItem> AvailableWarehouses { get; set; } = new();
    public List<SelectListItem> AvailableCells { get; set; } = new();
}

public class EditPickingLocationViewModel
{
    public Guid Id { get; set; }

    [Display(Name = "Depo")]
    public Guid WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Raf hücresi seçimi zorunludur.")]
    [Display(Name = "Raf Hücresi (StorageRack)")]
    public Guid WarehouseCellId { get; set; }

    [Required(ErrorMessage = "Adres/Lokasyon kodu zorunludur.")]
    [StringLength(50, ErrorMessage = "Adres kodu en fazla 50 karakter olabilir.")]
    [Display(Name = "Lokasyon / Adres Kodu")]
    public string LocationCode { get; set; } = string.Empty;

    [StringLength(20, ErrorMessage = "Koridor en fazla 20 karakter olabilir.")]
    [Display(Name = "Koridor Kodu (Aisle)")]
    public string? Aisle { get; set; }

    [StringLength(20, ErrorMessage = "Raf en fazla 20 karakter olabilir.")]
    [Display(Name = "Raf Grubu (Rack)")]
    public string? Rack { get; set; }

    [StringLength(20, ErrorMessage = "Kat en fazla 20 karakter olabilir.")]
    [Display(Name = "Raf Katı (Shelf)")]
    public string? Shelf { get; set; }

    [StringLength(20, ErrorMessage = "Pozisyon en fazla 20 karakter olabilir.")]
    [Display(Name = "Göz / Pozisyon (Position)")]
    public string? Position { get; set; }

    [Display(Name = "Koridora Göre Yön")]
    public LocationSide Side { get; set; }

    [Display(Name = "Aktif")]
    public bool IsActive { get; set; }

    public int ProductCount { get; set; }
    public int AssociatedProductCount => ProductCount;
    public int OrderLineCount { get; set; }

    public List<SelectListItem> AvailableCells { get; set; } = new();
}

public class PickingLocationDetailsViewModel
{
    public PickingLocationDetailDto Location { get; set; } = null!;
    public bool CanManage { get; set; }
}
