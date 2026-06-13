namespace GazaReliefHub.API.Middleware
{
    public class SecurityHeadersMiddleware
    {
        private readonly RequestDelegate _next;

        public SecurityHeadersMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // منع عرض الموقع داخل iframe
            context.Response.Headers.Append(
                "X-Frame-Options", "DENY");

            // منع تخمين نوع المحتوى
            context.Response.Headers.Append(
                "X-Content-Type-Options", "nosniff");

            // حماية XSS
            context.Response.Headers.Append(
                "X-XSS-Protection", "1; mode=block");

            // إخفاء معلومات السيرفر
            context.Response.Headers.Remove("Server");
            context.Response.Headers.Remove("X-Powered-By");

            await _next(context);
        }
    }
}