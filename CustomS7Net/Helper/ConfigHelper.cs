using HslCommunication.Core;
using Sunny.UI;
using System.IO.Ports;

[ConfigFile("Config\\ConfigINI.ini")]
public class ConfigHelper : IniConfig<ConfigHelper>
{
    public string PortName { get; set; }

    public int BaudRate { get; set; }

    public int DataBits { get; set; }

    public StopBits StopBits { get; set; }

    public Parity Parity { get; set; }

    public bool RtsEnable { get; set; }

    public int ReceiveTimeOut { get; set; }

    public bool AddressStartWithZero { get; set; }

    public DataFormat DataFormat { get; set; }

    public byte Station { get; set; }

    public bool Crc16CheckEnable { get; set; }

    public bool IsClearCacheBeforeRead { get; set; }

    public override void SetDefault()
    {
        base.SetDefault();
        PortName = "COM2";
        BaudRate = 9600;
        DataBits = 8;
        StopBits = StopBits.One;
        Parity = Parity.None;
        RtsEnable = false;
        ReceiveTimeOut = 10000;
        AddressStartWithZero = true;
        DataFormat = HslCommunication.Core.DataFormat.CDAB;
        Station = 1;
        Crc16CheckEnable = true;
        IsClearCacheBeforeRead = false;
    }
}