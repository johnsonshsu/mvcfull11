# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## 專案性質

這是一個 **dotnet new 自訂範本**（shortName：`mvcfull11`），內容為「完整版」ASP.NET Core MVC（net11.0）後台骨架，不是一般的應用程式專案。範本設定位於 [.template.config/template.json](.template.config/template.json)，其中 `sourceName` 為 `mvcfull11`：使用範本建立專案時，檔名、命名空間與內容中所有的 `mvcfull11` 字串都會被替換成新專案名稱。因此：

- 新增或修改檔案時，專案名稱相關字串（命名空間、csproj 名稱、`.vscode/tasks.json` 中的 csproj 路徑等）必須維持 `mvcfull11`，不可寫死其他名稱。
- 目前沒有測試專案，也沒有 lint 設定。

## 常用指令

```powershell
dotnet build mvcfull11.csproj
dotnet run --project mvcfull11.csproj        # http://localhost:5062 ／ https://localhost:7074
dotnet watch run --project mvcfull11.csproj  # 等同 VS Code 的 watch 工作
dotnet publish mvcfull11.csproj

# 安裝／解除安裝此範本（於本資料夾上層或指定路徑執行）
dotnet new install .
dotnet new uninstall <本資料夾絕對路徑>
dotnet new mvcfull11 -n MyApp
```

VS Code 的 build／publish／watch 工作定義於 [.vscode/tasks.json](.vscode/tasks.json)。

## 架構

採 minimal hosting，所有服務與管線設定集中在 [Program.cs](Program.cs)（以 `#region` 分段）。需讀多個檔案才看得出的重點：

- **全域 using**：Program.cs 開頭以 `global using` 宣告 `mvcfull11.Models`、Dapper、EF Core、SqlClient、X.PagedList 等，因此各 `.cs` 檔不需重複 using。`AppCodes/` 下的類別多數沒有 namespace（全域型別）。
- **三套資料存取並存**：EF Core（[Models/dbEntities.cs](Models/dbEntities.cs)，連線字串名稱 `dbconn`）、Dapper（`AppCodes/AppClass/DapperRepository.cs`、`DapperSql.cs`，Program.cs 已註冊 `DateOnly`／`TimeOnly` 型別處理器）、以及 `AdoNetSqlClient.cs`；另有 `EFGenericRepository<T>`。
- **共用基礎設施放在 [AppCodes/](AppCodes/)**：
  - `AppBase/BaseController`：提供共用的 `Search`／`Sort`／`ErrorMessage` 動作，並持有 `db`、`Security` 等欄位，業務控制器預期繼承它。
  - `AppService/*`：**靜態類別**（`AppService`、`SessionService`、`ActionService` 等），透過 `HttpContextAccessor` 取得 Session／Request 狀態，而非建構子注入。`AppService` 從 `appsettings.json` 的 `Applications` 區段讀取設定。
  - `AppClass/LoginAttribute`、`SecurityAttribute`：以 Session 為基礎的登入／角色檢查（`[Login(RoleList="...")]`），與 JWT 無關。`appsettings` 的 `Applications:DebugMode` 開啟且 `LoginMode` 未啟用時，會自動以「Debug」身分略過登入。
  - `AppFilter/*`：Action／Authorization／Exception／Resource／Result 各類 filter。
- **兩種驗證並存**：MVC 頁面用 Session（20 分鐘 IdleTimeout）＋ `[Login]`；WebAPI 用 JWT Bearer（`JWTServices`，設定來自 `JwtSettings` 區段，缺少時使用 Program.cs 內的預設值）。
- **Area 結構**：`Areas/Admin` 為後台，路由定義三組（`forms`、`areas`、`default`）。後台共用的 CRUD 部分檢視放在 `Views/Shared/_Partial*.cshtml`，另有 `_Layout`、`_LayoutAdmin`、`_LayoutLite` 三種版面。
- **API 文件**：僅在 Development 啟用，同時掛載 `MapOpenApi`、Scalar（`MapScalarApiReference`）與 Swashbuckle（Swagger UI）；Swagger 會讀取編譯產生的 XML 註解檔，因此 `GenerateDocumentationFile` 不可關閉。
- **靜態檔案**：同時使用 `MapStaticAssets()`（路由上 `.WithStaticAssets()`）與 `UseStaticFiles()`。前端函式庫由 [libman.json](libman.json) 定義，已安裝並 commit 在 `wwwroot/lib`。
- 非 Development 環境才啟用 `UseExceptionHandler("/Home/Error")` 與 HSTS。

## 專案慣例

- [mvcfull11.csproj](mvcfull11.csproj) 啟用 `Nullable`，但在 `NoWarn` 中刻意抑制了多數 nullable 警告（CS8600–CS8604、CS8618）與部分 IDE／分析器警告；Debug 與 Release 兩組清單相同，修改時需同步。
- 啟用 `GenerateDocumentationFile` 與 OpenAPI 文件產生（輸出至專案根目錄）。
- 程式碼註解與 XML 文件註解使用繁體中文，並以 `#region 欄位(Field)`／`#region 建構子(Constructor)` 這類中文分區組織類別。
- [appsettings.json](appsettings.json) 內的連線字串、Gmail、Google／Facebook／Line 驗證等皆為 `xxxxxxxx` 佔位值；實際值不應寫入範本。
