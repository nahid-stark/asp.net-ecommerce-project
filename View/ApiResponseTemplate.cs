namespace asp_dotnet_practice_proj.View;

public class ApiResponseTemplate<T> {
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public List<string>? Errors { get; set; }
    public int StatusCode { get; set; }
    public DateTime TimeStamp { get; set; }

    public ApiResponseTemplate(bool isSuccess, T? data, int statusCode, string message, List<string>? errors) {
        IsSuccess = isSuccess;
        Message = message;
        Data = data;
        StatusCode = statusCode;
        TimeStamp = DateTime.Now;
        Errors = errors;
    }

    public static ApiResponseTemplate<T> SuccessResponse(T? data, int statusCode, string message = "") {
        return new ApiResponseTemplate<T>(
            data: data,
            statusCode: statusCode,
            message: message,
            isSuccess: true,
            errors: null
        );
    }

     public static ApiResponseTemplate<T> ErrorResponse(List<string> errors, int statusCode, string message = "") {
        return new ApiResponseTemplate<T>(
            data: default,
            statusCode: statusCode,
            message: message,
            isSuccess: false,
            errors: errors
        );
    }
}