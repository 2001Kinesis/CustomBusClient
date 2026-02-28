using HslCommunication;
using HslCommunication.LogNet;
using HslCommunication.Profinet.Siemens;
using S7.Net;
using ScottPlot.Plottable;
using ScottPlot;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Sunny.UI;
using System.Drawing;

namespace CustomS7Net.Connection
{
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
                        await Task.Delay(1000, _innerCts.Token); // 【仅改这里】token换内部的
                        continue;
                    }
                    await Task.Delay(500, _innerCts.Token); // 【仅改这里】token换内部的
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
}
