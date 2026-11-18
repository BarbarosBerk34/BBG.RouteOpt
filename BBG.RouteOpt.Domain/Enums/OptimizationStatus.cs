namespace BBG.RouteOpt.Domain.Enums;

/// <summary>
/// Rota optimizasyonu çalıştırma durumu.
/// </summary>
public enum OptimizationStatus
{
    Pending = 1,
    Running = 2,
    Completed = 3,
    Failed = 4
}
