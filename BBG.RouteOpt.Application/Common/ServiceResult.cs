namespace BBG.RouteOpt.Application.Common;

/// <summary>
/// Uygulama servis işlemlerinin başarı ve hata durumlarını sarmalayan sonuç nesnesi.
/// </summary>
public class ServiceResult
{
    public bool Succeeded { get; protected set; }
    public bool IsSuccess => Succeeded;
    public string? ErrorMessage { get; protected set; }
    public IReadOnlyList<string> Errors { get; protected set; } = Array.Empty<string>();

    public static ServiceResult Success() => new() { Succeeded = true };

    public static ServiceResult Failure(string errorMessage) => new()
    {
        Succeeded = false,
        ErrorMessage = errorMessage,
        Errors = new[] { errorMessage }
    };

    public static ServiceResult Failure(IEnumerable<string> errors)
    {
        var errorList = errors.ToList();
        return new ServiceResult
        {
            Succeeded = false,
            ErrorMessage = errorList.FirstOrDefault() ?? "Bir hata oluştu.",
            Errors = errorList
        };
    }
}

/// <summary>
/// Veri döndüren uygulama servis işlemlerinin sonucunu sarmalayan genel sonuç nesnesi.
/// </summary>
public class ServiceResult<T> : ServiceResult
{
    public T? Data { get; private set; }

    public static ServiceResult<T> Success(T data) => new() { Succeeded = true, Data = data };

    public new static ServiceResult<T> Failure(string errorMessage) => new()
    {
        Succeeded = false,
        ErrorMessage = errorMessage,
        Errors = new[] { errorMessage }
    };

    public new static ServiceResult<T> Failure(IEnumerable<string> errors)
    {
        var errorList = errors.ToList();
        return new ServiceResult<T>
        {
            Succeeded = false,
            ErrorMessage = errorList.FirstOrDefault() ?? "Bir hata oluştu.",
            Errors = errorList
        };
    }
}
