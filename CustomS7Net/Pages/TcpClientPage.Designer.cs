namespace CustomS7Net.Pages
{
    partial class TcpClientPage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TcpClientPage));
            this.panel1 = new System.Windows.Forms.Panel();
            this.uiIpText = new Sunny.UI.UIIPTextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.uiPort = new Sunny.UI.UITextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnStart = new System.Windows.Forms.Button();
            this.tBoxSend = new Sunny.UI.UIRichTextBox();
            this.btnSend = new Sunny.UI.UIButton();
            this.connectedInfo = new System.Windows.Forms.RichTextBox();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.panel1.Controls.Add(this.uiIpText);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.connectedInfo);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1059, 804);
            this.panel1.TabIndex = 0;
            // 
            // uiIpText
            // 
            this.uiIpText.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.uiIpText.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiIpText.Location = new System.Drawing.Point(0, 654);
            this.uiIpText.Margin = new System.Windows.Forms.Padding(0);
            this.uiIpText.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiIpText.Name = "uiIpText";
            this.uiIpText.Padding = new System.Windows.Forms.Padding(1);
            this.uiIpText.ShowText = false;
            this.uiIpText.Size = new System.Drawing.Size(201, 52);
            this.uiIpText.TabIndex = 5;
            this.uiIpText.Text = "127.0.0.1";
            this.uiIpText.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.uiIpText.Value = ((System.Net.IPAddress)(resources.GetObject("uiIpText.Value")));
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.uiPort);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.btnStart);
            this.panel2.Controls.Add(this.tBoxSend);
            this.panel2.Controls.Add(this.btnSend);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 654);
            this.panel2.Margin = new System.Windows.Forms.Padding(0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1059, 150);
            this.panel2.TabIndex = 1;
            // 
            // uiPort
            // 
            this.uiPort.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.uiPort.DoubleValue = 9995D;
            this.uiPort.Font = new System.Drawing.Font("宋体", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiPort.IntValue = 9995;
            this.uiPort.Location = new System.Drawing.Point(81, 67);
            this.uiPort.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiPort.MinimumSize = new System.Drawing.Size(1, 16);
            this.uiPort.Name = "uiPort";
            this.uiPort.Padding = new System.Windows.Forms.Padding(5);
            this.uiPort.RectColor = System.Drawing.Color.White;
            this.uiPort.ShowText = false;
            this.uiPort.Size = new System.Drawing.Size(100, 33);
            this.uiPort.TabIndex = 8;
            this.uiPort.Text = "9995";
            this.uiPort.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.uiPort.Watermark = "";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.Location = new System.Drawing.Point(3, 67);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 28);
            this.label1.TabIndex = 7;
            this.label1.Text = "端口：";
            // 
            // btnStart
            // 
            this.btnStart.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnStart.Location = new System.Drawing.Point(0, 104);
            this.btnStart.Margin = new System.Windows.Forms.Padding(0);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(201, 46);
            this.btnStart.TabIndex = 6;
            this.btnStart.Text = "启动客户端";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // tBoxSend
            // 
            this.tBoxSend.FillColor = System.Drawing.Color.White;
            this.tBoxSend.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.tBoxSend.Location = new System.Drawing.Point(205, 0);
            this.tBoxSend.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tBoxSend.MinimumSize = new System.Drawing.Size(1, 1);
            this.tBoxSend.Name = "tBoxSend";
            this.tBoxSend.Padding = new System.Windows.Forms.Padding(2);
            this.tBoxSend.RectColor = System.Drawing.Color.Transparent;
            this.tBoxSend.ShowText = false;
            this.tBoxSend.Size = new System.Drawing.Size(704, 150);
            this.tBoxSend.TabIndex = 5;
            this.tBoxSend.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnSend
            // 
            this.btnSend.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSend.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnSend.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnSend.Location = new System.Drawing.Point(909, 0);
            this.btnSend.Margin = new System.Windows.Forms.Padding(4);
            this.btnSend.MinimumSize = new System.Drawing.Size(2, 2);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(150, 150);
            this.btnSend.TabIndex = 4;
            this.btnSend.Text = "发送";
            this.btnSend.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            // 
            // connectedInfo
            // 
            this.connectedInfo.BackColor = System.Drawing.SystemColors.Info;
            this.connectedInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.connectedInfo.Location = new System.Drawing.Point(0, 0);
            this.connectedInfo.Margin = new System.Windows.Forms.Padding(0);
            this.connectedInfo.Name = "connectedInfo";
            this.connectedInfo.ReadOnly = true;
            this.connectedInfo.Size = new System.Drawing.Size(1059, 654);
            this.connectedInfo.TabIndex = 0;
            this.connectedInfo.TabStop = false;
            this.connectedInfo.Text = "";
            // 
            // TcpClientPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Name = "TcpClientPage";
            this.Size = new System.Drawing.Size(1059, 804);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.RichTextBox connectedInfo;
        private System.Windows.Forms.Panel panel2;
        private Sunny.UI.UIButton btnSend;
        private Sunny.UI.UIIPTextBox uiIpText;
        private Sunny.UI.UIRichTextBox tBoxSend;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Label label1;
        private Sunny.UI.UITextBox uiPort;
    }
}
