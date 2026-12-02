using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

[AttributeUsage(AttributeTargets.All)]
public class ExceptionFilter : Attribute, IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        var logger = context.HttpContext.RequestServices
            .GetService(typeof(ILogger<ExceptionFilter>)) as ILogger<ExceptionFilter>;

        var env = context.HttpContext.RequestServices
            .GetService(typeof(IHostEnvironment)) as IHostEnvironment;

        var controllerName = context.RouteData.Values["controller"]?.ToString();
        var actionName = context.RouteData.Values["action"]?.ToString();

        // 記錄完整例外堆疊
        logger?.LogError(context.Exception,
            "【未處理例外】Controller: {Controller}, Action: {Action}, ExceptionType: {ExceptionType}",
            controllerName, actionName, context.Exception.GetType().Name);

        // ===== 依例外類型回傳不同 HTTP 狀態碼與訊息 =====
        var (statusCode, message) = context.Exception switch
        {
            UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "未經授權的存取"),
            KeyNotFoundException => (StatusCodes.Status404NotFound, "找不到指定的資源"),
            ArgumentException => (StatusCodes.Status400BadRequest, "參數格式錯誤"),
            TimeoutException => (StatusCodes.Status408RequestTimeout, "請求逾時"),
            _ => (StatusCodes.Status500InternalServerError, "系統發生未預期的錯誤")
        };

        var apiResponse = new ApiErrorResponse
        {
            Success = false,
            StatusCode = statusCode,
            Message = message,
            // 僅在開發環境回傳詳細例外資訊，正式環境避免洩漏內部細節
            Detail = (env != null && env.IsDevelopment())
                ? context.Exception.ToString()
                : null
        };

        context.Result = new ObjectResult(apiResponse)
        {
            StatusCode = statusCode
        };

        // ===== 標記例外已處理，避免例外繼續往外拋，導致 500 錯誤頁 / 中介軟體重複記錄 =====
        context.ExceptionHandled = true;
    }
}

/// <summary>
/// 統一 API 錯誤回應格式範例類別
/// </summary>
public class ApiErrorResponse
{
    public bool Success { get; set; }
    public int StatusCode { get; set; }
    public string Message { get; set; }
    public string? Detail { get; set; }
}