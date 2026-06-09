using System.IO.Ports;

// namespace WinFormsApp 為專案的命名空間，
namespace WinFormsApp
{
    // Form1 是一個繼承自 Form 的類別，代表應用程式的主視窗；
    // partial class代表部分實現，整句的意思是 Form1 類別的部分程式碼在這個檔案中實現。
    // Form1:Form 是 Windows Forms 應用程式中的基本視窗類別，提供了建立和管理視窗的功能。
    public partial class Form1 : Form
    {
        // ===== 串列通訊設定 =====
        // Arduino 端目前使用 9600 baud，並以 Serial.read() 讀取單一字元命令。
        private const int DefaultBaudRate = 9600;

        // 單字元命令（對應 Arduino 端 char input = Serial.read();）
        private const char CmdOn = '1';
        private const char CmdOff = '0';

        // 串列埠 I/O 等待上限時間為 1000 毫秒（避免 UI 執行緒因為裝置異常而卡住太久）
        private const int IoTimeoutMs = 1000;
        // SerialPort? serialPort 這行宣告了一個可空的 SerialPort 物件，初始值為 null，?代表可空類型(可空的意思是該變數可以被賦值為 null)。  
        private SerialPort? serialPort;

        // ===== UI 元件 =====
        // 這裡宣告了幾個 UI 元件的變數，這些變數將在 InitializeComponent() 方法中被初始化和配置。
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // 表單載入時：掃描目前電腦可用的 COM 埠並填入下拉選單。
            LoadAvailablePorts();
        }

        private void LoadAvailablePorts()
        {
            // 取得目前系統可用的串列埠名稱（例如 COM3、COM5...）
            string[] ports = SerialPort.GetPortNames();
            comboBoxPorts.Items.Clear();

            if (ports.Length > 0)
            {
                // 有可用 COM 埠：加入清單並預設選取第一個。
                comboBoxPorts.Items.AddRange(ports);
                comboBoxPorts.SelectedIndex = 0;
                buttonOn.Enabled = true;
                buttonOff.Enabled = true;
                labelStatus.Text = "狀態: 未設定";
                labelStatus.ForeColor = SystemColors.ControlText;
            }
            else
            {
                // 沒有可用 COM 埠：禁用控制按鈕並提示使用者。
                buttonOn.Enabled = false;
                buttonOff.Enabled = false;
                labelStatus.Text = "狀態: 未偵測到串列埠";
                labelStatus.ForeColor = SystemColors.GrayText;
                MessageBox.Show("未偵測到可用的串列埠！", "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void buttonOn_Click(object sender, EventArgs e)
        {
            // 送出 ON 命令。
            if (!TrySendCommand(CmdOn, out string? errorMessage))
            {
                ShowSendError(errorMessage);
                return;
            }

            labelStatus.Text = "LED狀態: ON";
            labelStatus.ForeColor = Color.Red;
        }

        private void buttonOff_Click(object sender, EventArgs e)
        {
            // 送出 OFF 命令。
            if (!TrySendCommand(CmdOff, out string? errorMessage))
            {
                ShowSendError(errorMessage);
                return;
            }

            labelStatus.Text = "LED 狀態: OFF";
            labelStatus.ForeColor = Color.Black;
        }

        private void SetBusy(bool isBusy)
        {
            UseWaitCursor = isBusy;
            buttonOn.Enabled = !isBusy && comboBoxPorts.SelectedItem != null;
            buttonOff.Enabled = !isBusy && comboBoxPorts.SelectedItem != null;
            comboBoxPorts.Enabled = !isBusy;
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void OpenSerialPort()
        {
            // 已開啟則直接沿用（雖然目前流程是每次送完就關，但仍保留防禦式檢查）。
            if (serialPort != null && serialPort.IsOpen)
            {
                return;
            }

            // 從下拉選單取得使用者選擇的 COM 埠名稱。
            string portName = comboBoxPorts.SelectedItem?.ToString() ?? "";

            var port = new SerialPort(portName)
            {
                BaudRate = DefaultBaudRate,
                Parity = Parity.None,
                DataBits = 8,
                StopBits = StopBits.One,
                Handshake = Handshake.None,
                WriteTimeout = IoTimeoutMs,
                ReadTimeout = IoTimeoutMs
            };

            try
            {
                port.Open();
                serialPort = port;
            }
            catch
            {
                port.Dispose();
                throw;
            }
        }

        private void CloseSerialPort()
        {
            // 關閉並釋放串列埠資源。
            // 目前採用「短連線」策略：每次送出命令後就立即關閉並 Dispose，降低埠被占用或鎖住的機率。
            if (serialPort != null && serialPort.IsOpen)
            {
                serialPort.Close();
            }

            serialPort?.Dispose();
            serialPort = null;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // 視窗關閉時：確保資源已完全釋放。
            CloseSerialPort();
        }

        private bool TrySendCommand(char command, out string? errorMessage)
        {
            // 封裝「開啟串列埠 → 寫入命令 → 關閉/釋放」流程，
            // 讓 Click 事件處理更簡潔，也集中處理例外與 busy 狀態。
            errorMessage = null;

            if (comboBoxPorts.SelectedItem == null)
            {
                errorMessage = "請先選擇串列埠！";
                return false;
            }

            try
            {
                SetBusy(true);
                OpenSerialPort();

                // Arduino 端以 Serial.read() 讀取單一字元，因此這裡只送出 1 個字元。
                serialPort?.Write(new[] { command }, 0, 1);
                return true;
            }
            catch (UnauthorizedAccessException)
            {
                errorMessage = "無法開啟串列埠：可能被其他程式占用。\n\n請關閉其他可能使用該 COM 埠的程式後再試一次。";
                return false;
            }
            catch (TimeoutException)
            {
                errorMessage = "傳送逾時：請確認 Arduino 已連接且 COM 埠正確。";
                return false;
            }
            catch (IOException ex)
            {
                errorMessage = $"I/O 錯誤：{ex.Message}\n\n可能是裝置已中斷或被拔除。";
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = $"傳送失敗：{ex.Message}";
                return false;
            }
            finally
            {
                CloseSerialPort();
                SetBusy(false);
            }
        }

        private static void ShowSendError(string? errorMessage)
        {
            // 統一顯示錯誤對話框（避免每個事件處理重複寫 MessageBox）。
            MessageBox.Show(errorMessage ?? "發生未知錯誤。", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void groupBoxConnection_Enter(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanelMain_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
