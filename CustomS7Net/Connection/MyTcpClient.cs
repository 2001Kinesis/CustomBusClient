using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace CustomS7Net.Connection
{
    /// <summary>
    /// 此方法整合发送消息、连接服务端的类
    /// </summary>
    internal class MyTcpClient
    {
        private TcpClient _tcpClient;
        private NetworkStream _networkStream;

        // 定义【回调委托】：用来把收到的服务端数据/异常信息传递给Form1（新手理解：跨类传值的简单方式）
        // 委托参数：bool=是否成功，string=消息内容（连接结果/发送结果/收到的数据）
        public Action<bool, string> OnResultCallback;

        public MyTcpClient()
        {
            _tcpClient = new TcpClient();
        }

        // 核心方法：连接服务端+发送初始数据（"我是客户端"），【返回bool表示是否成功】，消息通过回调传递
        // 新手重点：这是同步方法，简单易理解，WinForm中调用时用少量异步即可避免卡界面
        public async Task<bool> ConnectAndSendAsync(string ip, int port)
        {
            string sendMsg = "我是客户端";

                try
                {
                    // 1. 解析IP+连接服务端
                    await _tcpClient.ConnectAsync(IPAddress.Parse(ip), port);
                    // 2. 获取网络流（读写数据的通道）
                    _networkStream = _tcpClient.GetStream();
                    // 3. 把要发送的字符串转成字节数组（UTF8编码）
                    byte[] sendData = Encoding.UTF8.GetBytes(sendMsg);
                    // 4. 发送数据
                    if (_networkStream.CanWrite)
                    {
                        _networkStream.Write(sendData, 0, sendData.Length);
                    }

                    // 连接+发送成功：通过回调传递成功消息
                    OnResultCallback?.Invoke(true, $"连接服务端[{ip}:{port}]成功，已发送：{sendMsg}");

                    // 5. 开启后台任务持续接收服务端数据（单独抽成方法，代码更清晰）
                    StartReceiveData();

                    return true; // 返回成功
                }
                catch (Exception ex)
                {
                    // 失败：释放资源+通过回调传递异常信息
                    DisposeResource();
                    OnResultCallback?.Invoke(false, $"连接/发送失败：{ex.Message}（IP：{ip}，端口：{port}）");
                    return false; // 返回失败
                }
        }

        public void SendData(string sendContent)
        {
            // 1. 校验：是否已连接服务端
            if (_tcpClient == null || !_tcpClient.Connected)
            {
                OnResultCallback?.Invoke(false, "发送失败：未连接服务端，请先点击【启动】连接！");
                return;
            }
            // 2. 校验：网络流是否可用
            if (_networkStream == null || !_networkStream.CanWrite)
            {
                OnResultCallback?.Invoke(false, "发送失败：网络流不可写，连接可能已断开！");
                DisposeResource(); // 流异常直接释放资源
                return;
            }
            // 3. 校验：发送内容是否为空（上层也校验，这里做双重保障）
            if (string.IsNullOrWhiteSpace(sendContent))
            {
                OnResultCallback?.Invoke(false, "发送失败：发送内容不能为空！");
                return;
            }

            try
            {
                // 4. 字符串转字节数组（和接收端编码保持一致，这里用UTF8）
                byte[] sendData = Encoding.UTF8.GetBytes(sendContent);
                // 5. 发送数据到服务端
                _networkStream.Write(sendData, 0, sendData.Length);
                // 6. 发送成功，通过回调返回日志
                OnResultCallback?.Invoke(true, $"已发送数据到服务端：{sendContent}");
            }
            catch (Exception ex)
            {
                // 发送异常，释放资源+返回错误日志
                DisposeResource();
                OnResultCallback?.Invoke(false, $"发送数据失败：{ex.Message}");
            }
        }

        private void StartReceiveData()
        {
            Task.Run(() =>
            {
                try
                {
                    // 循环接收，直到流不能读/连接断开
                    while (_networkStream != null && _networkStream.CanRead)
                    {
                        byte[] buffer = new byte[1024 * 4]; // 缓冲区设4K足够，不用1M（节省内存）
                        int readLen = _networkStream.Read(buffer, 0, buffer.Length);

                        // readLen=0 表示服务端主动断开连接
                        if (readLen == 0)
                        {
                            OnResultCallback?.Invoke(false, "服务端已主动断开连接！");
                            break;
                        }

                        // 把接收到的字节数组转成字符串
                        string receiveMsg = Encoding.UTF8.GetString(buffer, 0, readLen);
                        // 通过回调把收到的数据传递给Form1
                        OnResultCallback?.Invoke(true, $"收到服务端数据：{receiveMsg}");
                    }
                }
                catch (Exception ex)
                {
                    // 接收数据异常（比如连接突然断开）
                    OnResultCallback?.Invoke(false, $"接收数据异常：{ex.Message}");
                }
                finally
                {
                    // 接收循环结束，释放资源
                    DisposeResource();
                }
            });
        }

        // 封装资源释放方法（避免重复代码，新手养成封装习惯）
        public void DisposeResource()
        {
            try
            {
                _networkStream?.Close();
                _networkStream?.Dispose();
                _tcpClient?.Close();
                _tcpClient?.Dispose();
            }
            catch { } // 释放资源的异常不用处理，避免二次报错
        }
    }
}

