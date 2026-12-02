# mvcfull11

ASP.NET Core MVC（.NET 11）「完整版」`dotnet new` 自訂範本。建立專案時，檔名、命名空間與內容中所有的 `mvcfull11` 都會被替換成新專案名稱。

- 範本名稱：ASP.NET Core MVC C# 完整版 .net11.0
- shortName：`mvcfull11`

## 內含功能

- **資料存取**：Entity Framework Core（SQL Server）、Dapper、ADO.NET，並提供 `EFGenericRepository<T>` 與 `DapperRepository`
- **驗證**：MVC 頁面使用 Session 搭配 `[Login]` 角色檢查；WebAPI 使用 JWT Bearer
- **Area 後台**：`Areas/Admin`，含多種版面（`_Layout`、`_LayoutAdmin`、`_LayoutLite`）與共用 CRUD 部分檢視
- **API 文件**（僅 Development）：OpenAPI、Scalar、Swagger UI
- **共用元件**：Filter、擴充方法、寄信（Gmail）、加解密、行事曆、多語系等服務（位於 `AppCodes/`）
- **前端函式庫**：由 [libman.json](libman.json) 管理，已安裝於 `wwwroot/lib`（Bootstrap、jQuery、Chart.js、FullCalendar、SweetAlert2 等）

## 環境需求

- [.NET 11 SDK](https://dotnet.microsoft.com/download)
- SQL Server（使用資料庫功能時）

## 安裝範本

```powershell
# 於本資料夾執行
dotnet new install .

# 解除安裝
dotnet new uninstall <本資料夾絕對路徑>
```

## 使用範本建立專案

```powershell
dotnet new mvcfull11 -n MyApp
cd MyApp
```

## 建立後的設定

編輯 `appsettings.json`（範本內皆為 `xxxxxxxx` 佔位值）：

| 區段 | 說明 |
| --- | --- |
| `ConnectionStrings:dbconn` | SQL Server 連線字串 |
| `Applications` | 應用程式名稱、版本、管理者資訊；`DebugMode` 開啟時會自動以 Debug 身分略過登入 |
| `Gmail` | 寄信用 SMTP 設定 |
| `Authentication` | Google／Facebook／Line 登入設定 |
| `JwtSettings` | JWT 的 `Issuer`、`Audience`、`SignKey`（未設定時使用 Program.cs 內的預設值，正式環境請務必自行設定） |

## 開發

```powershell
dotnet build MyApp.csproj
dotnet run --project MyApp.csproj        # http://localhost:5062 ／ https://localhost:7074
dotnet watch run --project MyApp.csproj
dotnet publish MyApp.csproj
```

（直接在本範本資料夾開發時，將 `MyApp` 換成 `mvcfull11`。）

VS Code 的 build／publish／watch 工作定義於 [.vscode/tasks.json](.vscode/tasks.json)。

## 專案結構

```
AppCodes/     共用基礎設施（BaseController、Service、Filter、Repository、擴充方法）
Areas/Admin/  後台 Area
Controllers/  前台控制器
Models/       dbEntities（EF Core DbContext）與檢視模型
Views/        Razor 檢視與共用部分檢視
wwwroot/      靜態檔案與前端函式庫
.template.config/template.json  範本設定
```

更多開發細節請參考 [CLAUDE.md](CLAUDE.md)。
