using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace CustomS7Net.Connection
{
    public class MyTcpServer
    {
        private TcpClient _tcpClient;
        private TcpListener _tcpListener;
        private NetworkStream _networkStream;

        public Action<bool, string> ResultCallback;

        public MyTcpServer()
        {
            _tcpClient = new TcpClient();
        }

        public async Task<bool> tcpServerConnectAsync(string ip, int port)
        {
            string sendMsg = "我是服务端";
            try
            {
                _tcpListener = new TcpListener(IPAddress.Parse(ip), port);

                _tcpListener.Start();

                _tcpClient = await _tcpListener.AcceptTcpClientAsync();
                _networkStream = _tcpClient.GetStream();

                byte[] sendData = Encoding.UTF8.GetBytes(sendMsg);
                if (_networkStream.CanWrite)
                {
                    await _networkStream.WriteAsync(sendData, 0, sendData.Length);
                    ResultCallback.Invoke(true, $"向客户端发送：{sendMsg}");
                }

                //_ =是 C# 里的 “丢弃变量” 语法
                _ = Task.Run(async () =>
                {
                    while (_networkStream != null && _networkStream.CanRead)
                    {
                        byte[] buffer = new byte[1024 * 4];
                        int readLen = await _networkStream.ReadAsync(buffer, 0, buffer.Length);

                        if (readLen == 0)
                        {
                            ResultCallback(false, "断开连接！");
                            break;
                        }

                        string recevie = Encoding.UTF8.GetString(buffer);
                        ResultCallback.Invoke(true, $"客户端消息：{recevie}");
                    }
                });
                return true;
            }
            catch (Exception ex)
            {
                DisposeResource();
                StopResource();
                ResultCallback.Invoke(false, $"连接/发送失败：{ex.Message}（IP：{ip}，端口：{port}）");
                return false;
            }

        }

        public void SendMessage(string msg)
        {
            if (_tcpClient == null || !_tcpClient.Connected)
            {
                ResultCallback?.Invoke(false, "发送失败：未连接服务端，请先点击【启动】连接！");
                return;
            }
            // 2. 校验：网络流是否可用
            if (_networkStream == null || !_networkStream.CanWrite)
            {
                ResultCallback?.Invoke(false, "发送失败：网络流不可写，连接可能已断开！");
                DisposeResource(); // 流异常直接释放资源
                StopResource();
                return;
            }
            // 3. 校验：发送内容是否为空（上层也校验，这里做双重保障）
            if (string.IsNullOrWhiteSpace(msg))
            {
                ResultCallback?.Invoke(false, "发送失败：发送内容不能为空！");
                return;
            }

            try
            {
                byte[] sendData = Encoding.UTF8.GetBytes(msg);
                _networkStream.Write(sendData, 0, sendData.Length);
                ResultCallback?.Invoke(true, $"已发送数据到客户端：{msg}");
            }
            catch (Exception ex)
            {
                DisposeResource();
                StopResource();
                ResultCallback?.Invoke(false, $"发送数据失败：{ex.Message}");
            }

        }


        public void DisposeResource()
        {
            try
            {
                _networkStream?.Close();
                _networkStream?.Dispose();
                _tcpClient?.Close();
                _tcpClient?.Dispose();
                _tcpListener.Stop();
            }
            catch { }
        }

        public void StopResource()
        {
            try
            {
                _tcpListener.Stop();
            }
            catch { }
        }
    }
}
