namespace NarrativeCore.Results;

public class OperationResult
{
    public bool Success { get; }
    public string? Error { get; }
    public OperationErrorCode ErrorCode { get; }

    private OperationResult(bool success, string? error, OperationErrorCode errorCode)
    {
        Success = success;
        Error = error;
        ErrorCode = errorCode;
    }

    public static OperationResult Succeed() => new(true, null, OperationErrorCode.None);
    public static OperationResult Failure(string error, OperationErrorCode errorCode) => new(false, error, errorCode);
}