using Ardalis.Result;

namespace PatronResult.Shared.Extensions;

public static class ResultExtensions
{
    public static Result<T> Tap<T>(this Result<T> result, Action<T> action)
    {
        if (result.IsSuccess)
        {
            action(result.Value);
        }
        return result;
    }

    public static async Task<Result<T>> TapAsync<T>(this Result<T> result, Action<T> action)
    {
        if (result.IsSuccess)
        {
            action(result.Value);
        }
        return await Task.FromResult(result);
    }

    public static Result<string> StringValidator(this string input, string paramName = "parameter")
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return Result.Invalid(new List<ValidationError>
            {
                new ValidationError
                {
                    Identifier = paramName,
                    ErrorMessage = $"El parámetro {paramName} no puede ser nulo, vacío ni espacios en blanco."
                }
            });
        }

        return Result.Success(input);
    }
}