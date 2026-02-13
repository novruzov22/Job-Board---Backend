namespace Kursello.Common.Models
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public string? Error { get; set; }

        public static ApiResponse<T> Ok(T data, string message = "Success")
        {
            return new ApiResponse<T> { Success = true, Message = message, Data = data };
        }

        public static ApiResponse<T> Fail(string error)
        {
            return new ApiResponse<T> { Success = false, Error = error };
        }
    }

    public class ApiResponse : ApiResponse<object>
    {
        public static ApiResponse Ok(string message = "Success")
        {
            return new ApiResponse { Success = true, Message = message };
        }

        public static new ApiResponse Fail(string error)
        {
            return new ApiResponse { Success = false, Error = error };
        }
    }
}