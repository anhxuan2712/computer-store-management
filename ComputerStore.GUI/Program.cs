using System;
using System.Windows.Forms;
using ComputerStore.BLL.Services;
using ComputerStore.GUI.Forms.Products;

namespace ComputerStore.GUI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            DatabaseService databaseService = new DatabaseService();
            if (!databaseService.TestConnection(out string message))
            {
                MessageBox.Show(
                    message,
                    "Lỗi kết nối Database",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            Application.Run(new FrmSanPham());
        }
    }
}
