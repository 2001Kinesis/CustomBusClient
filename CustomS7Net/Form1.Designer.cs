namespace CustomS7Net
{
    partial class Form1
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

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.panelMenu = new System.Windows.Forms.FlowLayoutPanel();
            this.panelAllContent = new System.Windows.Forms.Panel();
            this.menuTcpClient = new CustomS7Net.UserController.MenuUc();
            this.menuTcpServer = new CustomS7Net.UserController.MenuUc();
            this.S7NetMenu = new CustomS7Net.UserController.MenuUc();
            this.ModbusMenu = new CustomS7Net.UserController.MenuUc();
            this.panelMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelMenu
            // 
            this.panelMenu.Controls.Add(this.menuTcpClient);
            this.panelMenu.Controls.Add(this.menuTcpServer);
            this.panelMenu.Controls.Add(this.S7NetMenu);
            this.panelMenu.Controls.Add(this.ModbusMenu);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Margin = new System.Windows.Forms.Padding(0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(300, 804);
            this.panelMenu.TabIndex = 0;
            // 
            // panelAllContent
            // 
            this.panelAllContent.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.panelAllContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelAllContent.Location = new System.Drawing.Point(300, 0);
            this.panelAllContent.Margin = new System.Windows.Forms.Padding(4);
            this.panelAllContent.Name = "panelAllContent";
            this.panelAllContent.Size = new System.Drawing.Size(1059, 804);
            this.panelAllContent.TabIndex = 1;
            // 
            // menuTcpClient
            // 
            this.menuTcpClient.BackColor = System.Drawing.Color.White;
            this.menuTcpClient.BaseMenuColor = System.Drawing.Color.White;
            this.menuTcpClient.EnterMenuColor = System.Drawing.Color.AliceBlue;
            this.menuTcpClient.Location = new System.Drawing.Point(0, 0);
            this.menuTcpClient.Margin = new System.Windows.Forms.Padding(0);
            this.menuTcpClient.MenuImage = global::CustomS7Net.Properties.Resources.TCPClient;
            this.menuTcpClient.MenuText = "TcpClient";
            this.menuTcpClient.Name = "menuTcpClient";
            this.menuTcpClient.Size = new System.Drawing.Size(300, 62);
            this.menuTcpClient.TabIndex = 0;
            this.menuTcpClient.MenuUcClick += new System.EventHandler(this.menuTcpClient_MenuUcClick);
            // 
            // menuTcpServer
            // 
            this.menuTcpServer.BackColor = System.Drawing.Color.White;
            this.menuTcpServer.BaseMenuColor = System.Drawing.Color.White;
            this.menuTcpServer.EnterMenuColor = System.Drawing.Color.AliceBlue;
            this.menuTcpServer.Location = new System.Drawing.Point(0, 62);
            this.menuTcpServer.Margin = new System.Windows.Forms.Padding(0);
            this.menuTcpServer.MenuImage = global::CustomS7Net.Properties.Resources.TCPS_server;
            this.menuTcpServer.MenuText = "TcpServer";
            this.menuTcpServer.Name = "menuTcpServer";
            this.menuTcpServer.Size = new System.Drawing.Size(300, 62);
            this.menuTcpServer.TabIndex = 1;
            this.menuTcpServer.MenuUcClick += new System.EventHandler(this.menuTcpServer_Click);
            // 
            // S7NetMenu
            // 
            this.S7NetMenu.BackColor = System.Drawing.Color.White;
            this.S7NetMenu.BaseMenuColor = System.Drawing.Color.White;
            this.S7NetMenu.EnterMenuColor = System.Drawing.Color.AliceBlue;
            this.S7NetMenu.Location = new System.Drawing.Point(0, 124);
            this.S7NetMenu.Margin = new System.Windows.Forms.Padding(0);
            this.S7NetMenu.MenuImage = global::CustomS7Net.Properties.Resources.西门子;
            this.S7NetMenu.MenuText = "S7Net";
            this.S7NetMenu.Name = "S7NetMenu";
            this.S7NetMenu.Size = new System.Drawing.Size(300, 62);
            this.S7NetMenu.TabIndex = 2;
            this.S7NetMenu.MenuUcClick += new System.EventHandler(this.S7NetMenu_MenuUcClick);
            // 
            // ModbusMenu
            // 
            this.ModbusMenu.BackColor = System.Drawing.Color.White;
            this.ModbusMenu.BaseMenuColor = System.Drawing.Color.White;
            this.ModbusMenu.EnterMenuColor = System.Drawing.Color.AliceBlue;
            this.ModbusMenu.Location = new System.Drawing.Point(0, 186);
            this.ModbusMenu.Margin = new System.Windows.Forms.Padding(0);
            this.ModbusMenu.MenuImage = global::CustomS7Net.Properties.Resources.MODBUS;
            this.ModbusMenu.MenuText = "Modbus";
            this.ModbusMenu.Name = "ModbusMenu";
            this.ModbusMenu.Size = new System.Drawing.Size(300, 62);
            this.ModbusMenu.TabIndex = 3;
            this.ModbusMenu.MenuUcClick += new System.EventHandler(this.ModbusMenu_MenuUcClick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1359, 804);
            this.Controls.Add(this.panelAllContent);
            this.Controls.Add(this.panelMenu);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(1381, 860);
            this.MinimumSize = new System.Drawing.Size(1381, 860);
            this.Name = "Form1";
            this.Text = "Tcp/S7协议连接";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form1_FormClosed);
            this.panelMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel panelMenu;
        private UserController.MenuUc menuTcpClient;
        private System.Windows.Forms.Panel panelAllContent;
        private UserController.MenuUc menuTcpServer;
        private UserController.MenuUc S7NetMenu;
        private UserController.MenuUc ModbusMenu;
    }
}

