using System;
using System.Windows.Forms;
using Meeting.Client;
using Meeting.Server;

namespace Meeting.Server
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new StartForm()); // تغيير نقطة الدخول هنا
        }
    }
}