自己编写WinForm工业通讯项目，这里记录一些关键的业务代码

起手思路：首先我想初步实现TcpClient功能，结合之前学的知识使用Socket来实现连接



# 1.Tcp客户端连接

首先先确立TCP客户端连接需要什么元素

- 前台页面（包含左菜单、聊天框、客户端启动开关、发送按钮、消息窗口）
- 业务代码
  - 连接
    - 先清除，再连接
    - 连接后注意释放
  - 发送
  - 关闭连接

最开始的构思是将业务代码从Form1中分离出来，然后返回一个值，Form1有文本框，专门打印Tcp连接的信息

但是难题就在这儿，基础薄弱，**要怎么样才能让连接类的消息返回给Form1的文本框呢？**

所以，AI引出了**回调函数**，同时声明全局变量以便储存数据（C#的释放机制应该也不需要多说了）

```csharp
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
```

接下来是Form1的代码：

```csharp
private MyTcpClient _myTcpClient;

private async void btnStart_Click(object sender, EventArgs e)
{
    if (btnStart.Text == "启动")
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
        _myTcpClient.OnResultCallback += TcpMsgCallback; //注意顺序

        // 4. 调用连接+发送方法
        bool connectResult = await _myTcpClient.ConnectAndSendAsync(uiIpText.Text, port);

        if (connectResult == true)
        {
            btnStart.Text = "关闭";
        }
    }
    else if (btnStart.Text == "关闭")
    {
        _myTcpClient.DisposeResource();
        btnStart.Text = "启动"; // 2. 按钮文字还原为启动（核心，否则一直显示关闭）
        // 3. 日志框打印主动断开提示，和TCP回调日志格式保持一致
        connectedInfo.AppendText($"[{DateTime.Now:HH:mm:ss.fff}] [信息] 已主动断开TCP连接{Environment.NewLine}");
        connectedInfo.ScrollToCaret();   // 日志滚动到最新
    }
}

/// <summary>
/// TCP消息回调方法：所有连接/发送/接收消息都在这里处理，写入RichTextBox
/// </summary>
/// <param name="isSuccess">是否成功（连接/发送/接收）</param>
/// <param name="msg">具体消息内容</param>
private void TcpMsgCallback(bool isSuccess, string msg)
{
    // 关键：WinForm跨线程更新UI，必须用Invoke切回UI线程，否则报错
    if (this.InvokeRequired)
    {
        this.Invoke(new Action(() => TcpMsgCallback(isSuccess, msg)));
        return; //不要写错位置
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

private void Form1_FormClosed(object sender, FormClosedEventArgs e)
{
    // 窗体关闭，释放TCP资源
    _myTcpClient?.DisposeResource();
}

private void btnSend_Click(object sender, EventArgs e)
{
    // 1. 获取文本框内容，去除首尾空格（避免用户只输入空格）
    string sendContent = uiRichTextBox1.Text.Trim();

    // 2. 空值校验：提示用户输入内容
    if (string.IsNullOrWhiteSpace(sendContent))
    {
        MessageBox.Show("请输入要发送的内容！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        uiRichTextBox1.Focus(); // 光标聚焦到文本框，方便用户输入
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
    uiRichTextBox1.Clear();
}
```

给自己补充一个知识，Task.Run就意味着开了新任务，大部分情况会碰到跨线程UI调用，所以TcpMsgCallback时用到这个跨线程UI更新的代码，<font color="red">如果没有自信，只管写上就好了</font>，毕竟有**InvokeRequired**，然后注意return不要写错位置，因为不让工作线程执行UI代码



# 2.Tcp服务端启动

列举几个写代码遇到的问题：

1. ResultCallback没有对象实例：没写+=ResultCallback
2. tcpServerConnectAsync方法，如果没写Task.run，则会一直返回false，方法被`AcceptTcpClientAsync`和**无限接收循环**阻塞，**永远走不到`return true`这行**，只有异常时才会走`catch`返回`false`，原因如下：
   - `tcpServerConnectAsync`是**服务端监听逻辑**，但写法完全错了 —— 服务端的`AcceptTcpClientAsync`（等待客户端连接）、`while循环接收`都是**阻塞 / 持续运行的逻辑**，会把整个方法卡住在循环里，永远执行不到末尾的`return true`；只有出现异常时，才会进入`catch`返回`false`，这就是为什么一直返回`false`。
3. 对比客户端代码，新增了StopResource方法，这个是彻底停止`_tcpListener`的监听、释放占用的端口，因为重复点击启动按钮的话，不释放端口会提示<font color = "Red">端口被占用，只能用一次</font>等等信息

```csharp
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
```

页面代码（后面改进了，将页面分开）整体和之前的Form1（现在为TcpClientPage）差不多如下：

```csharp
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
```



# 3.S7协议连接，数据搭配图表

导入**ScottPlot.WinForms**和**HslCommunication**的nuget包，ScottPlot.WinForms的版本是<font color = "REd">4.1.74</font>

顺带一提，写到这儿已经神志不清了，所以大部分都由AI帮我改进代码了。

使用S7协议连接，注意在program.cs加上

```csharp
if (!HslCommunication.Authorization.SetAuthorizationCode("激活码"))
{
    Console.WriteLine("active failed");
    Console.ReadLine();
}
```

接下来，业务逻辑代码如下：

```csharp
internal class S7NetConnect
{
    //表格数据
    private SiemensS7Net _s7Net;
    private bool _state; // PLC连接状态
    private float _lastMockValue = 37.5f; // 模拟数据上一次值（保留你原有随机数逻辑）
    private CancellationTokenSource _innerCts; // 内部令牌源，避免外部管控失效
    private Task _innerMockTask; // 内部任务实例
    public bool IsMockRunning { get; private set; } // 对外暴露模拟运行状态
    private Random rand = new Random(); // 模拟数据随机数（仅模拟用）

    private string _address;

    public Action<bool, string> ResultCallback; // 日志回调
    public SiemensS7Net S7Net => _s7Net; // 暴露PLC实例（保留）

    public async Task<bool> S7Connect(string ip, byte rack, byte slot, string address)
    {
        try
        {
            _s7Net = new SiemensS7Net(SiemensPLCS.S1200, ip);
            _s7Net.Rack = rack;
            _s7Net.Slot = slot;
            _address = address;


            var operateResult = await _s7Net.ReadFloatAsync(address);

            if (operateResult.IsSuccess)
            {
                ResultCallback.Invoke(true, "PLC连接成功！");
                // ===== 新增：连接成功，置位_state为true =====
                _state = true;
                // ==========================================
            }
            else
            {
                ResultCallback.Invoke(false, "PLC连接失败！");
                _state = false;
                return false;
            }
            return true;
        }
        catch (Exception ex)
        {
            ResultCallback.Invoke(false, ex.Message);
            _state = false;
            return false;
        }
    }

    //模拟数据生成随机数
    private float GenerateBoundedRandomValue(float minValue, float maxValue, float maxChange)
    {
        // 确保参数有效
        if (minValue >= maxValue)
            return _lastMockValue;

        if (maxChange <= 0)
            maxChange = 1; // 默认最小变化量

        // 生成随机变化量（-maxChange 到 +maxChange）
        float randomChange = (float)(rand.NextDouble() * 2 * maxChange - maxChange);

        // 计算新值
        float newValue = _lastMockValue + randomChange;

        // 限制在指定范围内
        newValue = Math.Max(minValue, Math.Min(maxValue, newValue));

        // 更新上一次的值
        _lastMockValue = newValue;

        return newValue;
    }

    // 模拟数据写入PLC任务（外部传入取消令牌，无UI控件依赖）
    // 【修改前】public async Task MockDataTask(CancellationToken token)
    // 【修改后】移除外部token，用内部_innerCts.Token，方法改为内部私有
    private async Task MockDataTask()
    {
        // 【修改循环条件】用内部令牌，其余逻辑完全不变
        while (!_innerCts.Token.IsCancellationRequested)
        {
            // 👇 原有生成随机数、写入PLC、异常处理等代码，一行不动 👇
            try
            {
                float nextValue;
                if (_s7Net != null && _state)
                {
                    nextValue = GenerateBoundedRandomValue(0f, 5f, 1f);
                    var writeResult = await _s7Net.WriteAsync(_address, nextValue);
                    if (!writeResult.IsSuccess)
                    {
                        ResultCallback?.Invoke(false, $"模拟数据写入失败：{writeResult.Message}");
                    }
                }
                else
                {
                    ResultCallback?.Invoke(false, "PLC未连接，模拟数据写入暂停...");
                    await Task.Delay(1000, _innerCts.Token);
                    continue;
                }
                await Task.Delay(500, _innerCts.Token);
            }
            catch (OperationCanceledException)
            {
                ResultCallback?.Invoke(true, "模拟数据任务已停止");
                IsMockRunning = false; // 【新增】停止后更新状态
                return;
            }
            catch (Exception ex)
            {
                ResultCallback?.Invoke(false, $"模拟数据任务异常: {ex.Message}");
                await Task.Delay(1000, _innerCts.Token); // 【仅改这里】token换内部的
            }
        }
    }

    // 【新增】启动模拟任务（UI层调用）
    public void StartMock()
    {
        if (IsMockRunning) return; // 防止重复启动
        _innerCts = new CancellationTokenSource();
        IsMockRunning = true;
        _innerMockTask = MockDataTask(); // 调用内部无参的MockDataTask
    }

    // 【新增】停止模拟任务（UI层调用，核心：确保令牌取消+状态更新）
    public async void StopMock()
    {
        if (!IsMockRunning || _innerCts == null) return;
        // 立即取消令牌，终止循环
        _innerCts.Cancel();
        // 等待任务真正结束，避免后台残留
        if (_innerMockTask != null) await _innerMockTask;
        // 释放资源+更新状态
        _innerCts.Dispose();
        IsMockRunning = false;
        _innerCts = null;
        _innerMockTask = null;
    }
}
```

页面代码如下：

```csharp
public partial class S7NetPage : UserControl
{

    S7NetConnect _s7NetConnect = new S7NetConnect();

    // ScottPlot绘图核心对象（和你原有代码一致，必须保留）
    private VLine vline;
    private SignalPlot plotSignal; // 关键：保存Signal引用，用于更新绘图数据
    private int nextValueIndex = -1;
    // 绘图数据数组（移到Page层，和原有Form1一致，400个点）
    private double[] liveData = new double[400];
    // 采集使能标识（和原有Form1的_acqEnable一致）
    private bool _acqEnable = false;

    private CancellationTokenSource _ctsWrite = new CancellationTokenSource();
    private CancellationTokenSource _ctsDataCopy = new CancellationTokenSource();
    private CancellationTokenSource _ctsPlotRefresh = new CancellationTokenSource();
    private CancellationTokenSource _heartbeatCts = new CancellationTokenSource();
    // 新增：温度实时刷新专属令牌（解耦，不影响其他任务）
    private CancellationTokenSource _ctsTempRefresh = new CancellationTokenSource();
    private Task _taskWrite;

    public S7NetPage()
    {
        InitializeComponent();

        _s7NetConnect.ResultCallback += S7MsgCallback;
        InitPlots();
    }

    // 初始化ScottPlot（和你原有Form1的InitPlots一致，仅改控件名）
    private void InitPlots()
    {
        Array.Clear(liveData, 0, liveData.Length);
        // 【核心修正】4.1.74用AddSignal，返回值就是SignalPlot，直接赋值
        plotSignal = formsPlot1.Plot.AddSignal(liveData);
        formsPlot1.Plot.AxisAutoX(margin: 0);
        formsPlot1.Plot.SetAxisLimits(yMin: -1, yMax: 2.5);
        vline = formsPlot1.Plot.AddVerticalLine(0, Color.Red, 2);
        formsPlot1.Plot.Title("Electrocardiogram Strip Chart");
        formsPlot1.Plot.YLabel("Potential (mV)");
        formsPlot1.Plot.XLabel("Time (seconds)");
        formsPlot1.Plot.Grid(false);
        formsPlot1.Refresh();
    }

    // 实时刷新温度：异步后台循环，无Thread混用，令牌控制终止
    private async Task InitialDataCycleTask(CancellationToken token)
    {
        while (!token.IsCancellationRequested) // 令牌取消则终止循环
        {
            try
            {
                // 判空：PLC实例存在 + 开关开启（连接成功）
                if (_s7NetConnect.S7Net != null && uiSwitch.Active)
                {
                    // 读取PLC浮点值，复用你的地址输入框
                    var operateResult = await _s7NetConnect.S7Net.ReadFloatAsync(uiAddress.Text);
                    if (operateResult.IsSuccess) // 增加读取成功判断，避免空值赋值
                    {
                        // 异步更新UI，不阻塞后台
                        if (ui_temperature.InvokeRequired)
                        {
                            Invoke(new Action(() =>
                            {
                                ui_temperature.Value = operateResult.Content;
                            }));
                        }
                        else
                        {
                            ui_temperature.Value = operateResult.Content;
                        }
                    }
                    else
                    {
                        // 读取失败时触发回调，提示信息
                        _s7NetConnect.ResultCallback.Invoke(false, $"温度读取失败：{operateResult.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                // 异常时触发回调，不终止循环（仅提示）
                _s7NetConnect.ResultCallback.Invoke(false, $"温度刷新异常：{ex.Message}");
            }
            // 500ms刷新一次，绑定令牌（取消时直接终止）
            await Task.Delay(500, token);
        }
    }

    private async void uiSwitch_ValueChanged(object sender, bool value)
    {
        if (uiSwitch.Active)
        {
            // 开启连接：和之前一致，仅新增启动温度刷新
            bool _s7State = await _s7NetConnect.S7Connect
                (uiIp.Text, byte.Parse(uiRack.Text), byte.Parse(uiSlot.Text), uiAddress.Text);
            if (_s7State == true)
            {
                uiS7StateLight.State = UILightState.On;
                // 启动温度刷新（之前的代码，保留）
                _ctsTempRefresh?.Cancel();
                _ctsTempRefresh?.Dispose();
                _ctsTempRefresh = new CancellationTokenSource();
                _ = Task.Run(() => InitialDataCycleTask(_ctsTempRefresh.Token), _ctsTempRefresh.Token);
            }
            else
            {
                uiSwitch.Active = false;
                MessageBox.Show("检查连接状态，已还原按钮");
            }
        }
        else
        {
            // 关闭连接：和你原有Form1一致，断开PLC+终止所有任务+还原状态
            uiS7StateLight.State = UILightState.Off;
            _ctsTempRefresh?.Cancel(); // 终止温度刷新
            _ctsDataCopy?.Cancel();    // 终止数据采集
            _ctsPlotRefresh?.Cancel(); // 终止绘图刷新
            _ctsWrite?.Cancel();       // 终止模拟数据

            // 断开PLC连接（关键：补充你原有逻辑）
            if (_s7NetConnect.S7Net != null)
            {
                await _s7NetConnect.S7Net.ConnectCloseAsync();
            }

            // 还原采集按钮状态
            if (_acqEnable)
            {
                _acqEnable = false;
                btnCollectData.FillColor = Color.FromArgb(80, 160, 255);
                btnCollectData.Text = "采集数据";
            }
            uiSwitch.Enabled = true;
            return;
        }
    }

    private void S7MsgCallback(bool isSuccess, string msg)
    {
        string msgInfo = $"[{DateTime.Now}] {msg} ";

        if (this.InvokeRequired)
        {
            Invoke(new Action(() => { S7MsgCallback(isSuccess, msgInfo); }));
            return;
        }

        uiS7NetInfo.SelectionColor = isSuccess ? Color.Green : Color.Red;
        uiS7NetInfo.AppendText(msgInfo + Environment.NewLine);
        uiS7NetInfo.SelectionColor = uiS7NetInfo.ForeColor;

        uiS7NetInfo.ScrollToCaret();
    }

    private void btnCollectData_Click(object sender, EventArgs e)
    {
        // 仅当PLC开关开启时才能采集（和你原有逻辑一致）
        if (!uiSwitch.Active)
        {
            MessageBox.Show("请先开启PLC连接！");
            return;
        }

        if (_acqEnable)
        {
            // 停止采集：置位标识+取消令牌+还原按钮
            _acqEnable = false;
            _ctsDataCopy?.Cancel();
            _ctsPlotRefresh?.Cancel();
            btnCollectData.FillColor = Color.FromArgb(80, 160, 255);
            btnCollectData.Text = "采集数据";
            uiSwitch.Enabled = true; // 停止采集后允许修改开关
        }
        else
        {
            // 开始采集：置位标识+重置令牌+禁用开关+启动任务
            _acqEnable = true;
            _ctsDataCopy?.Dispose();
            _ctsDataCopy = new CancellationTokenSource();
            _ctsPlotRefresh?.Dispose();
            _ctsPlotRefresh = new CancellationTokenSource();

            btnCollectData.FillColor = Color.Gray;
            btnCollectData.Text = "停止采集";
            uiSwitch.Enabled = false; // 采集时禁用开关，防止误操作

            // 启动数据更新和绘图刷新任务（和你原有一致）
            _ = Task.Run(() => UpdateDataTask(_ctsDataCopy.Token), _ctsDataCopy.Token);
            _ = Task.Run(() => PlotRefreshTask(_ctsPlotRefresh.Token), _ctsPlotRefresh.Token);
        }
    }

    // 数据更新任务（和你原有Form1一致，直接移到Page层，关键：更新后刷新Signal）
    private async Task UpdateDataTask(CancellationToken token)
    {
        while (_acqEnable && !token.IsCancellationRequested)
        {
            double nextValue = 0;
            // 从S7NetConnect的PLC实例读取数据（复用暴露的S7Net属性）
            if (_s7NetConnect.S7Net != null)
            {
                var operateResult = await _s7NetConnect.S7Net.ReadFloatAsync(uiAddress.Text);
                if (operateResult.IsSuccess)
                {
                    nextValue = operateResult.Content;
                    // 读取成功可触发日志（可选）
                }
                else
                {
                    _s7NetConnect.ResultCallback?.Invoke(false, $"采集失败：{operateResult.Message}");
                }
            }

            // 以下是你原有能正常工作的绘图数据更新逻辑，完全不变
            if (uiCheckBoxRoll.Checked)
            {
                // 滚动模式：覆盖旧值，移动竖线
                nextValueIndex = (nextValueIndex < liveData.Length - 1) ? nextValueIndex + 1 : 0;
                liveData[nextValueIndex] = nextValue;
                vline.IsVisible = true;
                vline.X = nextValueIndex;
            }
            else
            {
                // 滑动模式：数组左移，新增值放最后
                Array.Copy(liveData, 1, liveData, 0, liveData.Length - 1);
                liveData[liveData.Length - 1] = nextValue;
                vline.IsVisible = false;
            }
            await Task.Delay(100, token);
        }
    }

    // 修正PlotRefreshTask：移除多余的token参数（Invoke无需传），适配取消逻辑
    // 绘图刷新任务（和你原有Form1一致，仅刷新绘图控件，无多余逻辑）
    private async Task PlotRefreshTask(CancellationToken token)
    {
        while (_acqEnable && !token.IsCancellationRequested)
        {
            // 跨线程更新UI
            Invoke(new Action(() =>
            {
                formsPlot1.Refresh();
            }));
            await Task.Delay(100, token);
        }
    }

    private void uiCheckBoxRoll_CheckedChanged(object sender, EventArgs e)
    {
        // 清空绘图数据，和你原有一致
        for (int i = 0; i < liveData.Length; i++)
            liveData[i] = 0;
        // 刷新Signal和绘图（补充，保证清空后立即生效）

        Invoke(new Action(() => formsPlot1.Refresh()));
    }

    private void btnMock_Click(object sender, EventArgs e)
    {
        // 先判断PLC是否连接，避免无意义启动
        if (!uiSwitch.Active)
        {
            MessageBox.Show("请先开启PLC连接！");
            return;
        }

        if (!_s7NetConnect.IsMockRunning) // 用暴露的状态判断，替代文本判断
        {
            // 启动模拟
            _s7NetConnect.StartMock();
            btnMock.Text = "停止模拟";
            btnMock.FillColor = Color.Gray;
        }
        else
        {
            // 停止模拟（调用封装的StopMock方法）
            _s7NetConnect.StopMock();
            btnMock.Text = "模拟数据";
            btnMock.FillColor = Color.FromArgb(80, 160, 255);
        }
    }
}
```



# 4.Modbus

```csharp
public partial class ModbusPage : UserControl
{
    private readonly ModbusConnect _modbusConnect = new ModbusConnect();

    public ModbusPage()
    {
        InitializeComponent();
        _modbusConnect.InitConfig();
        _modbusConnect.InitModbus();
        // 原有UI刷新逻辑，完全保留
        InitUiRefresh();
    }

    private void InitUiRefresh()
    {
        Task.Run(() =>
        {
            while (true)
            {
                _modbusConnect.DataCollection.TryTake(out var data);
                if (data != null)
                {
                    Invoke(new Action(() =>
                    {
                        if (data.Length > 8)
                        {
                            ucThermometer1.Value = data[8];
                        }
                    }));
                }
            }
        });
    }

    private void btnConnect_Click(object sender, EventArgs e)
    {
        string result = _modbusConnect.ConnectDevice();
        MessageBox.Show(result);
    }

    private void btnCollect_Click(object sender, EventArgs e)
    {
        if (_modbusConnect.IsModbusInited)
        {
            _modbusConnect.ToggleCollect();
            if (_modbusConnect.IsCollecting)
            {
                btnCollect.FillColor = Color.FromArgb(109, 109, 103);
                btnCollect.Text = "正在采集";
            }
            else
            {
                btnCollect.FillColor = Color.FromArgb(80, 160, 255);
                btnCollect.Text = "采集";
            }
        }
        else
        {
            MessageBox.Show("请先连接称重设备");
        }
    }
}
```

```csharp
public class ModbusConnect
{

    private ModbusRtu _modbusRtu;
    private CancellationTokenSource _ctsCollection = new CancellationTokenSource();
    private bool _isCollect = false;
    private BlockingCollection<short[]> _collection = new BlockingCollection<short[]>(500);

    /// <summary>
    /// 对外暴露缓存队列，供页面层读取数据刷新UI
    /// </summary>
    public BlockingCollection<short[]> DataCollection => _collection;

    public void InitConfig()
    {
        ConfigHelper.Current.Load();
    }

    public void InitModbus()
    {
        _modbusRtu = new ModbusRtu();

        _modbusRtu.SerialPortInni(sp =>
        {
            sp.PortName = ConfigHelper.Current.PortName;
            sp.BaudRate = ConfigHelper.Current.BaudRate;
            sp.DataBits = ConfigHelper.Current.DataBits;
            sp.StopBits = ConfigHelper.Current.StopBits;
            sp.Parity = ConfigHelper.Current.Parity;
            sp.RtsEnable = ConfigHelper.Current.RtsEnable;
        });

        _modbusRtu.ReceiveTimeOut = ConfigHelper.Current.ReceiveTimeOut;
        _modbusRtu.AddressStartWithZero = ConfigHelper.Current.AddressStartWithZero;
        _modbusRtu.DataFormat = ConfigHelper.Current.DataFormat;
        _modbusRtu.Station = ConfigHelper.Current.Station;
        _modbusRtu.Crc16CheckEnable = ConfigHelper.Current.Crc16CheckEnable;
        _modbusRtu.IsClearCacheBeforeRead = ConfigHelper.Current.IsClearCacheBeforeRead;
    }


    /// <summary>
    /// 连接Modbus设备（原btnConnect_Click中的连接逻辑）
    /// </summary>
    /// <returns>连接结果提示</returns>
    public string ConnectDevice()
    {
        try
        {
            var result = _modbusRtu.Open();
            return result.IsSuccess ? "称重设备连接成功！" : "连接失败：" + result.Message;
        }
        catch (Exception ex)
        {
            return "连接异常：" + ex.Message;
        }
    }

    /// <summary>
    /// 开始/停止采集（原btnCollect_Click中的采集逻辑，完全保留）
    /// </summary>
    public void ToggleCollect()
    {
        if (_modbusRtu == null) return;

        if (!_isCollect)
        {
            _isCollect = true;
            _ctsCollection = new CancellationTokenSource();
            Task.Run(async () =>
            {
                while (!_ctsCollection.IsCancellationRequested)
                {
                    try
                    {
                        var result = await _modbusRtu.ReadInt16Async("1", 9);
                        if (result.IsSuccess)
                        {
                            //这行代码是阻塞集合满了之后的兜底处理逻辑，核心作用是：
                            //当尝试往_collection里添加采集到的 Modbus 数据失败时，
                            //主动从集合中移除一条旧数据，腾出位置，
                            //确保新的采集数据能顺利存入，不会因为集合满了导致数据丢失。
                            if (!_collection.TryAdd(result.Content))
                            {
                                _collection.TryTake(out var data);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }
            });
        }
        else
        {
            _isCollect = false;
            _ctsCollection.Cancel();
        }
    }

    /// <summary>
    /// 获取当前采集状态
    /// </summary>
    public bool IsCollecting => _isCollect;

    /// <summary>
    /// 检查Modbus是否已实例化
    /// </summary>
    public bool IsModbusInited => _modbusRtu != null;
}
```





# 4.总结

亲自写这个项目，最大的收获就是学会了回调委托的用法

初步理解的异步同步的概念用法

