# SplitBill 分帳

出遊、聚餐時記錄共同支出，自動算出「誰該轉給誰多少錢」的分帳 Web App。支援外幣自動換算台幣，電腦與手機都能使用，也可以加入手機主畫面當成 App 使用（PWA）。

<p align="center">
  <img src="docs/screenshots/group.png" width="260" alt="群組頁面" />
  <img src="docs/screenshots/add-expense.png" width="260" alt="新增支出" />
  <img src="docs/screenshots/settlement.png" width="260" alt="結算頁面" />
</p>

## 功能

- **群組與成員管理**：建立旅行或聚餐群組，新增、刪除成員
- **記錄支出**：填寫項目、金額、幣別、付款人與消費時間
- **兩種分攤方式**
  - 平均分攤：可勾選參與的成員
  - 自訂金額：例如有人沒喝酒，可以少付一點
- **外幣自動換算**：依消費日期查詢當天匯率，換算成台幣後再分攤
- **餘額計算**：每個人付出多少、應分攤多少、應收或應付多少
- **結算建議**：算出最少的轉帳方式，可一鍵複製結果貼到 LINE 群組
- **手機優先介面**：響應式版面，支援 PWA 加入主畫面

## 技術架構

| 層級 | 技術 |
|---|---|
| 後端 | ASP.NET Core Web API（.NET 10）、Entity Framework Core |
| 資料庫 | PostgreSQL |
| 前端 | Blazor WebAssembly（PWA）、Bootstrap |
| 測試 | xUnit |
| 容器化 | Docker、Docker Compose、nginx |
| 部署 | Render（API）、Neon（PostgreSQL）、Cloudflare Workers（前端） |

```mermaid
flowchart LR
    Browser["瀏覽器 / 手機<br/>Blazor WebAssembly"] -->|HTTPS + JSON| API["ASP.NET Core Web API"]
    API -->|EF Core| DB[("PostgreSQL")]
    API -->|HttpClient| Rate["匯率 API<br/>currency-api"]
```

## 專案結構

```
SplitBill/
├── src/
│   ├── SplitBill.Api/          # Web API
│   │   ├── Controllers/        # HTTP 端點
│   │   ├── Services/           # 商業邏輯（分攤、餘額、結算、匯率）
│   │   ├── Repositories/       # 資料存取
│   │   ├── Entities/           # 資料表對應的類別
│   │   ├── Data/               # DbContext
│   │   ├── Infrastructure/     # 全域錯誤處理
│   │   └── Migrations/
│   ├── SplitBill.Client/       # Blazor WebAssembly 前端
│   └── SplitBill.Shared/       # 前後端共用的 DTO
├── tests/
│   └── SplitBill.Tests/        # xUnit 單元測試
└── docker-compose.yml
```

採用 **Controller → Service → Repository** 分層：Controller 只處理 HTTP，商業規則集中在 Service，資料存取集中在 Repository。DTO 放在 Shared 專案，前後端使用同一份型別，欄位不會對不上。

## 設計重點

### 金額分攤：保證加總等於總額

100 元分給 3 個人，各自四捨五入會變成 33 + 33 + 33 = 99。本專案使用**最大餘數法**：

1. 先將金額換算成最小單位的整數（台幣 1 元），用整數運算，避免浮點數誤差
2. 每人先分到無條件捨去的部分
3. 剩下的零頭，依小數部分由大到小分配；同分時依成員順序

平均分攤是「每人比例都是 1」的特例，因此兩種分攤方式共用同一個演算法。

```
2,246 元依 60,000 : 30,000 韓元的比例分攤
  A：1497.33 → 1497
  B： 748.67 →  748 + 1（小數部分較大，拿到零頭）= 749
  合計 2,246 ✅
```

### 外幣換算

- 依消費時間的**台灣日期**查詢匯率，查不到時往前找最近一個有報價的日子
- 匯率與匯率日期**與支出一起存入資料庫**，之後匯率變動也不影響舊帳
- **先將總額換算成台幣再分攤**，只四捨五入一次，台幣加總一定等於總額
- 匯率來源抽象成 `IExchangeRateProvider` 介面，更換資料來源只需替換一個類別

### 結算建議

將成員分成應收與應付兩邊，各自依金額排序後貪婪配對：欠最多的人轉給應收最多的人。N 個人最多只需要 N − 1 筆轉帳。

### 錯誤處理

- **預期中的錯誤**（找不到資料、名稱重複、資料不合理）：Service 回傳 `Result<T>`，由 Controller 轉換成 400 / 404 / 409
- **預期外的錯誤**（例如資料庫斷線）：由全域 `IExceptionHandler` 攔截，完整錯誤只寫入 log，對外只回傳統一訊息與 `traceId`
- 所有錯誤回應都是 **ProblemDetails** 格式，前端只需要一套處理邏輯

### 資料一致性

- 同群組成員名稱重複：先在 Service 檢查以回傳清楚的訊息，同時以資料庫唯一索引防止同時送出的請求
- 有支出紀錄的成員不能刪除（資料庫 `RESTRICT` + Service 預先檢查）
- 刪除群組時，在交易中依序刪除分攤、支出與群組

## 本機執行

### 使用 Docker（建議）

只需要安裝 Docker Desktop：

```bash
git clone https://github.com/B10657150/SplitBill.git
cd SplitBill
docker compose up --build
```

| 服務 | 網址 |
|---|---|
| 前端 | http://localhost:5066 |
| API 文件（Swagger） | http://localhost:5089/swagger |

資料表會在 API 啟動時自動建立。

### 不使用 Docker

需要 .NET 10 SDK 與 PostgreSQL。

```bash
# 設定資料庫連線字串（存在本機，不會進入 Git）
cd src/SplitBill.Api
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=splitbill;Username=postgres;Password=你的密碼"

# 建立資料表
cd ../..
dotnet tool restore
dotnet ef database update --project src/SplitBill.Api

# 啟動 API（終端機 1）
cd src/SplitBill.Api && dotnet run

# 啟動前端（終端機 2）
cd src/SplitBill.Client && dotnet run
```

## 測試

```bash
dotnet test
```

單元測試涵蓋：

- 平均分攤與比例分攤（含除不盡、零頭分配、加總必須等於總額）
- 外幣換算與四捨五入規則
- 匯率 API 回應解析（含非 JSON 回應）
- 餘額計算（所有人餘額加總為 0）
- 結算建議（套用轉帳後每個人都結清、轉帳次數不超過 N − 1）

## 部署架構

| 元件 | 平台 | 說明 |
|---|---|---|
| 前端 | Cloudflare Workers | 靜態檔案，以 Wrangler 部署，設定 SPA 路由 |
| API | Render | 以 Dockerfile 建置，push 到 GitHub 後自動重新部署 |
| 資料庫 | Neon | 託管 PostgreSQL |

連線字串、CORS 允許來源等設定皆以環境變數提供，不寫在程式碼中。

## 未來規劃

- [ ] 使用者登入（JWT），每個人只能看到自己的群組
- [ ] API 整合測試（`WebApplicationFactory`）
- [ ] GitHub Actions：自動測試與部署
- [ ] 支出編輯功能
