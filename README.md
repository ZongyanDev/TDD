# TDD｜按日期查詢預算

[![.NET CI](https://github.com/ZongyanDev/TDD/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/ZongyanDev/TDD/actions/workflows/ci.yml)
[![CodeQL](https://github.com/ZongyanDev/TDD/actions/workflows/codeql.yml/badge.svg?branch=main)](https://github.com/ZongyanDev/TDD/actions/workflows/codeql.yml)

給定每月預算，查詢任意一段日期可用的金額。這個 .NET 10 練習使用 NUnit 驗證結果，使用 NSubstitute 模擬資料來源，不需要資料庫。

## 從一個跨月案例開始

11 月預算為 3,000 元，12 月為 6,200 元。查詢 11 月 28 日到 12 月 3 日，兩個月各算 3 天，合計 **3 × 100 ＋ 3 × 200 ＝ 900 元**。

| 查詢情境 | 月預算（元） | 起訖日期（含首尾） | 結果（元） |
| --- | --- | --- | ---: |
| 同一天 | 11 月 3,000 | 2021-11-01 至 2021-11-01 | 100 |
| 月預算無法整除 | 11 月 1,000 | 2021-11-01 至 2021-11-02 | 66.67 |
| 跨月後才取位 | 11 月 1,000、12 月 1,003 | 2021-11-30 至 2021-12-01 | 65.69 |
| 閏日 | 2 月 2,900 | 2024-02-29 至 2024-02-29 | 100 |
| 起日晚於迄日 | 11 月 3,000 | 2021-11-28 至 2021-11-03 | 0 |

先讀 [NUnit 案例](TDD/TDD_Budget/BudgetServiceTests.cs)，再看 [BudgetService.Query](TDD/Budget.Core/BudgetService.cs) 如何取用 [IBudgetRepo](TDD/Budget.Core/IBudgetRepo.cs) 的資料。

## 計算規則

- 若開始時間晚於結束時間，直接回傳 0。其他情況以日曆日計算，即使只涵蓋當天的一部分也算一天。
- 每筆資料依「月預算 × 涵蓋天數 ÷ 當月天數」用 `decimal` 計算。相加後才四捨五入到小數第 2 位，中間值採 `AwayFromZero`。
- 月份格式為 `yyyyMM`。缺少的月份以 0 計，同月多筆累加。無效月份如 `202113` 會拋出 `FormatException`。
- 月預算輸入為整數。每次查詢獨立取位，逐日分開查再加總可能與整月金額相差幾分。

## 執行測試

在 Repo 根目錄使用 .NET 10 SDK 與 PowerShell 7。第一次執行會從 NuGet 還原套件。

```powershell
dotnet test ./TDD/TDD.sln -c Release
```

如需重現 CI 的格式檢查、建置和覆蓋率報告，可執行以下指令。

```powershell
$results = Join-Path $PWD ("TestResults/" + [guid]::NewGuid())
dotnet restore ./TDD/TDD.sln &&
  dotnet format ./TDD/TDD.sln --verify-no-changes --no-restore &&
  dotnet build ./TDD/TDD.sln -c Release --no-restore -warnaserror &&
  dotnet test ./TDD/TDD.sln -c Release --no-build --collect "XPlat Code Coverage" --logger trx --results-directory $results &&
  ./scripts/Test-Results.ps1 -Results $results
```

## 開發與驗證

[.NET CI](https://github.com/ZongyanDev/TDD/actions/workflows/ci.yml) 的 Summary 顯示執行數及 `Budget.Core` 的行與分支覆蓋率。Artifacts 提供 TRX 和 Cobertura XML。CodeQL 分析 C# 和 GitHub Actions，Dependabot 每週檢查 NuGet 與 Actions 更新。

[開發規範與命名](CONTRIBUTING.md) · [重用 .NET 工作流程](docs/automation.md)
