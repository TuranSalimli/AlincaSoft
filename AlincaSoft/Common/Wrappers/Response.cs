namespace AlincaSoftApi.Common;

public class Response<T>
{
    public T? Data { get; set; }
    public string? Message { get; set; }
    public int StatusCode { get; set; }
    public bool IsSuccess { get; set; }
    public List<string>? Errors { get; set; }

    public Response()
    {
        IsSuccess = true;
        StatusCode = 200;
        Message = "Successfully";
    }

    public Response(T data) : this()
    {
        Data = data;
    }

    public Response(T? data, string? message, int statusCode, bool isSuccess, List<string>? errors)
    {
        Data = data;
        Message = message;
        StatusCode = statusCode;
        IsSuccess = isSuccess;
        Errors = errors;
    }

    public static Response<T> GetSuccessResponse(T? data, string message, int statusCode = 200) =>
        new(data, message, statusCode, true, null);

    public static Response<T> GetFailureResponse(string message, List<string> errors, int statusCode = 400) =>
        new(default, message, statusCode, false, errors);
}
