using CustomS7Net.Connection;
using CustomS7Net.Pages;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CustomS7Net
{
    public partial class Form1 : Form
    {
        private MyTcpClient _myTcpClient;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            // 窗体关闭，释放TCP资源
            _myTcpClient?.DisposeResource();
        }

        private void menuTcpServer_Click(object sender, EventArgs e)
        {
            TcpServerPage tcpServerPage = new TcpServerPage();

            panelAllContent.Controls.Clear();
            tcpServerPage.Dock = DockStyle.Fill;
            panelAllContent.Controls.Add(tcpServerPage);

            _myTcpClient?.DisposeResource();
        }

        private void menuTcpClient_MenuUcClick(object sender, EventArgs e)
        {
            TcpClientPage tcpClientPage = new TcpClientPage();

            panelAllContent.Controls.Clear();
            tcpClientPage.Dock = DockStyle.Fill;
            panelAllContent.Controls.Add(tcpClientPage);

            _myTcpClient?.DisposeResource();
        }

        private void S7NetMenu_MenuUcClick(object sender, EventArgs e)
        {
            S7NetPage s7NetPage = new S7NetPage();

            panelAllContent.Controls.Clear();
            s7NetPage.Dock = DockStyle.Fill;
            panelAllContent.Controls.Add(s7NetPage);

        }

        private void ModbusMenu_MenuUcClick(object sender, EventArgs e)
        {
            ModbusPage modbusPage = new ModbusPage();

            panelAllContent.Controls.Clear();
            modbusPage.Dock = DockStyle.Fill;
            panelAllContent.Controls.Add(modbusPage);

        }
    }
}
