using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Modules.XacThucNguoiDung;
using QuanLyBenhNhan.Winforms.Modules.Khoa;
using QuanLyBenhNhan.Winforms.Modules.NguoiDung;
using QuanLyBenhNhan.Winforms.Modules.NhatKyHoatDong;
using QuanLyBenhNhan.Winforms.Modules.PhanQuyenNguoiDung;
using QuanLyBenhNhan.Winforms.Modules.Phong;
using QuanLyBenhNhan.Winforms.Modules.Giuong;
using QuanLyBenhNhan.Winforms.Modules.DichVu;
using QuanLyBenhNhan.Winforms.Modules.LoaiDoiTuongThanhToan;
using QuanLyBenhNhan.Winforms.Modules.BenhNhan;
using QuanLyBenhNhan.Winforms.Modules.PhieuNhapVien;
using QuanLyBenhNhan.Winforms.Modules.BangKeChiPhi;
using QuanLyBenhNhan.Winforms.Modules.BaoCaoThongKe;
using QuanLyBenhNhan.Winforms.Modules.HoaDonVienPhi;
using QuanLyBenhNhan.Winforms.Modules.PhanGiuong;
using QuanLyBenhNhan.Winforms.Modules.PhieuXuatVien;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.TrangChu
{
    public partial class GiaoDienAdminForm : Form
    {
        public GiaoDienAdminForm()
        {
            InitializeComponent();
            labelXinChao.Text = $"Xin chào, {LoginSession.Current.HoTenNguoiDung}";
            labelVaiTro.Text = Role.QuanTri.LayTenHienThi();
            labelTenVaiTro.Text = Role.QuanTri.LayTenHienThi();
            ApDungQuyenMenu();
        }

        private void ApDungQuyenMenu()
        {
            bool coQuyen = (Role)LoginSession.Current.MaVaiTro == Role.QuanTri;
            labelXinChao.Visible = LoginSession.Current.MaNguoiDung > 0;
            buttonDangXuat.Visible = LoginSession.Current.MaNguoiDung > 0;

            buttonQuanLyNguoiDung.Visible = coQuyen;
            buttonQuanLyVaiTro.Visible = coQuyen;
            buttonQuanLyNhatKyHoatDong.Visible = coQuyen;
            buttonQuanLyKhoa.Visible = coQuyen;
            buttonQuanLyPhong.Visible = coQuyen;
            buttonQuanLyGiuong.Visible = coQuyen;
            buttonQuanLyDichVu.Visible = coQuyen;
            buttonQuanLyLoaiDoiTuongThanhToan.Visible = coQuyen;
            buttonQuanLyBenhNhan.Visible = coQuyen;
            buttonQuanLyPhieuNhapVien.Visible = coQuyen;
            buttonQuanLyPhanGiuong.Visible = coQuyen;
            buttonQuanLyPhieuXuatVien.Visible = coQuyen;
            buttonQuanLyBangKe.Visible = coQuyen;
            buttonQuanLyHoaDon.Visible = coQuyen;
            buttonBaoCaoThongKe.Visible = coQuyen;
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

        private void buttonQuanLyKhoa_Click(object sender, EventArgs e)
        {
            MoTrang(new QuanLyKhoaUserControl());
        }

        private void buttonQuanLyPhong_Click(object sender, EventArgs e)
        {
            MoTrang(new QuanLyPhongUserControl());
        }

        private void buttonQuanLyGiuong_Click(object sender, EventArgs e)
        {
            MoTrang(new QuanLyGiuongUserControl());
        }

        private void buttonQuanLyDichVu_Click(object sender, EventArgs e)
        {
            MoTrang(new QuanLyDichVuUserControl());
        }

        private void buttonQuanLyLoaiDoiTuongThanhToan_Click(object sender, EventArgs e)
        {
            MoTrang(new QuanLyLoaiDoiTuongThanhToanUserControl());
        }

        private void buttonQuanLyBenhNhan_Click(object sender, EventArgs e)
        {
            MoTrang(new QuanLyBenhNhanUserControl());
        }

        private void buttonQuanLyPhieuNhapVien_Click(object sender, EventArgs e)
        {
            MoTrang(new QuanLyPhieuNhapVienUserControl());
        }

        private void buttonQuanLyPhanGiuong_Click(object sender, EventArgs e)
        {
            MoTrang(new QuanLyPhanGiuongUserControl());
        }

        private void buttonQuanLyPhieuXuatVien_Click(object sender, EventArgs e)
        {
            MoTrang(new QuanLyPhieuXuatVienUserControl());
        }

        private void buttonQuanLyBangKe_Click(object sender, EventArgs e)
        {
            MoTrang(new QuanLyBangKeUserControl());
        }

        private void buttonQuanLyHoaDon_Click(object sender, EventArgs e)
        {
            MoTrang(new QuanLyHoaDonUserControl());
        }

        private void buttonBaoCaoThongKe_Click(object sender, EventArgs e)
        {
            MoTrang(new BaoCaoUserControl());
        }
    }
}
