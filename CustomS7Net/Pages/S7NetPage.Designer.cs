namespace CustomS7Net.Pages
{
    partial class S7NetPage
    {
        /// <summary> 
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(S7NetPage));
            this.panel1 = new System.Windows.Forms.Panel();
            this.uiS7NetInfo = new Sunny.UI.UIRichTextBox();
            this.lblAddress = new Sunny.UI.UILabel();
            this.uiAddress = new Sunny.UI.UITextBox();
            this.uiSwitch = new Sunny.UI.UISwitch();
            this.uiRack = new Sunny.UI.UITextBox();
            this.uiLabel4 = new Sunny.UI.UILabel();
            this.uiLabel5 = new Sunny.UI.UILabel();
            this.uiSlot = new Sunny.UI.UITextBox();
            this.formsPlot1 = new ScottPlot.FormsPlot();
            this.uiS7StateLight = new Sunny.UI.UILight();
            this.btnMock = new Sunny.UI.UIButton();
            this.btnCollectData = new Sunny.UI.UIButton();
            this.uiLabel2 = new Sunny.UI.UILabel();
            this.ui_temperature = new Sunny.UI.UIDigitalLabel();
            this.uiLabel1 = new Sunny.UI.UILabel();
            this.uiPort = new Sunny.UI.UITextBox();
            this.uiIp = new Sunny.UI.UIIPTextBox();
            this.uiCheckBoxRoll = new Sunny.UI.UICheckBox();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.panel1.Controls.Add(this.uiCheckBoxRoll);
            this.panel1.Controls.Add(this.uiS7NetInfo);
            this.panel1.Controls.Add(this.lblAddress);
            this.panel1.Controls.Add(this.uiAddress);
            this.panel1.Controls.Add(this.uiSwitch);
            this.panel1.Controls.Add(this.uiRack);
            this.panel1.Controls.Add(this.uiLabel4);
            this.panel1.Controls.Add(this.uiLabel5);
            this.panel1.Controls.Add(this.uiSlot);
            this.panel1.Controls.Add(this.formsPlot1);
            this.panel1.Controls.Add(this.uiS7StateLight);
            this.panel1.Controls.Add(this.btnMock);
            this.panel1.Controls.Add(this.btnCollectData);
            this.panel1.Controls.Add(this.uiLabel2);
            this.panel1.Controls.Add(this.ui_temperature);
            this.panel1.Controls.Add(this.uiLabel1);
            this.panel1.Controls.Add(this.uiPort);
            this.panel1.Controls.Add(this.uiIp);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1059, 804);
            this.panel1.TabIndex = 0;
            // 
            // uiS7NetInfo
            // 
            this.uiS7NetInfo.FillColor = System.Drawing.Color.White;
            this.uiS7NetInfo.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiS7NetInfo.Location = new System.Drawing.Point(702, 83);
            this.uiS7NetInfo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiS7NetInfo.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiS7NetInfo.Name = "uiS7NetInfo";
            this.uiS7NetInfo.Padding = new System.Windows.Forms.Padding(2);
            this.uiS7NetInfo.ReadOnly = true;
            this.uiS7NetInfo.RectColor = System.Drawing.Color.White;
            this.uiS7NetInfo.ShowText = false;
            this.uiS7NetInfo.Size = new System.Drawing.Size(340, 126);
            this.uiS7NetInfo.TabIndex = 28;
            this.uiS7NetInfo.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAddress
            // 
            this.lblAddress.BackColor = System.Drawing.Color.Transparent;
            this.lblAddress.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lblAddress.Location = new System.Drawing.Point(459, 154);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(78, 43);
            this.lblAddress.TabIndex = 27;
            this.lblAddress.Text = "地址:";
            // 
            // uiAddress
            // 
            this.uiAddress.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.uiAddress.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiAddress.Location = new System.Drawing.Point(544, 147);
            this.uiAddress.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiAddress.MinimumSize = new System.Drawing.Size(1, 16);
            this.uiAddress.Name = "uiAddress";
            this.uiAddress.Padding = new System.Windows.Forms.Padding(5);
            this.uiAddress.ShowText = false;
            this.uiAddress.Size = new System.Drawing.Size(150, 47);
            this.uiAddress.TabIndex = 26;
            this.uiAddress.Text = "DB1.DBD4";
            this.uiAddress.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.uiAddress.Watermark = "";
            // 
            // uiSwitch
            // 
            this.uiSwitch.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiSwitch.Location = new System.Drawing.Point(527, 79);
            this.uiSwitch.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiSwitch.Name = "uiSwitch";
            this.uiSwitch.Size = new System.Drawing.Size(118, 47);
            this.uiSwitch.TabIndex = 25;
            this.uiSwitch.Text = "uiSwitch1";
            this.uiSwitch.ValueChanged += new Sunny.UI.UISwitch.OnValueChanged(this.uiSwitch_ValueChanged);
            // 
            // uiRack
            // 
            this.uiRack.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.uiRack.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiRack.Location = new System.Drawing.Point(175, 79);
            this.uiRack.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiRack.MinimumSize = new System.Drawing.Size(1, 16);
            this.uiRack.Name = "uiRack";
            this.uiRack.Padding = new System.Windows.Forms.Padding(5);
            this.uiRack.ShowText = false;
            this.uiRack.Size = new System.Drawing.Size(69, 47);
            this.uiRack.TabIndex = 23;
            this.uiRack.Text = "0";
            this.uiRack.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.uiRack.Watermark = "";
            // 
            // uiLabel4
            // 
            this.uiLabel4.BackColor = System.Drawing.Color.Transparent;
            this.uiLabel4.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel4.Location = new System.Drawing.Point(270, 83);
            this.uiLabel4.Name = "uiLabel4";
            this.uiLabel4.Size = new System.Drawing.Size(160, 43);
            this.uiLabel4.TabIndex = 24;
            this.uiLabel4.Text = "西门子槽号：";
            // 
            // uiLabel5
            // 
            this.uiLabel5.BackColor = System.Drawing.Color.Transparent;
            this.uiLabel5.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel5.Location = new System.Drawing.Point(21, 83);
            this.uiLabel5.Name = "uiLabel5";
            this.uiLabel5.Size = new System.Drawing.Size(166, 38);
            this.uiLabel5.TabIndex = 23;
            this.uiLabel5.Text = "西门子机号：";
            // 
            // uiSlot
            // 
            this.uiSlot.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.uiSlot.DoubleValue = 1D;
            this.uiSlot.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiSlot.IntValue = 1;
            this.uiSlot.Location = new System.Drawing.Point(437, 79);
            this.uiSlot.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiSlot.MinimumSize = new System.Drawing.Size(1, 16);
            this.uiSlot.Name = "uiSlot";
            this.uiSlot.Padding = new System.Windows.Forms.Padding(5);
            this.uiSlot.ShowText = false;
            this.uiSlot.Size = new System.Drawing.Size(69, 47);
            this.uiSlot.TabIndex = 22;
            this.uiSlot.Text = "1";
            this.uiSlot.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.uiSlot.Watermark = "";
            // 
            // formsPlot1
            // 
            this.formsPlot1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.formsPlot1.Location = new System.Drawing.Point(0, 201);
            this.formsPlot1.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.formsPlot1.Name = "formsPlot1";
            this.formsPlot1.Size = new System.Drawing.Size(1059, 603);
            this.formsPlot1.TabIndex = 20;
            // 
            // uiS7StateLight
            // 
            this.uiS7StateLight.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiS7StateLight.Location = new System.Drawing.Point(724, 10);
            this.uiS7StateLight.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiS7StateLight.Name = "uiS7StateLight";
            this.uiS7StateLight.Radius = 47;
            this.uiS7StateLight.Size = new System.Drawing.Size(48, 47);
            this.uiS7StateLight.State = Sunny.UI.UILightState.Off;
            this.uiS7StateLight.TabIndex = 18;
            this.uiS7StateLight.Text = "uiLight1";
            // 
            // btnMock
            // 
            this.btnMock.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMock.Font = new System.Drawing.Font("微软雅黑", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnMock.Location = new System.Drawing.Point(27, 147);
            this.btnMock.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnMock.Name = "btnMock";
            this.btnMock.Size = new System.Drawing.Size(131, 47);
            this.btnMock.TabIndex = 17;
            this.btnMock.Text = "模拟数据";
            this.btnMock.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnMock.Click += new System.EventHandler(this.btnMock_Click);
            // 
            // btnCollectData
            // 
            this.btnCollectData.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCollectData.Font = new System.Drawing.Font("微软雅黑", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnCollectData.Location = new System.Drawing.Point(175, 147);
            this.btnCollectData.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnCollectData.Name = "btnCollectData";
            this.btnCollectData.Size = new System.Drawing.Size(131, 47);
            this.btnCollectData.TabIndex = 16;
            this.btnCollectData.Text = "采集数据";
            this.btnCollectData.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnCollectData.Click += new System.EventHandler(this.btnCollectData_Click);
            // 
            // uiLabel2
            // 
            this.uiLabel2.BackColor = System.Drawing.Color.Transparent;
            this.uiLabel2.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel2.Location = new System.Drawing.Point(460, 17);
            this.uiLabel2.Name = "uiLabel2";
            this.uiLabel2.Size = new System.Drawing.Size(160, 43);
            this.uiLabel2.TabIndex = 14;
            this.uiLabel2.Text = "西门子端口：";
            // 
            // ui_temperature
            // 
            this.ui_temperature.BackColor = System.Drawing.Color.Black;
            this.ui_temperature.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ui_temperature.ForeColor = System.Drawing.Color.Lime;
            this.ui_temperature.Location = new System.Drawing.Point(829, 10);
            this.ui_temperature.MinimumSize = new System.Drawing.Size(1, 1);
            this.ui_temperature.Name = "ui_temperature";
            this.ui_temperature.Size = new System.Drawing.Size(213, 65);
            this.ui_temperature.TabIndex = 13;
            this.ui_temperature.Text = "uiDigitalLabel1";
            // 
            // uiLabel1
            // 
            this.uiLabel1.BackColor = System.Drawing.Color.Transparent;
            this.uiLabel1.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel1.Location = new System.Drawing.Point(21, 17);
            this.uiLabel1.Name = "uiLabel1";
            this.uiLabel1.Size = new System.Drawing.Size(196, 38);
            this.uiLabel1.TabIndex = 12;
            this.uiLabel1.Text = "西门子IP地址：";
            // 
            // uiPort
            // 
            this.uiPort.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.uiPort.DoubleValue = 102D;
            this.uiPort.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiPort.IntValue = 102;
            this.uiPort.Location = new System.Drawing.Point(622, 10);
            this.uiPort.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiPort.MinimumSize = new System.Drawing.Size(1, 16);
            this.uiPort.Name = "uiPort";
            this.uiPort.Padding = new System.Windows.Forms.Padding(5);
            this.uiPort.ShowText = false;
            this.uiPort.Size = new System.Drawing.Size(69, 47);
            this.uiPort.TabIndex = 11;
            this.uiPort.Text = "102";
            this.uiPort.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.uiPort.Watermark = "";
            // 
            // uiIp
            // 
            this.uiIp.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.uiIp.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiIp.Location = new System.Drawing.Point(217, 10);
            this.uiIp.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiIp.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiIp.Name = "uiIp";
            this.uiIp.Padding = new System.Windows.Forms.Padding(1);
            this.uiIp.ShowText = false;
            this.uiIp.Size = new System.Drawing.Size(227, 47);
            this.uiIp.TabIndex = 10;
            this.uiIp.Text = "127.0.0.1";
            this.uiIp.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.uiIp.Value = ((System.Net.IPAddress)(resources.GetObject("uiIp.Value")));
            // 
            // uiCheckBoxRoll
            // 
            this.uiCheckBoxRoll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.uiCheckBoxRoll.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiCheckBoxRoll.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiCheckBoxRoll.Location = new System.Drawing.Point(312, 154);
            this.uiCheckBoxRoll.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiCheckBoxRoll.Name = "uiCheckBoxRoll";
            this.uiCheckBoxRoll.Size = new System.Drawing.Size(141, 35);
            this.uiCheckBoxRoll.TabIndex = 29;
            this.uiCheckBoxRoll.Text = "滚动显示";
            this.uiCheckBoxRoll.CheckedChanged += new System.EventHandler(this.uiCheckBoxRoll_CheckedChanged);
            // 
            // S7NetPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Name = "S7NetPage";
            this.Size = new System.Drawing.Size(1059, 804);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private Sunny.UI.UILabel uiLabel2;
        private Sunny.UI.UIDigitalLabel ui_temperature;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UITextBox uiPort;
        private Sunny.UI.UIIPTextBox uiIp;
        private Sunny.UI.UIButton btnMock;
        private Sunny.UI.UIButton btnCollectData;
        private Sunny.UI.UILight uiS7StateLight;
        private ScottPlot.FormsPlot formsPlot1;
        private Sunny.UI.UITextBox uiRack;
        private Sunny.UI.UILabel uiLabel4;
        private Sunny.UI.UILabel uiLabel5;
        private Sunny.UI.UITextBox uiSlot;
        private Sunny.UI.UISwitch uiSwitch;
        private Sunny.UI.UILabel lblAddress;
        private Sunny.UI.UITextBox uiAddress;
        private Sunny.UI.UIRichTextBox uiS7NetInfo;
        private Sunny.UI.UICheckBox uiCheckBoxRoll;
    }
}
