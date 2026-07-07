using System.Collections.Generic;

namespace Application.Common;

public sealed record Error(string Code, string Message, IDictionary<string, string[]>? ValidationErrors = null)
{
    public static readonly Error None = new(string.Empty, string.Empty);
    public static readonly Error NullValue = new("Error.NullValue", "The specified result value is null.");

    public static Error NotFound(string code, string message) => new(code, message);
    public static Error Validation(string code, string message, IDictionary<string, string[]>? validationErrors = null) => new(code, message, validationErrors);
    public static Error Unauthorized(string code, string message) => new(code, message);
    public static Error Conflict(string code, string message) => new(code, message);
    public static Error Failure(string code, string message) => new(code, message);
}
