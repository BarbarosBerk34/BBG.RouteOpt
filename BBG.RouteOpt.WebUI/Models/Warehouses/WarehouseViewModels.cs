using System.ComponentModel.DataAnnotations;
using BBG.RouteOpt.Application.Warehouses;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BBG.RouteOpt.WebUI.Models.Warehouses;

public class WarehouseListViewModel
{
    public IReadOnlyList<WarehouseDto> Warehouses { get; set; } = Array.Empty<WarehouseDto>();
    public bool CanCreate { get; set; }
    public bool CanEdit { get; set; }
    public bool CanDelete { get; set; }
    public bool CanViewLayout { get; set; }
    public bool CanManageLayout { get; set; }
}

public class CreateWarehouseViewModel
{
    [Display(Name = "Depo Şablonu (Opsiyonel)")]
    public Guid? WarehouseTemplateId { get; set; }

    [Required(ErrorMessage = "Depo kodu zorunludur.")]
    [StringLength(50, ErrorMessage = "Depo kodu en fazla 50 karakter olabilir.")]
    [Display(Name = "Depo Kodu")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Depo adı zorunludur.")]
    [StringLength(150, ErrorMessage = "Depo adı en fazla 150 karakter olabilir.")]
    [Display(Name = "Depo Adı")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Satır sayısı zorunludur.")]
    [Range(1, 200, ErrorMessage = "Satır sayısı 1 ile 200 arasında olmalıdır.")]
    [Display(Name = "Izgara Satır Sayısı (Row)")]
    public int RowCount { get; set; } = 10;

    [Required(ErrorMessage = "Sütun sayısı zorunludur.")]
    [Range(1, 200, ErrorMessage = "Sütun sayısı 1 ile 200 arasında olmalıdır.")]
    [Display(Name = "Izgara Sütun Sayısı (Column)")]
    public int ColumnCount { get; set; } = 10;

    [Required(ErrorMessage = "Depo genişliği zorunludur.")]
    [Range(0.1, 10000.0, ErrorMessage = "Depo genişliği 0'dan büyük olmalıdır.")]
    [Display(Name = "Toplam Genişlik (Metre)")]
    public double Width { get; set; } = 20.0;

    [Required(ErrorMessage = "Depo uzunluğu zorunludur.")]
    [Range(0.1, 10000.0, ErrorMessage = "Depo uzunluğu 0'dan büyük olmalıdır.")]
    [Display(Name = "Toplam Uzunluk (Metre)")]
    public double Length { get; set; } = 30.0;

    [Display(Name = "Aktif")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Varsayılan ızgarayı otomatik oluştur (Tek Depot (0,0) ve Koridorlar)")]
    public bool InitializeDefaultGrid { get; set; } = true;

    public List<SelectListItem> AvailableTemplates { get; set; } = new();
}

public class EditWarehouseViewModel
{
    public Guid Id { get; set; }

    [Display(Name = "Depo Şablonu (Opsiyonel)")]
    public Guid? WarehouseTemplateId { get; set; }

    [Required(ErrorMessage = "Depo kodu zorunludur.")]
    [StringLength(50, ErrorMessage = "Depo kodu en fazla 50 karakter olabilir.")]
    [Display(Name = "Depo Kodu")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Depo adı zorunludur.")]
    [StringLength(150, ErrorMessage = "Depo adı en fazla 150 karakter olabilir.")]
    [Display(Name = "Depo Adı")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Satır sayısı zorunludur.")]
    [Range(1, 200, ErrorMessage = "Satır sayısı 1 ile 200 arasında olmalıdır.")]
    [Display(Name = "Izgara Satır Sayısı (Row)")]
    public int RowCount { get; set; }

    [Required(ErrorMessage = "Sütun sayısı zorunludur.")]
    [Range(1, 200, ErrorMessage = "Sütun sayısı 1 ile 200 arasında olmalıdır.")]
    [Display(Name = "Izgara Sütun Sayısı (Column)")]
    public int ColumnCount { get; set; }

    [Required(ErrorMessage = "Depo genişliği zorunludur.")]
    [Range(0.1, 10000.0, ErrorMessage = "Depo genişliği 0'dan büyük olmalıdır.")]
    [Display(Name = "Toplam Genişlik (Metre)")]
    public double Width { get; set; }

    [Required(ErrorMessage = "Depo uzunluğu zorunludur.")]
    [Range(0.1, 10000.0, ErrorMessage = "Depo uzunluğu 0'dan büyük olmalıdır.")]
    [Display(Name = "Toplam Uzunluk (Metre)")]
    public double Length { get; set; }

    [Display(Name = "Aktif")]
    public bool IsActive { get; set; }

    public int ConfiguredCellCount { get; set; }
    public int PickingLocationCount { get; set; }
    public int ProductCount { get; set; }

    public List<SelectListItem> AvailableTemplates { get; set; } = new();
}

public class WarehouseDetailsViewModel
{
    public WarehouseDetailDto Warehouse { get; set; } = null!;
    public bool CanEdit { get; set; }
    public bool CanDelete { get; set; }
    public bool CanManageLayout { get; set; }
    public bool CanViewLayout { get; set; }
}
