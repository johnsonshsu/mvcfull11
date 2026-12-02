using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Memory;

[AttributeUsage(AttributeTargets.All)]
public class ResourceFilter : Attribute, IResourceFilter
{
    private const string CacheKeyPrefix = "ResFilter_Cache_";

    public void OnResourceExecuting(ResourceExecutingContext context)
    {
        var logger = context.HttpContext.RequestServices
            .GetService(typeof(ILogger<ResourceFilter>)) as ILogger<ResourceFilter>;

        var controllerName = context.RouteData.Values["controller"]?.ToString();
        var actionName = context.RouteData.Values["action"]?.ToString();

        logger?.LogInformation(
            "【Resource 開始執行】Controller: {Controller}, Action: {Action}（尚未 Model Binding）",
            controllerName, actionName);

        // ===== 範例一：簡易快取（GET 請求結果快取，命中直接短路回應）=====
        if (context.HttpContext.Request.Method == HttpMethods.Get)
        {
            var cache = context.HttpContext.RequestServices
                .GetService(typeof(IMemoryCache)) as IMemoryCache;

            var cacheKey = CacheKeyPrefix + context.HttpContext.Request.Path
                + context.HttpContext.Request.QueryString;

            if (cache != null && cache.TryGetValue(cacheKey, out object cachedResult))
            {
                logger?.LogInformation("【命中快取】{CacheKey}，直接回傳，不進入 Action", cacheKey);

                // 直接設定 Result 並短路，後續 Model Binding / Action 皆不執行
                context.Result = new ObjectResult(cachedResult);
                return;
            }
        }

        // ===== 範例二：資源層級的存取限制（例如檢查 Header / IP 白名單）=====
        // if (!context.HttpContext.Request.Headers.ContainsKey("X-App-Key"))
        // {
        //     context.Result = new BadRequestObjectResult("缺少必要的 X-App-Key 標頭");
        //     return;
        // }
    }

    public void OnResourceExecuted(ResourceExecutedContext context)
    {
        var logger = context.HttpContext.RequestServices
            .GetService(typeof(ILogger<ResourceFilter>)) as ILogger<ResourceFilter>;

        var controllerName = context.RouteData.Values["controller"]?.ToString();
        var actionName = context.RouteData.Values["action"]?.ToString();

        if (context.Exception != null && !context.ExceptionHandled)
        {
            logger?.LogError(context.Exception,
                "【Resource 執行發生例外】Controller: {Controller}, Action: {Action}",
                controllerName, actionName);
        }
    }
}