using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CustomS7Net
{
    internal static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());

            if (!HslCommunication.Authorization.SetAuthorizationCode("这里自己写HSL的激活码"))
            {
                Console.WriteLine("active failed");
                Console.ReadLine();
            }
        }
    }
}
