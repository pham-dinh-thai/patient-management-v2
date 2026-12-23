using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Modules.BenhNhan;
using QuanLyBenhNhan.src.App.Modules.LoaiDoiTuongThanhToan;
using QuanLyBenhNhan.src.App.Modules.NguoiDung;
using QuanLyBenhNhan.src.App.Modules.PhieuNhapVien;
using QuanLyBenhNhan.src.App.Modules.PhieuNhapVien.Dtos;
using QuanLyBenhNhan.Winforms.Modules.BenhNhan.ReadModels;
using QuanLyBenhNhan.Winforms.Modules.LoaiDoiTuongThanhToan.ReadModels;
using QuanLyBenhNhan.Winforms.Modules.NguoiDung.ReadModels;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.PhieuNhapVien
{
    public partial class ThemPhieuNhapVienForm : Form
    {
        private readonly PhieuNhapVienController _phieuNhapVienController = PhieuNhapVienFactory.CreateController();
        private readonly BenhNhanController _benhNhanController = BenhNhanFactory.CreateController();
        private readonly LoaiDoiTuongThanhToanController _loaiController = LoaiDoiTuongThanhToanFactory.CreateController();
        private readonly NguoiDungController _nguoiDungController = NguoiDungFactory.CreateController();

        public ThemPhieuNhapVienForm()
        {
            InitializeComponent();

            LoadCombos();
        }

        private void LoadCombos()
        {
            comboBoxBenhNhan.DataSource = _benhNhanController.GetAll()
                .Select(x => x.ToQuanLyBenhNhanReadModel())
                .Select(x => new { x.MaBenhNhan, TenHienThi = $"{x.HoTen} - {x.SoCCCD}" })
                .ToList();
            comboBoxBenhNhan.DisplayMember = "TenHienThi";
            comboBoxBenhNhan.ValueMember = "MaBenhNhan";

            comboBoxLoaiDoiTuong.DataSource = _loaiController.GetAll()
                .Select(x => x.ToQuanLyLoaiDoiTuongThanhToanReadModel())
                .ToList();
            comboBoxLoaiDoiTuong.DisplayMember = "TenLoai";
            comboBoxLoaiDoiTuong.ValueMember = "MaLoai";

            comboBoxBacSi.DataSource = _nguoiDungController.GetAll()
                .Select(x => x.ToQuanLyNguoiDungReadModel())
                .Where(x => x.MaVaiTro == (int)Role.BacSi)
                .Select(x => new { x.MaNguoiDung, TenHienThi = $"{x.HoTenNguoiDung} ({x.TenDangNhap})" })
                .ToList();
            comboBoxBacSi.DisplayMember = "TenHienThi";
            comboBoxBacSi.ValueMember = "MaNguoiDung";

            buttonLuu.Enabled = comboBoxBenhNhan.Items.Count > 0
                && comboBoxLoaiDoiTuong.Items.Count > 0
                && comboBoxBacSi.Items.Count > 0;
        }

        private void buttonHuy_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonLuu_Click(object sender, EventArgs e)
        {
            if (comboBoxBenhNhan.SelectedValue is not int maBenhNhan
                || comboBoxLoaiDoiTuong.SelectedValue is not int maLoai
                || comboBoxBacSi.SelectedValue is not int maBacSi)
            {
                MessageBox.Show("Vui lòng chọn đủ bệnh nhân, đối tượng thanh toán và bác sĩ");
                return;
            }

            try
            {
                var dto = new CreatePhieuNhapVienDto(
                    maBenhNhan,
                    maLoai,
                    maBacSi,
                    textBoxLyDoNhapVien.Text,
                    textBoxChanDoanSoBo.Text,
                    textBoxGhiChu.Text
                );

                _phieuNhapVienController.Create(dto);

                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không thể lập phiếu");
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Không thể lập phiếu");
            }
        }

        private void labelNgayNhapVien_Click(object sender, EventArgs e)
        {

        }
    }
}
