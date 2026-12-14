namespace SplitBill.Api.Services;

public enum ErrorType
{
    NotFound,      // 404
    Conflict,      // 409
    Validation,    // 400：資料不合理，例如付款人不在群組裡
    Unavailable    // 503：外部服務暫時無法使用，例如查不到匯率
}

public class Result<T>
{
    public T? Value { get; }
    public ErrorType? Error { get; }
    public string? Message { get; }
    public bool IsSuccess => Error is null;

    private Result(T? value, ErrorType? error, string? message)
    {
        Value = value;
        Error = error;
        Message = message;
    }

    public static Result<T> Success(T value) => new(value, null, null);
    public static Result<T> NotFound(string message) => new(default, ErrorType.NotFound, message);
    public static Result<T> Conflict(string message) => new(default, ErrorType.Conflict, message);
    public static Result<T> Validation(string message) => new(default, ErrorType.Validation, message);
    public static Result<T> Unavailable(string message) => new(default, ErrorType.Unavailable, message);
}