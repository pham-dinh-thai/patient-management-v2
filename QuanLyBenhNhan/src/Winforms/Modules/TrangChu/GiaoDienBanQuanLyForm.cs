using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Modules.XacThucNguoiDung;
using QuanLyBenhNhan.Winforms.Modules.BaoCaoThongKe;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.TrangChu
{
    public partial class GiaoDienBanQuanLyForm : Form
    {
        public GiaoDienBanQuanLyForm()
        {
            InitializeComponent();
            labelXinChao.Text = $"Xin chào, {LoginSession.Current.HoTenNguoiDung}";
            labelVaiTro.Text = Role.BanQuanLy.LayTenHienThi();
            labelTenVaiTro.Text = Role.BanQuanLy.LayTenHienThi();
            ApDungQuyenMenu();
        }

        private void ApDungQuyenMenu()
        {
            Role vaiTro = (Role)LoginSession.Current.MaVaiTro;
            bool coQuyen = vaiTro == Role.BanQuanLy || vaiTro == Role.QuanTri;
            labelXinChao.Visible = LoginSession.Current.MaNguoiDung > 0;
            buttonDangXuat.Visible = LoginSession.Current.MaNguoiDung > 0;

            buttonBaoCaoThongKe.Visible = coQuyen;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (!DesignMode)
            {
                MoTrang(new BaoCaoUserControl());
            }
        }

        private void buttonBaoCaoThongKe_Click(object? sender, EventArgs e)
        {
            MoTrang(new BaoCaoUserControl());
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
