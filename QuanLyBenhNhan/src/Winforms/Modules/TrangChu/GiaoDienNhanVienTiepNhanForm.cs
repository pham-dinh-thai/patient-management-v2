using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Modules.XacThucNguoiDung;
using QuanLyBenhNhan.Winforms.Modules.BenhNhan;
using QuanLyBenhNhan.Winforms.Modules.DotDieuTri;
using QuanLyBenhNhan.Winforms.Modules.Giuong;
using QuanLyBenhNhan.Winforms.Modules.PhanGiuong;
using QuanLyBenhNhan.Winforms.Modules.PhieuNhapVien;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.TrangChu
{
    public partial class GiaoDienNhanVienTiepNhanForm : Form
    {
        public GiaoDienNhanVienTiepNhanForm()
        {
            InitializeComponent();
            labelXinChao.Text = $"Xin chào, {LoginSession.Current.HoTenNguoiDung}";
            labelVaiTro.Text = Role.NhanVienTiepNhan.LayTenHienThi();
            labelTenVaiTro.Text = Role.NhanVienTiepNhan.LayTenHienThi();
            ApDungQuyenMenu();
        }

        private void ApDungQuyenMenu()
        {
            Role vaiTro = (Role)LoginSession.Current.MaVaiTro;
            bool coQuyen = vaiTro == Role.NhanVienTiepNhan || vaiTro == Role.QuanTri;
            labelXinChao.Visible = LoginSession.Current.MaNguoiDung > 0;
            buttonDangXuat.Visible = LoginSession.Current.MaNguoiDung > 0;

            buttonQuanLyBenhNhan.Visible = coQuyen;
            buttonTiepNhanBenhNhan.Visible = coQuyen;
            buttonQuanLyDotDieuTri.Visible = coQuyen;
            buttonTinhTrangGiuong.Visible = coQuyen;
            buttonLichSuPhanGiuong.Visible = coQuyen;
        }

        private void buttonQuanLyBenhNhan_Click(object? sender, EventArgs e)
        {
            MoTrang(new QuanLyBenhNhanUserControl());
        }

        private void buttonTiepNhanBenhNhan_Click(object? sender, EventArgs e)
        {
            MoTrang(new QuanLyPhieuNhapVienUserControl());
        }

        private void buttonQuanLyDotDieuTri_Click(object? sender, EventArgs e)
        {
            MoTrang(new QuanLyDotDieuTriUserControl());
        }

        private void buttonTinhTrangGiuong_Click(object? sender, EventArgs e)
        {
            MoTrang(new TinhTrangGiuongUserControl());
        }

        private void buttonLichSuPhanGiuong_Click(object? sender, EventArgs e)
        {
            MoTrang(new QuanLyPhanGiuongUserControl());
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
