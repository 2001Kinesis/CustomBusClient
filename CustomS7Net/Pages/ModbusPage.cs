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
using static SkiaSharp.HarfBuzz.SKShaper;

namespace CustomS7Net.Pages
{
    public partial class ModbusPage : UserControl
    {
        private ModbusConnect _modbusConnect = new ModbusConnect();

        public ModbusPage()
        {
            InitializeComponent();
            _modbusConnect.InitConfig();
            _modbusConnect.InitModbus();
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
                            ucThermometer1.Value = data[8];
                        }));
                    }
                }
            });
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            var message = _modbusConnect.ConnectDevice();
            MessageBox.Show(message);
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
}
