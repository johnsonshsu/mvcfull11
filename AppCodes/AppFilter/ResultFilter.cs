using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

[AttributeUsage(AttributeTargets.All)]
public class ResultFilter : Attribute, IResultFilter
{
    public void OnResultExecuting(ResultExecutingContext context)
    {
        var logger = context.HttpContext.RequestServices
            .GetService(typeof(ILogger<ResultFilter>)) as ILogger<ResultFilter>;

        var controllerName = context.RouteData.Values["controller"]?.ToString();
        var actionName = context.RouteData.Values["action"]?.ToString();

        logger?.LogInformation(
            "【Result 開始寫出】Controller: {Controller}, Action: {Action}, ResultType: {ResultType}",
            controllerName, actionName, context.Result.GetType().Name);

        // ===== 範例一：統一包裝 API 回應格式（僅針對 ObjectResult / JsonResult）=====
        if (context.Result is ObjectResult objectResult)
        {
            // 避免重複包裝（例如已經是統一格式時略過）
            if (objectResult.Value is not ApiResponse)
            {
                var wrapped = new ApiResponse
                {
                    Success = true,
                    StatusCode = objectResult.StatusCode ?? StatusCodes.Status200OK,
                    Data = objectResult.Value
                };

                context.Result = new ObjectResult(wrapped)
                {
                    StatusCode = objectResult.StatusCode
                };
            }
        }

        // ===== 範例二：統一加上自訂 Response Header =====
        context.HttpContext.Response.Headers["X-App-Version"] = "1.0.0";

        // ===== 範例三：依條件短路，直接改變輸出結果 =====
        // if (someCondition)
        // {
        //     context.Cancel = true; // 取消原本的 Result 執行
        //     context.Result = new StatusCodeResult(StatusCodes.Status204NoContent);
        // }
    }

    public void OnResultExecuted(ResultExecutedContext context)
    {
        var logger = context.HttpContext.RequestServices
            .GetService(typeof(ILogger<ResultFilter>)) as ILogger<ResultFilter>;

        var controllerName = context.RouteData.Values["controller"]?.ToString();
        var actionName = context.RouteData.Values["action"]?.ToString();

        if (context.Exception != null && !context.ExceptionHandled)
        {
            logger?.LogError(context.Exception,
                "【Result 寫出發生例外】Controller: {Controller}, Action: {Action}",
                controllerName, actionName);
        }
    }
}

/// <summary>
/// 統一 API 回應格式範例類別
/// </summary>
public class ApiResponse
{
    public bool Success { get; set; }
    public int StatusCode { get; set; }
    public object Data { get; set; }
}