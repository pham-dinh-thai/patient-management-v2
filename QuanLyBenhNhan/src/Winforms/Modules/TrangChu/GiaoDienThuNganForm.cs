using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Modules.XacThucNguoiDung;
using QuanLyBenhNhan.Winforms.Modules.BangKeChiPhi;
using QuanLyBenhNhan.Winforms.Modules.BaoCaoThongKe;
using QuanLyBenhNhan.Winforms.Modules.HoaDonVienPhi;
using QuanLyBenhNhan.Winforms.Modules.PhieuThuTamUng;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.TrangChu
{
    public partial class GiaoDienThuNganForm : Form
    {
        public GiaoDienThuNganForm()
        {
            InitializeComponent();
            labelXinChao.Text = $"Xin chào, {LoginSession.Current.HoTenNguoiDung}";
            labelVaiTro.Text = Role.ThuNgan.LayTenHienThi();
            labelTenVaiTro.Text = Role.ThuNgan.LayTenHienThi();
            ApDungQuyenMenu();
        }

        private void ApDungQuyenMenu()
        {
            Role vaiTro = (Role)LoginSession.Current.MaVaiTro;
            bool coQuyen = vaiTro == Role.ThuNgan || vaiTro == Role.QuanTri;
            labelXinChao.Visible = LoginSession.Current.MaNguoiDung > 0;
            buttonDangXuat.Visible = LoginSession.Current.MaNguoiDung > 0;

            buttonPhieuThuTamUng.Visible = coQuyen;
            buttonQuanLyBangKe.Visible = coQuyen;
            buttonQuanLyHoaDon.Visible = coQuyen;
            buttonBaoCaoThongKe.Visible = coQuyen;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (!DesignMode)
            {
                MoTrang(new QuanLyPhieuThuTamUngUserControl());
            }
        }

        private void buttonPhieuThuTamUng_Click(object? sender, EventArgs e)
        {
            MoTrang(new QuanLyPhieuThuTamUngUserControl());
        }

        private void buttonQuanLyBangKe_Click(object? sender, EventArgs e)
        {
            MoTrang(new QuanLyBangKeUserControl());
        }

        private void buttonQuanLyHoaDon_Click(object? sender, EventArgs e)
        {
            MoTrang(new QuanLyHoaDonUserControl());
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
