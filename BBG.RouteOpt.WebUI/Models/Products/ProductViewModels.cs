using System.ComponentModel.DataAnnotations;
using BBG.RouteOpt.Application.Products;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BBG.RouteOpt.WebUI.Models.Products;

public class ProductListViewModel
{
    public Guid? SelectedWarehouseId { get; set; }
    public Guid? SelectedLocationId { get; set; }
    public string? SearchTerm { get; set; }
    public string? SelectedCategory { get; set; }
    public bool? SelectedStatus { get; set; }

    public IReadOnlyList<ProductDto> Products { get; set; } = Array.Empty<ProductDto>();
    public List<SelectListItem> AvailableWarehouses { get; set; } = new();
    public List<SelectListItem> AvailableLocations { get; set; } = new();
    public List<SelectListItem> AvailableCategories { get; set; } = new();

    public int TotalProductsCount => Products.Count;
    public int ActiveProductsCount => Products.Count(p => p.IsActive);
    public int MatchedProductsCount => Products.Count(p => p.IsLocationActive);
    public int PendingOrProblematicCount => Products.Count(p => !p.IsLocationActive);

    public bool CanCreate { get; set; }
    public bool CanEdit { get; set; }
    public bool CanDelete { get; set; }
}

public class CreateProductViewModel
{
    [Required(ErrorMessage = "Depo seçimi zorunludur.")]
    [Display(Name = "Depo")]
    public Guid WarehouseId { get; set; }

    [Required(ErrorMessage = "Toplama noktası seçimi zorunludur.")]
    [Display(Name = "Toplama Noktası (Picking Location)")]
    public Guid PickingLocationId { get; set; }

    [Required(ErrorMessage = "SKU kodu zorunludur.")]
    [StringLength(50, ErrorMessage = "SKU kodu en fazla 50 karakter olabilir.")]
    [Display(Name = "Stok Kodu (SKU)")]
    public string Sku { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ürün adı zorunludur.")]
    [StringLength(150, ErrorMessage = "Ürün adı en fazla 150 karakter olabilir.")]
    [Display(Name = "Ürün Adı")]
    public string Name { get; set; } = string.Empty;

    [StringLength(50, ErrorMessage = "Barkod en fazla 50 karakter olabilir.")]
    [Display(Name = "Barkod (EAN/UPC)")]
    public string? Barcode { get; set; }

    [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? Description { get; set; }

    [StringLength(100, ErrorMessage = "Kategori en fazla 100 karakter olabilir.")]
    [Display(Name = "Kategori")]
    public string? Category { get; set; }

    [Range(0, 100000.0, ErrorMessage = "Ağırlık negatif olamaz.")]
    [Display(Name = "Ağırlık (kg)")]
    public double Weight { get; set; } = 0.5;

    [Range(0, 10000.0, ErrorMessage = "Hacim negatif olamaz.")]
    [Display(Name = "Hacim (m³)")]
    public double Volume { get; set; } = 0.01;

    [Range(0, 10000.0, ErrorMessage = "Genişlik negatif olamaz.")]
    [Display(Name = "Genişlik (cm)")]
    public double Width { get; set; } = 10.0;

    [Range(0, 10000.0, ErrorMessage = "Yükseklik negatif olamaz.")]
    [Display(Name = "Yükseklik (cm)")]
    public double Height { get; set; } = 10.0;

    [Range(0, 10000.0, ErrorMessage = "Derinlik negatif olamaz.")]
    [Display(Name = "Derinlik (cm)")]
    public double Depth { get; set; } = 10.0;

    [Display(Name = "Aktif")]
    public bool IsActive { get; set; } = true;

    public List<SelectListItem> AvailableWarehouses { get; set; } = new();
    public List<SelectListItem> AvailableLocations { get; set; } = new();
}

public class EditProductViewModel
{
    public Guid Id { get; set; }

    [Display(Name = "Depo")]
    public Guid WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Toplama noktası seçimi zorunludur.")]
    [Display(Name = "Toplama Noktası (Picking Location)")]
    public Guid PickingLocationId { get; set; }

    [Required(ErrorMessage = "SKU kodu zorunludur.")]
    [StringLength(50, ErrorMessage = "SKU kodu en fazla 50 karakter olabilir.")]
    [Display(Name = "Stok Kodu (SKU)")]
    public string Sku { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ürün adı zorunludur.")]
    [StringLength(150, ErrorMessage = "Ürün adı en fazla 150 karakter olabilir.")]
    [Display(Name = "Ürün Adı")]
    public string Name { get; set; } = string.Empty;

    [StringLength(50, ErrorMessage = "Barkod en fazla 50 karakter olabilir.")]
    [Display(Name = "Barkod (EAN/UPC)")]
    public string? Barcode { get; set; }

    [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? Description { get; set; }

    [StringLength(100, ErrorMessage = "Kategori en fazla 100 karakter olabilir.")]
    [Display(Name = "Kategori")]
    public string? Category { get; set; }

    [Range(0, 100000.0, ErrorMessage = "Ağırlık negatif olamaz.")]
    [Display(Name = "Ağırlık (kg)")]
    public double Weight { get; set; }

    [Range(0, 10000.0, ErrorMessage = "Hacim negatif olamaz.")]
    [Display(Name = "Hacim (m³)")]
    public double Volume { get; set; }

    [Range(0, 10000.0, ErrorMessage = "Genişlik negatif olamaz.")]
    [Display(Name = "Genişlik (cm)")]
    public double Width { get; set; }

    [Range(0, 10000.0, ErrorMessage = "Yükseklik negatif olamaz.")]
    [Display(Name = "Yükseklik (cm)")]
    public double Height { get; set; }

    [Range(0, 10000.0, ErrorMessage = "Derinlik negatif olamaz.")]
    [Display(Name = "Derinlik (cm)")]
    public double Depth { get; set; }

    [Display(Name = "Aktif")]
    public bool IsActive { get; set; }

    public int OrderLineCount { get; set; }

    public List<SelectListItem> AvailableLocations { get; set; } = new();
}

public class ProductDetailsViewModel
{
    public ProductDetailDto Product { get; set; } = null!;
    public bool CanEdit { get; set; }
    public bool CanDelete { get; set; }
}
