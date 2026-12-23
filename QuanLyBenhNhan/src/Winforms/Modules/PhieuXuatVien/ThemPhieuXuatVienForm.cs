using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Modules.DotDieuTri;
using QuanLyBenhNhan.src.App.Modules.PhieuXuatVien;
using QuanLyBenhNhan.src.App.Modules.PhieuXuatVien.Dtos;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.PhieuXuatVien
{
    public partial class ThemPhieuXuatVienForm : Form
    {
        private readonly PhieuXuatVienController _phieuXuatVienController = PhieuXuatVienFactory.CreateController();
        private readonly DotDieuTriController _dotDieuTriController = DotDieuTriFactory.CreateController();

        public ThemPhieuXuatVienForm()
        {
            InitializeComponent();

            dateTimePickerNgayXuatVien.Value = DateTime.Today;
            labelTenBacSi.Text = LoginSession.Current.HoTenNguoiDung;

            comboBoxHinhThucRaVien.Items.AddRange(CreatePhieuXuatVienDto.HinhThucRaVienHopLe);
            comboBoxHinhThucRaVien.SelectedIndex = 0;

            LoadCombos();
        }

        private void LoadCombos()
        {
            comboBoxDotDieuTri.DataSource = _dotDieuTriController.GetDangDieuTriChuaXuat()
                .Select(x => new
                {
                    x.MaDotDieuTri,
                    TenHienThi = $"#{x.MaDotDieuTri} - {x.BenhNhan?.HoTen} ({x.BenhNhan?.SoCCCD}) - Vào {x.NgayVao:dd/MM/yyyy}"
                })
                .ToList();
            comboBoxDotDieuTri.DisplayMember = "TenHienThi";
            comboBoxDotDieuTri.ValueMember = "MaDotDieuTri";

            buttonLuu.Enabled = comboBoxDotDieuTri.Items.Count > 0
                && LoginSession.Current.MaNguoiDung > 0;
        }

        private void buttonHuy_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonLuu_Click(object sender, EventArgs e)
        {
            if (comboBoxDotDieuTri.SelectedValue is not int maDotDieuTri)
            {
                MessageBox.Show("Vui lòng chọn đợt điều trị cần xuất viện");
                return;
            }

            try
            {
                var dto = new CreatePhieuXuatVienDto(
                    maDotDieuTri,
                    LoginSession.Current.MaNguoiDung,
                    dateTimePickerNgayXuatVien.Value,
                    textBoxChanDoanRaVien.Text,
                    textBoxTinhTrangRaVien.Text,
                    comboBoxHinhThucRaVien.SelectedItem?.ToString() ?? string.Empty,
                    textBoxLoiDan.Text
                );

                _phieuXuatVienController.Create(dto);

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
    }
}
