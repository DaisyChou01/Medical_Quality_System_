# Medical Quality System

本專案是一個整合醫療品質指標監控 (KPI Monitoring) 與 PDCA 改善專案管理 (Project Management workflow) 的 Web 應用平台。透過資訊化工具落實醫療品質管理，並提供視覺化決策支援。

### Technology Stack

* **後端框架**: .NET 8 (ASP.NET Core MVC)
* **資料庫**: SQL Server / Entity Framework Core (DB First)
* **前端技術**: Vue.js, jQuery, AJAX, Bootstrap 5
* **視覺化工具**: Chart.js, Grid.js
* **互動組件**: SweetAlert2, Bootstrap Carousel
* **通訊服務**: MailKit (Gmail SMTP)
* **開發規範**: 採用 **Dependency Injection (DI)**, **Async/Await**, **Custom Action Filters**。

\---

### System Features

### 1\. 多維度權限與安全控管 (Access Control \& Security)

* **自定義過濾器 (Custom Filters)**：

  * `PermissionAttribute`: 實作 Action 級別的權限驗證，實現 `Role` 與 `ExcludeRole` 過濾。
  * `IsLoginAttribute`: 統一驗證使用者登入狀態。
* **三層級權限角色**：

  * **Admin**: 系統全域管理（指標數據 CSV 匯入、書籍資源管理）。
  * **Manager**: 跨科室指標概況 (OverallView) 查閱、進階數據分析與專案審核權限。
  * **Member**: 負責特定領域指標維護（如 `memberql`, `memberad`）及專案執行。
* **基礎控制器 (BaseController)**：封裝 `wwwrootPath`、`User` Session 狀態及 `IsLogin` 判斷，減少程式碼冗餘。

### 2\. 醫療指標視覺化儀表板 (KPI Dashboard)

* **核心指標監控 (Indicators)**：

  * **門診 (OPD)**: 監控門診人次、初診人次、初診率趨勢與同比成長率。
* **住院 (INPT)**: 監控住院人次、住院人日、佔床率 (OccRate)、平均住院天數 (ALOS) 趨勢。
* **急診 (ER)**: 監控檢傷分類分佈、暫留人次與急診轉住院率趨勢。
* **合併分析 (Combine)**：多月份範圍與科部別的趨勢比較圖表。

### 3\. 前後端分離分析模組 (Advanced Analytics)

* **Vue.js 整合**：在 `Combine/Index` 中嵌入 `Vue.js`，透過非同步串接 Web API。
* **動態下鑽 (Drill-down)**：實現即時指標趨勢與明細資料的層次化查詢，提升數據分析的響應效率。

### 4\. PDCA 專案管理工作流 (PDCA Workflow)

* **全生命週期 (CRUD)**：改善專案的新增、編輯、查閱、刪除與進度追蹤(草稿 / 審核中 / 執行中 / 已結案 / 逾期)，若專案逾期有管理機制須補充說明才能結案。
* **自動化通知機制**：

  * **系統內通知**: 專案建立後自動寫入 `ProjectNotify` 表，並即時提醒主管審核。
  * **外部郵件警示**: 整合 `MailKit`，當指標出現異常成長率（如 < -10%）時，自動觸發 Gmail 通知負責人。
* **互動體驗**: 採用 `SweetAlert2` 處理審核確認與刪除提示。

### 5\. 資源中心與數據維護 (Resources)

* **教材資源 (Product)**：提供醫療品質書籍管理，支援圖片上傳 (`FileStream`) 與前台展示。
* **批次數據更新**: 在 `EventController` 中實作讀取 CSV 檔案並寫入 SQL Server 的邏輯，模擬醫院自動化數據介接。

\---

### Database Schema

|資料表|欄位 (列舉)|型態|功能說明|
|-|-|-|-|
|**Employees**|EMPId / Role / Dept|int / nvarchar|儲存員工身分、所屬科部與角色權限|
|**Project**|ProjectId / Status / Progress|int / nvarchar|儲存專案 PDCA 內容、執行進度與審核狀態|
|**ProjectNotify**|ReceiverId / Message / IsRead|int / nvarchar|專案待辦、待審核、逾期通知紀錄|
|**ProjectMember**|MemberId / ProjectId |int |專案成員，串接Employees與Project，使用者可依科部別新增所屬科部內的員工作為專案成員|
|**OPD**|OpdDate / IsFirstTime / DeptID|nvarchar / int|門診資料|
|**INPT**|OccRate / BedDays / Visits|decimal / int|住院資料|
|**ER**|Triage / Boarding\_Visits|int|急診資料|
|**DeptTable**|DeptID / DeptName / DeptLevel|int / nvarchar|科部別資料，串接需下鑽科部別層的資料表|
|**TimeTable**|DataDate / YearMonth|nvarchar |時間表資料，串接需長期趨勢呈現的資料表|
|**Product**|Pid / Pname / Price / Image|int / nvarchar|書籍資料|
|**Cart**|Cartid / Pid / Amount|int|購物資料|

\---

## 

