using System;
using System.Windows.Forms;
using Ordlist.UI.Forms.Main;

namespace Ordlist.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            try
            {
                var services = new AppServices();
                Application.Run(new frmLogin(services));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khởi động Ordlist:\n{ex.Message}", "Lỗi hệ thống",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
