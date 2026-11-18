using BBG.RouteOpt.Domain.Common;

namespace BBG.RouteOpt.Domain.Entities;

/// <summary>
/// Akademik karşılaştırma ve benchmark deneylerinin senaryo tanımıdır.
/// Deneylerin tam tekrarlanabilirliğini (reproducibility) sağlayacak parametreleri saklar.
/// </summary>
public class ExperimentScenario : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public Guid? WarehouseId { get; set; }
    public Guid? WarehouseTemplateId { get; set; }

    public int OrderCount { get; set; }
    public int ItemsPerOrder { get; set; }

    /// <summary>
    /// Deneyin birebir tekrarlanabilmesi için kullanılan rastgele sayı üreteci tohumu (pseudo-random seed).
    /// </summary>
    public int? Seed { get; set; }

    /// <summary>
    /// Senaryonun tekrarlanabilirlik parametreleri (ürün dağılım modeli, koridor geçiş kuralları, toplayıcı hızı vb.) JSON formatında.
    /// </summary>
    public string ParametersJson { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    // Navigation properties
    public Warehouse? Warehouse { get; set; }
    public WarehouseTemplate? WarehouseTemplate { get; set; }
    public ICollection<ExperimentRun> Runs { get; set; } = new List<ExperimentRun>();
}
