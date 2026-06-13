namespace GazaReliefHub.Application.Helpers
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public List<string>? Errors { get; set; }

        // ردود جاهزة
        public static ApiResponse<T> Ok(T data, string message = "تمت العملية بنجاح")
            => new() { Success = true, Message = message, Data = data };

        public static ApiResponse<T> Fail(string message, List<string>? errors = null)
            => new() { Success = false, Message = message, Errors = errors };

        public static ApiResponse<T> Created(T data, string message = "تم الإنشاء بنجاح")
            => new() { Success = true, Message = message, Data = data };
    }
}