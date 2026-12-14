using QuanLyBenhNhan.Common;
using QuanLyBenhNhan.Modules.NguoiDung.Views;
using QuanLyBenhNhan.Modules.PhanQuyenNguoiDung.Views;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Modules.TrangChu.Views
{
    public partial class TrangChuView : Form
    {
        public TrangChuView()
        {
            InitializeComponent();
            labelXinChao.Text = $"Xin chào, {LoginSession.Current.HoTenNguoiDung}";
        }

        private void buttonQuanLyNguoiDung_Click(object sender, EventArgs e) => OpenPage(new QuanLyNguoiDungUserControl());

        private void buttonQuanLyVaiTro_Click(object sender, EventArgs e) => OpenPage(new QuanLyVaiTroUserControl());

        private void OpenPage(UserControl trang)
        {
            foreach (Control cu in panelNoiDung.Controls.Cast<Control>().ToList())
                cu.Dispose();

            trang.Dock = DockStyle.Fill;
            panelNoiDung.Controls.Add(trang);
        }
    }
}
