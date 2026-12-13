# 重用 .NET 自動化流程

[ci.yml](../.github/workflows/ci.yml) 決定觸發條件，[dotnet.yml](../.github/workflows/dotnet.yml) 是共用的建置、測試與打包流程。兩者只要求 `contents: read`，不需部署金鑰。

## 在這個 Repo 執行

| 觸發方式 | 建置和測試 | 產物 |
| --- | --- | --- |
| 推送至 main 或向 main 提出 PR | 自動 | TRX 測試報告 |
| Actions → .NET CI → Run workflow | 手動 | TRX 測試報告 |
| 在 main 手動執行，勾選 Package Release output | 手動 | 測試通過後另附 Release 建置檔 |

報告與建置檔保留 7 天。在 Actions 執行結果的 Artifacts 下載。建置失敗時可能沒有 TRX，零測試執行會讓工作失敗。打包只收集 `bin/Release` 的非隱藏檔案。這是測試專案的建置輸出，不會發佈 NuGet、建立 GitHub Release 或部署服務。

## 套用到另一個 Repo

複製兩個 YAML 到新 Repo 的 `.github/workflows/`。保留共用檔，將 `ci.yml` 的 `jobs` 區塊改成下列形式，並填入實際路徑。預設使用 .NET 10 SDK 與 VSTest。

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
- `roll_forward` 預設為 `Minor`。這個舊專案例外使用 `LatestMajor`，讓測試程序使用較新的 Runtime。
- `package` 預設關閉。新專案若會把機密設定複製到輸出目錄，請先縮小上傳範圍再啟用打包。預設分支若非 `main`，請一起更新觸發條件及打包條件。

首次套用時，核對執行的測試數量與本機一致，再檢查下載的產物。若未來需要正式部署，另設部署目標、環境審核與最小權限。
