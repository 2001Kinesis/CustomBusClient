using CustomS7Net.Connection;
using Sunny.UI;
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
    public partial class TcpClientPage : UserControl
    {
        public TcpClientPage()
        {
            InitializeComponent();
        }

        private MyTcpClient _myTcpClient;

        private async void btnStart_Click(object sender, EventArgs e)
        {
            if (btnStart.Text == "启动客户端")
            {
                if (string.IsNullOrWhiteSpace(uiIpText.Text))
                {
                    MessageBox.Show("请输入服务端IP！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!int.TryParse(uiPort.Text, out int port) || port < 1 || port > 65535)
                {
                    MessageBox.Show("请输入有效的端口号（1-65535）！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                // 2. 初始化全局TCP对象（先释放旧的，避免重复连接）
                _myTcpClient?.DisposeResource();
                _myTcpClient = new MyTcpClient();
                // 3. 绑定回调委托：TCP的所有消息都会传到TcpMsgCallback方法中
                _myTcpClient.OnResultCallback += TcpMsgCallback;

                // 4. 调用连接+发送方法
                bool connectResult = await _myTcpClient.ConnectAndSendAsync(uiIpText.Text, port);

                if (connectResult == true)
                {
                    btnStart.Text = "关闭客户端";
                }
            }
            else if (btnStart.Text == "关闭客户端")
            {
                _myTcpClient.DisposeResource();
                btnStart.Text = "启动客户端"; // 2. 按钮文字还原为启动（核心，否则一直显示关闭）
                // 3. 日志框打印主动断开提示，和TCP回调日志格式保持一致
                connectedInfo.AppendText($"[{DateTime.Now:HH:mm:ss.fff}] [信息] 已主动断开TCP连接{Environment.NewLine}");
                connectedInfo.ScrollToCaret();   // 日志滚动到最新
            }
        }

        private void TcpMsgCallback(bool isSuccess, string msg)
        {
            // 关键：WinForm跨线程更新UI，必须用Invoke切回UI线程，否则报错
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => TcpMsgCallback(isSuccess, msg)));
                return;
            }

            // 到这里就是UI线程了，可以安全操作RichTextBox
            // 1. 拼接日志：时间 + 成功/失败标识 + 消息（可选，让日志更清晰）
            string logMsg = $"[{DateTime.Now:HH:mm:ss.fff}] " + (isSuccess ? "[成功] " : "[失败] ") + msg;

            // 修复点2：给日志加颜色区分，且追加后还原默认颜色（避免后续日志继承颜色）
            connectedInfo.SelectionColor = isSuccess ? Color.Green : Color.Red;
            connectedInfo.AppendText(logMsg + Environment.NewLine);
            connectedInfo.SelectionColor = connectedInfo.ForeColor; // 还原默认颜色

            connectedInfo.ScrollToCaret();
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            // 1. 获取文本框内容，去除首尾空格（避免用户只输入空格）
            string sendContent = tBoxSend.Text.Trim();

            // 2. 空值校验：提示用户输入内容
            if (string.IsNullOrWhiteSpace(sendContent))
            {
                MessageBox.Show("请输入要发送的内容！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tBoxSend.Focus(); // 光标聚焦到文本框，方便用户输入
                return;
            }

            // 3. 校验：TCP客户端对象是否初始化（是否点击过启动）
            if (_myTcpClient == null)
            {
                MessageBox.Show("请先点击【启动】连接服务端！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 4. 核心：调用MyTcpClient的发送方法，传递文本框内容
            _myTcpClient.SendData(sendContent);
            tBoxSend.Clear();
        }
    }
}
