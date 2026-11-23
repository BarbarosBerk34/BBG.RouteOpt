namespace BBG.RouteOpt.Application.Graph;

/// <summary>
/// Depo graf modelinin topolojik ve erişilebilirlik doğrulama sonucunu temsil eder.
/// </summary>
public class GraphValidationResult
{
    /// <summary>
    /// Grafın optimizasyon algoritmalarında kullanıma uygun olup olmadığını belirtir.
    /// Yalnızca hiçbir bloklayıcı hata (Error) bulunmadığında true döner.
    /// </summary>
    public bool IsValid => Errors.Count == 0;

    /// <summary>
    /// Rota hesaplamasını engelleyen kritik topoloji hataları (Örn: Depot yokluğu, erişilemeyen aktif toplama noktası).
    /// </summary>
    public IReadOnlyList<string> Errors { get; }

    /// <summary>
    /// Rota hesaplamasını engellemeyen bilgilendirme ve uyarı mesajları (Örn: Kullanılmayan bağlantısız koridor adacıkları).
    /// </summary>
    public IReadOnlyList<string> Warnings { get; }

    /// <summary>
    /// Depot'tan erişilemeyen yürünebilir koridor düğüm kimlikleri listesi.
    /// </summary>
    public IReadOnlyList<string> UnreachableNodeIds { get; }

    /// <summary>
    /// Depot'tan erişilemeyen aktif toplama noktalarının kimlikleri listesi.
    /// </summary>
    public IReadOnlyList<Guid> UnreachablePickingLocationIds { get; }

    public GraphValidationResult(
        IEnumerable<string> errors,
        IEnumerable<string> warnings,
        IEnumerable<string> unreachableNodeIds,
        IEnumerable<Guid> unreachablePickingLocationIds)
    {
        Errors = errors.ToList().AsReadOnly();
        Warnings = warnings.ToList().AsReadOnly();
        UnreachableNodeIds = unreachableNodeIds.ToList().AsReadOnly();
        UnreachablePickingLocationIds = unreachablePickingLocationIds.ToList().AsReadOnly();
    }

    public static GraphValidationResult Valid(
        IEnumerable<string>? warnings = null,
        IEnumerable<string>? unreachableNodeIds = null)
    {
        return new GraphValidationResult(
            Array.Empty<string>(),
            warnings ?? Array.Empty<string>(),
            unreachableNodeIds ?? Array.Empty<string>(),
            Array.Empty<Guid>());
    }

    public static GraphValidationResult Invalid(
        IEnumerable<string> errors,
        IEnumerable<string>? warnings = null,
        IEnumerable<string>? unreachableNodeIds = null,
        IEnumerable<Guid>? unreachablePickingLocationIds = null)
    {
        return new GraphValidationResult(
            errors,
            warnings ?? Array.Empty<string>(),
            unreachableNodeIds ?? Array.Empty<string>(),
            unreachablePickingLocationIds ?? Array.Empty<Guid>());
    }
}
