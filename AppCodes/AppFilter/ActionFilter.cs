using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

[AttributeUsage(AttributeTargets.All)]
public class ActionFilter : Attribute, IActionFilter
{
    private Stopwatch _stopwatch;

    public void OnActionExecuting(ActionExecutingContext context)
    {
        // 取得 Logger（透過 DI 容器）
        var logger = context.HttpContext.RequestServices
            .GetService(typeof(ILogger<ActionFilter>)) as ILogger<ActionFilter>;

        // 開始計時
        _stopwatch = Stopwatch.StartNew();

        // 取得 Controller / Action 名稱
        var controllerName = context.RouteData.Values["controller"]?.ToString();
        var actionName = context.RouteData.Values["action"]?.ToString();

        logger?.LogInformation(
            "【Action 開始執行】Controller: {Controller}, Action: {Action}",
            controllerName, actionName);

        // 範例：檢查 ModelState 驗證結果
        if (!context.ModelState.IsValid)
        {
            var errors = context.ModelState
                .Where(x => x.Value.Errors.Count > 0)
                .Select(x => new
                {
                    Field = x.Key,
                    Errors = x.Value.Errors.Select(e => e.ErrorMessage)
                });

            logger?.LogWarning("【參數驗證失敗】{@Errors}", errors);
        }

        // 範例：檢查特定參數
        //if (context.ActionArguments.TryGetValue("id", out var idValue))
        //{
        //    if (idValue is int id && id <= 0)
        //    {
        //        context.Result = new BadRequestObjectResult("id 參數不可小於等於 0");1
        //    }
        //}
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        var logger = context.HttpContext.RequestServices
            .GetService(typeof(ILogger<ActionFilter>)) as ILogger<ActionFilter>;

        _stopwatch?.Stop();

        var controllerName = context.RouteData.Values["controller"]?.ToString();
        var actionName = context.RouteData.Values["action"]?.ToString();

        // 若執行過程發生例外，記錄錯誤訊息
        if (context.Exception != null && !context.ExceptionHandled)
        {
            logger?.LogError(context.Exception,
                "【Action 執行發生例外】Controller: {Controller}, Action: {Action}",
                controllerName, actionName);
        }

        logger?.LogInformation(
            "【Action 執行結束】Controller: {Controller}, Action: {Action}, 耗時: {ElapsedMilliseconds} ms",
            controllerName, actionName, _stopwatch?.ElapsedMilliseconds);
    }
}