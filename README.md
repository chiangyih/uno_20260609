# uno_20260609 專案說明

本專案是「Arduino Uno + Windows Forms」的串列埠控制展示。

核心目標：
- 使用 Arduino Uno 透過單字元命令控制內建 LED（ON/OFF）。
- 使用 Windows Forms 桌面工具選擇 COM 埠，送出控制命令。
- 透過序列埠形成最小可用的人機控制鏈路。

---

## 1. 專案組成

本倉庫目前包含兩個主要子系統：
- MCU 韌體子系統（PlatformIO / Arduino）
- Windows 桌面控制子系統（.NET 10 WinForms）

### 系統互動概念

```mermaid
flowchart LR
  A[WinFormsApp<br/>按鈕 ON/OFF] -->|Serial COM<br/>9600 baud| B[Arduino Uno]
  B --> C[讀取單字元 '1' 或 '0']
  C --> D[控制 LED_BUILTIN 高低電位]
  B --> E[回顯字元與 input 提示]
```

---

## 2. 目錄結構與責任

```text
uno_20260609/
├─ platformio.ini                 # PlatformIO 設定
├─ src/
│  └─ main.cpp                    # Arduino 主程式
├─ include/README                 # PlatformIO 預設說明
├─ lib/README                     # PlatformIO 預設說明
├─ test/README                    # PlatformIO 預設說明
└─ WinFormsApp/
   ├─ Program.cs                  # WinForms 進入點
   ├─ Form1.cs                    # 串列通訊與事件邏輯
   ├─ Form1.Designer.cs           # UI 版面配置
   ├─ Form1.resx                  # 視窗資源
   ├─ WinFormsApp.csproj          # .NET 專案設定
   └─ WinFormsApp.slnx            # 方案檔
```

補充：
- `WinFormsApp/bin` 與 `WinFormsApp/obj` 目前在版本庫中可見，屬於建構產物，通常建議忽略不追蹤。
- `.vs` 已加入 `.gitignore`，避免 IDE 與聊天快取進入版本控制。

---

## 3. Arduino 韌體設計

對應檔案：`src/main.cpp`

### 行為摘要
- 開機初始化序列埠（9600）與 LED 腳位。
- 在序列監控器印出 `input=` 提示。
- 持續輪詢序列輸入：
  - 收到 `'1'`：LED 亮
  - 收到 `'0'`：LED 滅
  - 收到 `\r` 或 `\n`：忽略
- 每次處理後回顯輸入並重印提示。

### 主要函式
- `setup()`：
  - `pinMode(LED_BUILTIN, OUTPUT)`
  - `digitalWrite(LED_BUILTIN, LOW)`
  - `Serial.begin(9600)`
- `loop()`：
  - `Serial.available()` 有資料才讀取
  - `Serial.read()` 逐字元處理
- `printPrompt()`：
  - 統一輸出 `input=` 提示，讓監控器輸入互動一致

---

## 4. WinForms 桌面工具設計

### 4.1 進入點
對應檔案：`WinFormsApp/Program.cs`
- `ApplicationConfiguration.Initialize()` 初始化應用配置。
- `Application.Run(new Form1())` 啟動主視窗。

### 4.2 UI 結構
對應檔案：`WinFormsApp/Form1.Designer.cs`

主要控制元件：
- `comboBoxPorts`：可用 COM 埠清單
- `buttonOn` / `buttonOff`：送出 ON/OFF 命令
- `buttonExit`：關閉應用
- `labelStatus`：顯示 LED 狀態
- `groupBoxConnection`、`tableLayoutPanelMain`、`flowLayoutPanelButtons`：版面配置

### 4.3 通訊與事件邏輯
對應檔案：`WinFormsApp/Form1.cs`

關鍵設計點：
- 固定鮑率 `9600`，與 Arduino 對齊。
- 命令協定使用單字元：
  - ON = `'1'`
  - OFF = `'0'`
- I/O 逾時 `1000ms`，降低 UI 卡死風險。
- 送命令採短連線策略：
  - 開啟串列埠 -> 寫入 1 個字元 -> 關閉並釋放
  - 降低 COM 埠長時間被占用風險

主要方法責任：
- `Form1_Load()`：載入時掃描 COM 埠
- `LoadAvailablePorts()`：填充下拉選單、設定按鈕可用狀態
- `buttonOn_Click()` / `buttonOff_Click()`：送命令並更新狀態文字
- `TrySendCommand()`：封裝完整通訊流程與例外處理
- `OpenSerialPort()` / `CloseSerialPort()`：串列埠生命週期管理
- `Form1_FormClosing()`：關閉視窗時確保資源釋放

例外處理覆蓋：
- `UnauthorizedAccessException`：COM 埠被占用
- `TimeoutException`：裝置未回應或連線異常
- `IOException`：I/O 中斷或裝置拔除
- 一般 `Exception`：兜底錯誤

---

## 5. 通訊協定

本專案協定非常精簡：
- 傳輸媒介：Serial COM
- 鮑率：`9600`
- 資料格式：單字元 ASCII

| 命令 | 來源 | 目標行為 |
|---|---|---|
| `1` | WinForms 按 ON | Arduino 將 LED 設為 HIGH |
| `0` | WinForms 按 OFF | Arduino 將 LED 設為 LOW |

---

## 6. 建構與執行

## 6.1 Arduino（PlatformIO）

需求：
- Visual Studio Code
- PlatformIO 擴充套件
- Arduino Uno 與對應 USB 驅動

常用指令（專案根目錄）：

```powershell
platformio run -e uno
platformio run -e uno -t upload
platformio device monitor -b 9600
```

### 6.2 WinForms（.NET 10）

需求：
- .NET SDK 10.x（需支援 Windows Forms）
- Windows 作業系統

常用指令（專案根目錄）：

```powershell
dotnet restore WinFormsApp/WinFormsApp.csproj
dotnet run --project WinFormsApp/WinFormsApp.csproj
```

執行流程建議：
1. 先上傳 Arduino 韌體並確認序列埠正常。
2. 啟動 WinFormsApp。
3. 在下拉選單選擇 COM 埠。
4. 按 ON/OFF 測試 LED 狀態。

---

## 7. 專案現況與建議

目前現況：
- 已具備端到端控制流程（桌面程式 -> 序列命令 -> MCU LED 控制）。
- 錯誤處理與資源釋放邏輯完整，適合當作串列通訊入門範例。

建議優化：
1. 將 `WinFormsApp/bin` 與 `WinFormsApp/obj` 加入 `.gitignore`，減少版本庫噪音。
2. 加入最小通訊回覆協定（例如 ACK/NACK）提升可觀測性。
3. 在 `test/` 建立基本單元測試或整合測試腳本。
4. 將 Arduino 命令解析抽離成函式，提升可維護性與可擴充性。

---

## 8. 主要設定檔摘要

### PlatformIO
對應檔案：`platformio.ini`
- `platform = atmelavr`
- `board = uno`
- `framework = arduino`
- `monitor_speed = 9600`

### WinForms 專案
對應檔案：`WinFormsApp/WinFormsApp.csproj`
- `TargetFramework = net10.0-windows`
- `UseWindowsForms = true`
- `Nullable = enable`
- `PackageReference: System.IO.Ports 10.0.8`

---

如果你要，我可以再幫你建立一份「開發者維護指南」（例如命名規範、提交策略、版本標籤策略、發版檢查清單），讓後續擴充更有一致性。
