using CustomS7Net.Connection;
using DevExpress.Data.Filtering.Helpers;
using HslCommunication.LogNet;
using HslCommunication.Profinet.LSIS;
using HslCommunication.Profinet.Siemens;
using ScottPlot.Plottable;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CustomS7Net.Pages
{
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
            formsPlot1.Plot.SetAxisLimits(yMin: 0, yMax: 6);
            vline = formsPlot1.Plot.AddVerticalLine(0, Color.Red, 2);
            formsPlot1.Plot.Title("数据监控");
            formsPlot1.Plot.YLabel("Data");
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
                // 跨线程更新UI，和你原有一致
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
}
