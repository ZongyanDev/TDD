# 重用 .NET 自動化流程

[ci.yml](../.github/workflows/ci.yml) 決定觸發條件，[dotnet.yml](../.github/workflows/dotnet.yml) 是共用的建置、測試與打包流程。兩者只要求 `contents: read`，不需部署金鑰。

## 在這個 Repo 執行

| 觸發方式 | 建置和測試 | 產物 |
| --- | --- | --- |
| 推送至 main 或向 main 提出 PR | 自動 | TRX 與 Cobertura XML |
| Actions → .NET CI → Run workflow | 手動 | TRX 與 Cobertura XML |
| 在 main 手動執行，勾選 Package Release output | 手動 | 測試通過後另附 Release 建置檔 |

報告與建置檔保留 7 天。在 Actions 執行結果的 Artifacts 下載。建置失敗時可能沒有 TRX，零測試執行會讓工作失敗。打包只收集 `bin/Release` 的非隱藏檔案。這是測試專案的建置輸出，不會發佈 NuGet、建立 GitHub Release 或部署服務。

## 檢查結果

CI 執行 `dotnet format`，並將 Release 建置警告視為錯誤。測試通過後，[檢查腳本](../scripts/Test-Results.ps1) 讀取 TRX 和 Cobertura 報告，將執行數、行覆蓋率和分支覆蓋率寫到 Summary。沒有測試執行、找不到唯一一份報告或未覆蓋任何程式碼時，檢查會失敗。

[CodeQL](../.github/workflows/codeql.yml) 在 PR、推送至 main 及每週排程中分別分析 C# 和 Actions，需要 `security-events: write` 上傳結果。[Dependabot](../.github/dependabot.yml) 每週一檢查 NuGet 與 Actions 版本。安全性更新在 Repo 設定中另外啟用。更新 PR 需經審查，不會自動合併。

## 套用到另一個 Repo

複製 `ci.yml` 與 `dotnet.yml` 到新 Repo 的 `.github/workflows/`，並保留 `scripts/Test-Results.ps1` 的相對位置。測試專案需安裝 `coverlet.collector`。預設使用 .NET 10 SDK 與 VSTest，支援一份涵蓋率報告。若有多個測試專案，請分開執行或先合併報告。將 `ci.yml` 的 `jobs` 區塊改成下列形式，並填入實際路徑。

```yaml
jobs:
  check:
    uses: ./.github/workflows/dotnet.yml
    with:
      solution: src/Orders.sln
      sdk: '10.0.x'
      package: ${{ github.event_name == 'workflow_dispatch' && inputs.package }}
```

- `solution` 必填。可指向含測試的 solution 或測試專案。Linux 跑者區分路徑大小寫。
- `sdk` 對應 SDK 版本。若有 `global.json`，兩者需相容。
- `package` 預設關閉。新專案若會把機密設定複製到輸出目錄，請先縮小上傳範圍再啟用打包。預設分支若非 `main`，請一起更新觸發條件及打包條件。

首次套用時，核對執行的測試數量與本機一致，再檢查下載的產物。若未來需要正式部署，另設部署目標、環境審核與最小權限。
