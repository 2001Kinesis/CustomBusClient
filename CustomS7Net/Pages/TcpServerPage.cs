using CustomS7Net.Connection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CustomS7Net.Pages
{
    public partial class TcpServerPage : UserControl
    {

        private MyTcpServer _myTcpServer;

        public TcpServerPage()
        {
            InitializeComponent();
        }

        private async void btnConnect_Click(object sender, EventArgs e)
        {

            if (btnConnect.Text == "启动服务器")
            {
                if (string.IsNullOrWhiteSpace(uiIp.Text))
                {
                    MessageBox.Show("请输入服务端IP！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!int.TryParse(uiPort.Text, out int port) || port < 1 || port > 65535)
                {
                    MessageBox.Show("请输入有效的端口号（1-65535）！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _myTcpServer?.DisposeResource();
                tBoxInfo.AppendText($"[{DateTime.Now:HH:mm:ss.fff}] [信息] 正在连接...{Environment.NewLine}");
                _myTcpServer = new MyTcpServer();
                _myTcpServer.ResultCallback += TcpMsgCallback;

                bool result = await _myTcpServer.tcpServerConnectAsync(uiIp.Text, int.Parse(uiPort.Text));
                if (result)
                    btnConnect.Text = "关闭服务器";
            }
            else if (btnConnect.Text == "关闭服务器")
            {
                _myTcpServer.DisposeResource();
                btnConnect.Text = "启动服务器";
                tBoxInfo.AppendText($"[{DateTime.Now:HH:mm:ss.fff}] [信息] 已主动断开TCP连接{Environment.NewLine}");
                tBoxInfo.ScrollToCaret();   // 日志滚动到最新
            }

        }

        private void TcpMsgCallback(bool isSuccess, string msg)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() =>
                {
                    TcpMsgCallback(isSuccess, msg);

                }));
                return;
            }

            string logMsg = $"[{DateTime.Now:HH:mm:ss.fff}] " + (isSuccess ? "[成功] " : "[失败] ") + msg;

            tBoxInfo.SelectionColor = isSuccess ? Color.Green : Color.Red;
            tBoxInfo.AppendText(logMsg + Environment.NewLine);
            tBoxInfo.SelectionColor = tBoxInfo.ForeColor; // 还原默认颜色

            tBoxInfo.ScrollToCaret();
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            string sendContent = tBoxSend.Text.Trim();

            if (string.IsNullOrEmpty(sendContent))
            {
                MessageBox.Show("请输入内容！");
                return;
            }
            if (_myTcpServer == null)
            {
                MessageBox.Show("请先点击【启动】连接服务端！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _myTcpServer.SendMessage(sendContent);
            tBoxSend.Clear();
        }
    }
}
