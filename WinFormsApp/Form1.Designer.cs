namespace WinFormsApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            comboBoxPorts = new ComboBox();
            buttonOn = new Button();
            buttonOff = new Button();
            buttonExit = new Button();
            labelStatus = new Label();
            labelPortTitle = new Label();
            groupBoxConnection = new GroupBox();
            tableLayoutPanelMain = new TableLayoutPanel();
            flowLayoutPanelButtons = new FlowLayoutPanel();
            groupBoxConnection.SuspendLayout();
            tableLayoutPanelMain.SuspendLayout();
            flowLayoutPanelButtons.SuspendLayout();
            SuspendLayout();
            // 
            // comboBoxPorts
            // 
            comboBoxPorts.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxPorts.FormattingEnabled = true;
            comboBoxPorts.Location = new Point(87, 23);
            comboBoxPorts.Margin = new Padding(2);
            comboBoxPorts.Name = "comboBoxPorts";
            comboBoxPorts.Size = new Size(175, 23);
            comboBoxPorts.TabIndex = 1;
            // 
            // buttonOn
            // 
            buttonOn.Location = new Point(0, 5);
            buttonOn.Margin = new Padding(0, 0, 8, 0);
            buttonOn.Name = "buttonOn";
            buttonOn.Size = new Size(98, 35);
            buttonOn.TabIndex = 2;
            buttonOn.Text = "開啟 (ON)";
            buttonOn.UseVisualStyleBackColor = true;
            buttonOn.Click += buttonOn_Click;
            // 
            // buttonOff
            // 
            buttonOff.Location = new Point(106, 5);
            buttonOff.Margin = new Padding(0, 0, 8, 0);
            buttonOff.Name = "buttonOff";
            buttonOff.Size = new Size(98, 35);
            buttonOff.TabIndex = 3;
            buttonOff.Text = "關閉 (OFF)";
            buttonOff.UseVisualStyleBackColor = true;
            buttonOff.Click += buttonOff_Click;
            // 
            // buttonExit
            // 
            buttonExit.Location = new Point(214, 7);
            buttonExit.Margin = new Padding(2);
            buttonExit.Name = "buttonExit";
            buttonExit.Size = new Size(98, 35);
            buttonExit.TabIndex = 4;
            buttonExit.Text = "離開";
            buttonExit.UseVisualStyleBackColor = true;
            buttonExit.Click += buttonExit_Click;
            // 
            // labelStatus
            // 
            labelStatus.AutoSize = true;
            labelStatus.Font = new Font("Microsoft JhengHei UI", 14F, FontStyle.Bold);
            labelStatus.Location = new Point(13, 127);
            labelStatus.Margin = new Padding(2, 0, 2, 0);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(115, 24);
            labelStatus.TabIndex = 2;
            labelStatus.Text = "狀態: 未設定";
            // 
            // labelPortTitle
            // 
            labelPortTitle.AutoSize = true;
            labelPortTitle.Location = new Point(13, 26);
            labelPortTitle.Margin = new Padding(2, 0, 2, 0);
            labelPortTitle.Name = "labelPortTitle";
            labelPortTitle.Size = new Size(70, 15);
            labelPortTitle.TabIndex = 0;
            labelPortTitle.Text = "選擇串列埠:";
            // 
            // groupBoxConnection
            // 
            groupBoxConnection.Controls.Add(comboBoxPorts);
            groupBoxConnection.Controls.Add(labelPortTitle);
            groupBoxConnection.Dock = DockStyle.Top;
            groupBoxConnection.Location = new Point(13, 12);
            groupBoxConnection.Margin = new Padding(2);
            groupBoxConnection.Name = "groupBoxConnection";
            groupBoxConnection.Padding = new Padding(8);
            groupBoxConnection.Size = new Size(366, 60);
            groupBoxConnection.TabIndex = 0;
            groupBoxConnection.TabStop = false;
            groupBoxConnection.Text = "連線";
            groupBoxConnection.Enter += groupBoxConnection_Enter;
            // 
            // tableLayoutPanelMain
            // 
            tableLayoutPanelMain.AutoSize = true;
            tableLayoutPanelMain.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tableLayoutPanelMain.ColumnCount = 1;
            tableLayoutPanelMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanelMain.Controls.Add(groupBoxConnection, 0, 0);
            tableLayoutPanelMain.Controls.Add(flowLayoutPanelButtons, 0, 1);
            tableLayoutPanelMain.Controls.Add(labelStatus, 0, 2);
            tableLayoutPanelMain.Dock = DockStyle.Fill;
            tableLayoutPanelMain.Location = new Point(0, 0);
            tableLayoutPanelMain.Margin = new Padding(2);
            tableLayoutPanelMain.Name = "tableLayoutPanelMain";
            tableLayoutPanelMain.Padding = new Padding(11, 10, 11, 10);
            tableLayoutPanelMain.RowCount = 3;
            tableLayoutPanelMain.RowStyles.Add(new RowStyle());
            tableLayoutPanelMain.RowStyles.Add(new RowStyle());
            tableLayoutPanelMain.RowStyles.Add(new RowStyle());
            tableLayoutPanelMain.Size = new Size(392, 176);
            tableLayoutPanelMain.TabIndex = 0;
            tableLayoutPanelMain.Paint += tableLayoutPanelMain_Paint;
            // 
            // flowLayoutPanelButtons
            // 
            flowLayoutPanelButtons.AutoSize = true;
            flowLayoutPanelButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowLayoutPanelButtons.Controls.Add(buttonOn);
            flowLayoutPanelButtons.Controls.Add(buttonOff);
            flowLayoutPanelButtons.Controls.Add(buttonExit);
            flowLayoutPanelButtons.Dock = DockStyle.Top;
            flowLayoutPanelButtons.Location = new Point(13, 76);
            flowLayoutPanelButtons.Margin = new Padding(2);
            flowLayoutPanelButtons.Name = "flowLayoutPanelButtons";
            flowLayoutPanelButtons.Padding = new Padding(0, 5, 0, 5);
            flowLayoutPanelButtons.Size = new Size(366, 49);
            flowLayoutPanelButtons.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(392, 176);
            Controls.Add(tableLayoutPanelMain);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(2);
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "串列埠控制";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            groupBoxConnection.ResumeLayout(false);
            groupBoxConnection.PerformLayout();
            tableLayoutPanelMain.ResumeLayout(false);
            tableLayoutPanelMain.PerformLayout();
            flowLayoutPanelButtons.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBoxPorts;
        private Button buttonOn;
        private Button buttonOff;
        private Button buttonExit;
        private Label labelStatus;
        private Label labelPortTitle;
        private GroupBox groupBoxConnection;
        private TableLayoutPanel tableLayoutPanelMain;
        private FlowLayoutPanel flowLayoutPanelButtons;
    }
}
