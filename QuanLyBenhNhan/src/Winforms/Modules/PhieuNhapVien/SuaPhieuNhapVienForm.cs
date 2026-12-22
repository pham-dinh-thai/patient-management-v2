using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Modules.BenhNhan;
using QuanLyBenhNhan.src.App.Modules.Giuong;
using QuanLyBenhNhan.src.App.Modules.LoaiDoiTuongThanhToan;
using QuanLyBenhNhan.src.App.Modules.NguoiDung;
using QuanLyBenhNhan.src.App.Modules.PhieuNhapVien;
using QuanLyBenhNhan.src.App.Modules.PhieuNhapVien.Dtos;
using QuanLyBenhNhan.Winforms.Modules.BenhNhan.ReadModels;
using QuanLyBenhNhan.Winforms.Modules.Giuong.ReadModels;
using QuanLyBenhNhan.Winforms.Modules.LoaiDoiTuongThanhToan.ReadModels;
using QuanLyBenhNhan.Winforms.Modules.NguoiDung.ReadModels;
using QuanLyBenhNhan.Winforms.Modules.PhieuNhapVien.ReadModels;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.PhieuNhapVien
{
    public partial class SuaPhieuNhapVienForm : Form
    {
        private readonly ChiTietPhieuNhapVienReadModel _phieu;
        private readonly PhieuNhapVienController _phieuNhapVienController = PhieuNhapVienFactory.CreateController();
        private readonly BenhNhanController _benhNhanController = BenhNhanFactory.CreateController();
        private readonly LoaiDoiTuongThanhToanController _loaiController = LoaiDoiTuongThanhToanFactory.CreateController();
        private readonly GiuongController _giuongController = GiuongFactory.CreateController();
        private readonly NguoiDungController _nguoiDungController = NguoiDungFactory.CreateController();

        internal SuaPhieuNhapVienForm(ChiTietPhieuNhapVienReadModel phieu)
        {
            InitializeComponent();

            _phieu = phieu;

            labelTitle.Text = $"Sửa phiếu nhập viện #{phieu.MaPhieuNhapVien}";
            LoadCombos();

            textBoxLyDoNhapVien.Text = phieu.LyDoNhapVien;
            textBoxChanDoanSoBo.Text = phieu.ChanDoanSoBo;
            textBoxGhiChu.Text = phieu.GhiChu;
        }

        private void LoadCombos()
        {
            comboBoxBenhNhan.DataSource = _benhNhanController.GetAll()
                .Select(x => x.ToQuanLyBenhNhanReadModel())
                .Select(x => new { x.MaBenhNhan, TenHienThi = $"{x.HoTen} - {x.SoCCCD}" })
                .ToList();
            comboBoxBenhNhan.DisplayMember = "TenHienThi";
            comboBoxBenhNhan.ValueMember = "MaBenhNhan";
            comboBoxBenhNhan.SelectedValue = _phieu.MaBenhNhan ?? 0;

            comboBoxLoaiDoiTuong.DataSource = _loaiController.GetAll()
                .Select(x => x.ToQuanLyLoaiDoiTuongThanhToanReadModel())
                .ToList();
            comboBoxLoaiDoiTuong.DisplayMember = "TenLoai";
            comboBoxLoaiDoiTuong.ValueMember = "MaLoai";
            comboBoxLoaiDoiTuong.SelectedValue = _phieu.MaLoaiDoiTuongThanhToan ?? 0;

            comboBoxGiuong.DataSource = _giuongController.GetAll()
                .Select(x => x.ToQuanLyGiuongReadModel())
                .Where(x => x.TrangThai == "Trống" || x.MaGiuong == _phieu.MaGiuong)
                .Select(x => new { x.MaGiuong, TenHienThi = $"{x.TenKhoa} - {x.TenPhong} - {x.TenGiuong}" })
                .ToList();
            comboBoxGiuong.DisplayMember = "TenHienThi";
            comboBoxGiuong.ValueMember = "MaGiuong";
            comboBoxGiuong.SelectedValue = _phieu.MaGiuong ?? 0;

            comboBoxBacSi.DataSource = _nguoiDungController.GetAll()
                .Select(x => x.ToQuanLyNguoiDungReadModel())
                .Where(x => x.MaVaiTro == (int)Role.BacSi)
                .Select(x => new { x.MaNguoiDung, TenHienThi = $"{x.HoTenNguoiDung} ({x.TenDangNhap})" })
                .ToList();
            comboBoxBacSi.DisplayMember = "TenHienThi";
            comboBoxBacSi.ValueMember = "MaNguoiDung";
            comboBoxBacSi.SelectedValue = _phieu.MaBacSi ?? 0;
        }

        private void buttonHuy_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonLuu_Click(object sender, EventArgs e)
        {
            if (comboBoxBenhNhan.SelectedValue is not int maBenhNhan
                || comboBoxLoaiDoiTuong.SelectedValue is not int maLoai
                || comboBoxGiuong.SelectedValue is not int maGiuong
                || comboBoxBacSi.SelectedValue is not int maBacSi)
            {
                MessageBox.Show("Vui lòng chọn đủ bệnh nhân, đối tượng thanh toán, giường và bác sĩ");
                return;
            }

            try
            {
                var dto = new UpdatePhieuNhapVienDto(
                    _phieu.MaPhieuNhapVien ?? 0,
                    maBenhNhan,
                    maLoai,
                    maGiuong,
                    maBacSi,
                    textBoxLyDoNhapVien.Text,
                    textBoxChanDoanSoBo.Text,
                    textBoxGhiChu.Text
                );

                _phieuNhapVienController.Update(dto);

                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không thể lưu phiếu");
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Không thể lưu phiếu");
            }
        }
    }
}
