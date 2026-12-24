

using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.Winforms.Common;
using QuanLyBenhNhan.Winforms.Modules.TrangChu;
using QuanLyBenhNhan.Winforms.Modules.XacThucNguoiDung;

namespace QuanLyBenhNhan
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.AddMessageFilter(new FormShortcutMessageFilter());

            using (var login = new DangNhapForm())
            {
                if (login.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
            }

            if ((Role)LoginSession.Current.MaVaiTro == Role.QuanTri)
            {
                Application.Run(new GiaoDienAdminForm());
            }
            else if ((Role)LoginSession.Current.MaVaiTro == Role.NhanVienTiepNhan)
            {
                Application.Run(new GiaoDienNhanVienTiepNhanForm());
            }
            else if ((Role)LoginSession.Current.MaVaiTro == Role.BacSi)
            {
                Application.Run(new GiaoDienBacSiForm());
            }
            else if ((Role)LoginSession.Current.MaVaiTro == Role.ThuNgan)
            {
                Application.Run(new GiaoDienThuNganForm());
            }
            else if ((Role)LoginSession.Current.MaVaiTro == Role.BanQuanLy)
            {
                Application.Run(new GiaoDienBanQuanLyForm());
            }
            else
            {
                MessageBox.Show("Vai trò không hợp lệ");
            }
        }
    }
}
