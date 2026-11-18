namespace BBG.RouteOpt.Domain.Enums;

/// <summary>
/// Deney çalıştırmasının (iterasyon) yürütme durumu.
/// </summary>
public enum ExperimentRunStatus
{
    Pending = 1,
    Running = 2,
    Success = 3,
    Failed = 4
}
