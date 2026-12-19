using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.App.Modules.XacThucNguoiDung;
using System;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.TrangChu
{
    public partial class GiaoDienNhanVienTiepNhanForm : Form
    {
        public GiaoDienNhanVienTiepNhanForm()
        {
            InitializeComponent();
            labelXinChao.Text = $"Xin chào, {LoginSession.Current.HoTenNguoiDung}";
        }

        private void buttonTiepNhanBenhNhan_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Chức năng đang phát triển.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void buttonDangXuat_Click(object? sender, EventArgs e)
        {
            XacThucNguoiDungFactory.CreateController().Logout();
            Close();
        }
    }
}
