using HslCommunication.ModBus;
using Sunny.UI;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CustomS7Net.Connection
{
    public class ModbusConnect
    {
        private ModbusRtu _modbusRtu;
        private CancellationTokenSource _ctsCollection = new CancellationTokenSource();
        private bool _isCollect = false;
        private BlockingCollection<short[]> _collection = new BlockingCollection<short[]>(500);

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

        public string ConnectDevice()
        {
            try
            {
                var result = _modbusRtu.Open();

                return result.IsSuccess ? "连接起重机成功！" : "连接起重机失败！" + result.Message;
            }
            catch (Exception ex)
            {
                return "连接异常：" + ex.Message;
            }
        }

        public void ToggleCollect()
        {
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

        /// <summary>
        /// 对外暴露缓存队列，供页面层读取数据刷新UI
        /// </summary>
        public BlockingCollection<short[]> DataCollection => _collection;
    }
}
