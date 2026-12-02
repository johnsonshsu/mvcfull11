# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## 專案性質

這是一個 **dotnet new 自訂範本**（shortName：`mvcfull11`），內容為精簡版 ASP.NET Core MVC（net11.0），不是一般的應用程式專案。範本設定位於 [.template.config/template.json](.template.config/template.json)，其中 `sourceName` 為 `mvcfull11`：使用範本建立專案時，檔名、命名空間與內容中所有的 `mvcfull11` 字串都會被替換成新專案名稱。因此：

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

標準的 ASP.NET Core MVC 精簡骨架，採 minimal hosting（全部設定在 [Program.cs](Program.cs)）：

- 使用 `AddControllersWithViews()`，路由為預設的 `{controller=Home}/{action=Index}/{id?}`。
- 靜態檔案使用 .NET 9 之後的 `MapStaticAssets()` 搭配路由上的 `.WithStaticAssets()`（不是 `UseStaticFiles()`）。
- 非 Development 環境才啟用 `UseExceptionHandler("/Home/Error")` 與 HSTS。
- 前端函式庫（bootstrap、jquery、jquery-validation）直接放在 `wwwroot/lib`，已 commit，無 npm／LibMan 流程。

## 專案慣例

- [mvcfull11.csproj](mvcfull11.csproj) 啟用 `Nullable`，但在 `NoWarn` 中刻意抑制了多數 nullable 警告（CS8600–CS8604、CS8618）與部分 IDE／分析器警告；Debug 與 Release 兩組清單相同，修改時需同步。
- 啟用 `GenerateDocumentationFile` 與 OpenAPI 文件產生（輸出至專案根目錄）。
