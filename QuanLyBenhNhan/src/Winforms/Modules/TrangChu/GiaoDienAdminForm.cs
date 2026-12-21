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
    }
}
