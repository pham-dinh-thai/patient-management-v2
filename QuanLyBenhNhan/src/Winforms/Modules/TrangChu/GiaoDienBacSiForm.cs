using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Modules.XacThucNguoiDung;
using QuanLyBenhNhan.Winforms.Modules.PhieuXuatVien;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.TrangChu
{
    public partial class GiaoDienBacSiForm : Form
    {
        public GiaoDienBacSiForm()
        {
            InitializeComponent();
            labelXinChao.Text = $"Xin chào, {LoginSession.Current.HoTenNguoiDung}";
            labelVaiTro.Text = Role.BacSi.LayTenHienThi();
            labelTenVaiTro.Text = Role.BacSi.LayTenHienThi();
            ApDungQuyenMenu();
        }

        private void ApDungQuyenMenu()
        {
            Role vaiTro = (Role)LoginSession.Current.MaVaiTro;
            bool coQuyen = vaiTro == Role.BacSi || vaiTro == Role.QuanTri;
            labelXinChao.Visible = LoginSession.Current.MaNguoiDung > 0;
            buttonDangXuat.Visible = LoginSession.Current.MaNguoiDung > 0;
            buttonPhieuXuatVien.Visible = coQuyen;
        }

        private void buttonPhieuXuatVien_Click(object? sender, EventArgs e)
        {
            MoTrang(new QuanLyPhieuXuatVienUserControl());
        }

        private void MoTrang(UserControl trang)
        {
            foreach (Control cu in panelNoiDung.Controls.Cast<Control>().ToList())
            {
                panelNoiDung.Controls.Remove(cu);
                cu.Dispose();
            }

            trang.Dock = DockStyle.Fill;
            panelNoiDung.Controls.Add(trang);
        }

        private void buttonDangXuat_Click(object? sender, EventArgs e)
        {
            XacThucNguoiDungFactory.CreateController().Logout();
            Close();
        }
    }
}
