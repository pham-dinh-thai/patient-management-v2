using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.Winforms.Modules.NguoiDung;
using QuanLyBenhNhan.Winforms.Modules.PhanQuyenNguoiDung;
using QuanLyBenhNhan.App.Modules.XacThucNguoiDung;
using System;
using System.Linq;
using System.Windows.Forms;
using QuanLyBenhNhan.src.Winforms.Modules.NhatKyHoatDong;

namespace QuanLyBenhNhan.Winforms.Modules.TrangChu
{
    public partial class GiaoDienAdminForm : Form
    {
        public GiaoDienAdminForm()
        {
            InitializeComponent();
            labelXinChao.Text = $"Xin chào, {LoginSession.Current.HoTenNguoiDung}";
        }

        private void buttonQuanLyNguoiDung_Click(object? sender, EventArgs e) => MoTrang(new QuanLyNguoiDungUserControl());

        private void buttonQuanLyVaiTro_Click(object? sender, EventArgs e) => MoTrang(new QuanLyVaiTroUserControl());

        private void buttonDangXuat_Click(object? sender, EventArgs e)
        {
            XacThucNguoiDungFactory.CreateController().Logout();
            Close();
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

        private void buttonQuanLyNhatKyHoatDong_Click(object sender, EventArgs e)
        {
            MoTrang(new QuanLyNhatKyHoatDongUserControl());
        }
    }
}
