global using mvcfull11.Models;
global using Dapper;
global using Microsoft.AspNetCore.Authorization;
global using Microsoft.AspNetCore.Mvc;
global using Microsoft.AspNetCore.Mvc.Rendering;
global using Microsoft.Data.SqlClient;
global using Microsoft.EntityFrameworkCore;
global using System.Data;
global using System.ComponentModel.DataAnnotations;
global using System.ComponentModel.DataAnnotations.Schema;
global using X.PagedList;
global using X.PagedList.Extensions;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Globalization;
using System.Reflection;
using Scalar.AspNetCore;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Unicode;

// 讓 Dapper 支援 DateOnly 型別
Dapper.SqlMapper.AddTypeHandler(new DateOnlyTypeHandler());
// 讓 Dapper 支援 TimeOnly 型別
Dapper.SqlMapper.AddTypeHandler(new TimeOnlyTypeHandler());

var builder = WebApplication.CreateBuilder(args);
var currentDirectory = AppDomain.CurrentDomain.BaseDirectory;
var environmentName = builder.Environment.EnvironmentName;

// Add services to the container.
builder.Services.AddControllersWithViews();

#region DI 注入設定
builder.Services.AddSingleton<CssService>();
#endregion
#region Controller設定
builder.Services.AddControllers(options => { options.RespectBrowserAcceptHeader = true; });
builder.Services.AddRazorPages();
#endregion
#region 解決 Json 格式中文亂碼問題
builder.Services.AddRazorPages().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = null;
    options.JsonSerializerOptions.Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.CjkUnifiedIdeographs);
});
#endregion
#region 環境設定檔設定
builder.Configuration
    .SetBasePath(currentDirectory)
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddJsonFile($"appsettings.{environmentName}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();
#endregion
#region 資料庫連線設定
builder.Services.AddDbContext<dbEntities>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("dbconn")));
#endregion
#region WebAPI 設定
builder.Services.AddOpenApi(options =>
{
    options.OpenApiVersion = OpenApiSpecVersion.OpenApi3_1;
});
builder.Services.AddSingleton<JWTBase, JWTServices>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "待辦事項 WebAPI",
        Description = "一個 ASP.NET Core 管理待辦事項的 Web API",
        TermsOfService = new Uri("https://localhost:5050/Home/Terms"),
        Contact = new OpenApiContact { Name = "連絡我們", Url = new Uri("https://localhost:5050/Home/Contact") },
        License = new OpenApiLicense { Name = "版權宣告", Url = new Uri("https://localhost:5050/Home/License") }
    });
    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));
});
#endregion
#region WebAPI JWT 設定
var str_issuer = builder.Configuration.GetSection("JwtSettings").GetValue<string>("Issuer") ?? "mvcfull11";
var str_audience = builder.Configuration.GetSection("JwtSettings").GetValue<string>("Audience") ?? "mvcfull11";
var str_signing_key = builder.Configuration.GetSection("JwtSettings").GetValue<string>("SignKey") ?? "123730a1-1e99-428b-9f6d-9f3ed4021234";
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
    .AddJwtBearer(options =>
    {
        options.IncludeErrorDetails = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true, // 是否要啟用驗證發行者
            ValidIssuer = str_issuer, // 簽發者
            ValidateAudience = false, //是否要啟用驗證接收者 (由於一般沒有區分特別對象，因此通常不太需要設定，也不太需要驗證)
            ValidAudience = str_audience, // 接收者
            ValidateLifetime = true, // 是否要啟用驗證有效時間
            ValidateIssuerSigningKey = false, // 是否要啟用驗證金鑰，一般不需要去驗證，因為通常Token內只會有簽章
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(str_signing_key)), // 配置簽章驗證用金鑰
            RequireExpirationTime = true, // 是不是有過期時間
            ClockSkew = TimeSpan.FromSeconds(30) //時間偏移量（允許誤差時間）
        };
    });
#endregion
#region Session設定
builder.Services.AddDistributedMemoryCache(); // 將 Session 存在 ASP.NET Core 記憶體中
builder.Services.AddHttpContextAccessor(); // 設定加入 AddHttpContextAccessor
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20); // 設定 Session 過期時間, 單位為分鐘
                                                    //options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // 限制只有在 HTTPS 連線的情況下，才允許使用 Session
    options.Cookie.Name = "mvcfull11";
    options.Cookie.HttpOnly = true; // 表示此 Cookie 限伺服器讀取設定，document.cookie 無法存取
});
builder.Services.AddRazorPages().AddSessionStateTempDataProvider();
builder.Services.AddControllersWithViews().AddSessionStateTempDataProvider();
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
#endregion

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
app.UseSession();

#region WebAPI設定
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    app.UseSwagger();
    app.UseSwaggerUI();
}
#endregion

app.MapStaticAssets();
app.UseStaticFiles();

// 設定路由
app.MapControllerRoute(
    name: "forms",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}/{page}");
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();

