namespace BBG.RouteOpt.Domain.Enums;

/// <summary>
/// Sipariş toplama yaşam döngüsü durumları.
/// </summary>
public enum OrderStatus
{
    Ready = 1,
    InProgress = 2,
    Completed = 3,
    Cancelled = 4
}
