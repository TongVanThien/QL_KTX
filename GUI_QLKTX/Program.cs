using System;
using System.Windows.Forms;

namespace GUI_QLKTX
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FormLogin()); // Khởi chạy Form1
        }
    }
}