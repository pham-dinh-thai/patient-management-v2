using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.src.App.Modules.HoaDonVienPhi;
using QuanLyBenhNhan.src.App.Modules.HoaDonVienPhi.Dtos;
using QuanLyBenhNhan.Winforms.Modules.HoaDonVienPhi.ReadModels;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.HoaDonVienPhi
{
    public partial class ThanhToanHoaDonForm : Form
    {
        private readonly HoaDonVienPhiController _hoaDonVienPhiController = HoaDonVienPhiFactory.CreateController();
        private readonly QuanLyHoaDonReadModel _hoaDon;

        public ThanhToanHoaDonForm(QuanLyHoaDonReadModel hoaDon)
        {
            _hoaDon = hoaDon ?? throw new ArgumentNullException(nameof(hoaDon));
            InitializeComponent();

            labelGiaTriHoaDon.Text = $"#{_hoaDon.MaHoaDon} - Bảng kê #{_hoaDon.MaBangKe}";
            labelGiaTriBenhNhan.Text = $"{_hoaDon.HoTenBenhNhan} - {_hoaDon.SoCCCD}";
            labelGiaTriConNo.Text = $"{_hoaDon.ConNo:N2} đ";

            comboBoxHinhThuc.Items.AddRange(ThanhToanHoaDonDto.HinhThucThanhToanHopLe);
            comboBoxHinhThuc.SelectedIndex = 0;

            decimal conNo = Math.Max(0m, _hoaDon.ConNo);
            numericUpDownSoTien.Maximum = Math.Min(conNo, 1_000_000_000_000m);
            numericUpDownSoTien.Value = Math.Min(conNo, numericUpDownSoTien.Maximum);
            numericUpDownSoTien.Enabled = conNo > 0;
            buttonXacNhan.Enabled = conNo > 0;
            numericUpDownSoTien.ValueChanged += (_, _) => HienThiGhiChu();
        }

        private void HienThiGhiChu()
        {
            labelGhiChu.ForeColor = Color.FromArgb(110, 122, 120);
            labelGhiChu.Text = "Có thể thu một phần, số còn lại sẽ tiếp tục được theo dõi.";
        }

        private void HienThiLoi(string thongBao)
        {
            labelGhiChu.ForeColor = Color.FromArgb(192, 57, 43);
            labelGhiChu.Text = thongBao;
        }

        private void buttonHuy_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void buttonXacNhan_Click(object? sender, EventArgs e)
        {
            if (_hoaDon.MaHoaDon is null || _hoaDon.MaHoaDon <= 0)
            {
                HienThiLoi("Không xác định được hóa đơn cần thanh toán.");
                return;
            }

            decimal soTien = numericUpDownSoTien.Value;
            if (soTien <= 0)
            {
                HienThiLoi("Số tiền thanh toán phải lớn hơn 0.");
                numericUpDownSoTien.Focus();
                return;
            }
            if (soTien > _hoaDon.ConNo)
            {
                HienThiLoi($"Số tiền thanh toán ({soTien:N2} đ) không được vượt quá số còn nợ ({_hoaDon.ConNo:N2} đ).");
                numericUpDownSoTien.Focus();
                return;
            }

            try
            {
                string hinhThuc = comboBoxHinhThuc.SelectedItem?.ToString() ?? "";
                _hoaDonVienPhiController.ThanhToan(new ThanhToanHoaDonDto(_hoaDon.MaHoaDon.Value, soTien, hinhThuc));
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ArgumentException ex)
            {
                HienThiLoi(ex.Message);
            }
            catch (SqlException ex)
            {
                HienThiLoi(ex.Message);
            }
        }
    }
}
