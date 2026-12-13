# TDD｜按日期查詢預算

[![.NET CI](https://github.com/ChenZongYanLive/TDD/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/ChenZongYanLive/TDD/actions/workflows/ci.yml)

給定每月預算，查詢任意一段日期可用的金額。這個 C# 練習使用 NUnit 驗證計算結果，使用 NSubstitute 模擬資料來源。執行時不需要資料庫。

## 從一個跨月案例開始

11 月預算為 3,000 元，12 月為 3,100 元。查詢 11 月 28 日到 12 月 3 日，兩個月各算 3 天。每天都是 100 元，總額為 **600 元**。

| 查詢情境 | 起訖日期（含首尾） | 預期金額 |
| --- | --- | ---: |
| 單日 | 2021-11-01 至 2021-11-01 | 100 |
| 整月 | 2021-11-01 至 2021-11-30 | 3,000 |
| 跨月各取部分天數 | 2021-11-28 至 2021-12-03 | 600 |
| 兩個完整月份 | 2021-11-01 至 2021-12-31 | 6,100 |
| 起日晚於迄日 | 2021-11-28 至 2021-11-03 | 0 |

先讀 [5 個測試](TDD/TDD_Budget/UnitTest1.cs)，再看 [BudgetService.Query](TDD/TDD_Budget/BudgetService.cs) 如何取用 [IBudgetRepo](TDD/TDD_Budget/IBudgetRepo.cs) 的資料。

## 執行測試

在 Repo 根目錄使用 .NET 10 SDK 與 PowerShell 7。第一次執行會從 NuGet 還原套件。

```powershell
dotnet restore .\TDD\TDD.sln
dotnet build .\TDD\TDD.sln --configuration Release --no-restore
dotnet test .\TDD\TDD.sln --configuration Release --no-build --environment DOTNET_ROLL_FORWARD=LatestMajor
```

專案仍以 `net5.0` 為目標。最後一行允許測試程序使用已安裝的新版 .NET Runtime，不會修改專案的目標版本。

## 已知限制

部分月份的每日預算使用整數除法。若月預算無法整除當月天數，餘數會被捨去。例如 11 月預算為 1,000 元時，查詢一天會得到 33 元。若要用於實際帳務，應先確定餘額分配及進位規則，再補測試。

## 開發與驗證

推送至 `main` 或向它提出 PR 時，[GitHub Actions](https://github.com/ChenZongYanLive/TDD/actions/workflows/ci.yml) 會建置並執行測試。手動執行時可另外打包 Release 測試輸出，供下載檢查。流程不會部署到外部服務。

[開發規範與命名](CONTRIBUTING.md) · [重用 .NET 工作流程](docs/automation.md)
