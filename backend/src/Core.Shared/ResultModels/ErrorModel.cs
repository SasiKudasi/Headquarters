
namespace Core.Shared.ResultModels;

public class ErrorModel(ErrorType type, string? message)
{
    public ErrorType Type { get; } = type;
    public string? Message { get; } = message;
}
