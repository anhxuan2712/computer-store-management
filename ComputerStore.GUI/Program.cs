using System;
using System.Windows.Forms;
using ComputerStore.BLL.Services;
using ComputerStore.GUI.Forms.Authentication;
using ComputerStore.GUI.Forms.Main;

namespace ComputerStore.GUI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // 1. Kiểm tra kết nối MySQL trước khi mở phần mềm
            DatabaseService databaseService = new DatabaseService();
            if (!databaseService.KiemTraKetNoi(out string thongBao))
            {
                MessageBox.Show(thongBao, "Lỗi kết nối Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 2. Vòng lặp: Đăng nhập -> Mở màn hình chính -> Nếu bấm Đăng xuất thì quay lại Đăng nhập
            while (true)
            {
                FrmLogin frmLogin = new FrmLogin();
                DialogResult ketQua = frmLogin.ShowDialog();

                if (ketQua != DialogResult.OK || frmLogin.LoggedInAccount == null)
                {
                    break;
                }

                FrmMain frmMain = new FrmMain(frmLogin.LoggedInAccount, frmLogin.LoggedInEmployee);
                Application.Run(frmMain);

                if (!frmMain.IsLogout)
                {
                    break;
                }
            }
        }
    }
}
