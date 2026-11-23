namespace BBG.RouteOpt.Application.Authorization;

/// <summary>
/// RouteOpt yetki tanımı kaydı.
/// </summary>
public sealed record PermissionDefinition(
    string Key,
    string Group,
    string DisplayName,
    string? Description = null);
