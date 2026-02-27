namespace EShop.Application.Common.Responses;

public class ServiceResponse
{
    public bool Success { get; set; }
    public int StatusCode { get; set; }
    public string Message { get; set; } = "";

    public static ServiceResponse Ok(string message = "OK", int statusCode = 200)
        => new() { Success = true, StatusCode = statusCode, Message = message };

    public static ServiceResponse Fail(string message, int statusCode = 400)
        => new() { Success = false, StatusCode = statusCode, Message = message };
}

public class ServiceResponse<T>
{
    public bool Success { get; set; }
    public int StatusCode { get; set; }
    public string Message { get; set; } = "";
    public T? Data { get; set; }

    public static ServiceResponse<T> Ok(T data, string message = "OK", int statusCode = 200)
        => new() { Success = true, StatusCode = statusCode, Message = message, Data = data };

    public static ServiceResponse<T> NotFound(string message = "Not Found")
        => new() { Success = false, StatusCode = 404, Message = message };
}