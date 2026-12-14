using System;
using System.Windows.Forms;
using AwInventory.WinForms.Forms;

namespace AwInventory.WinForms
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
