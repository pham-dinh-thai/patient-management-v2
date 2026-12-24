using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.src.App.Modules.HoaDonVienPhi;
using QuanLyBenhNhan.src.App.Modules.HoaDonVienPhi.Dtos;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.HoaDonVienPhi
{
    public partial class LapHoaDonForm : Form
    {
        private readonly HoaDonVienPhiController _hoaDonVienPhiController = HoaDonVienPhiFactory.CreateController();

        private sealed class BangKeOption
        {
            public int MaBangKe { get; init; }
            public string TenHienThi { get; init; } = "";
        }

        public LapHoaDonForm()
        {
            InitializeComponent();
            LoadBangKe();
        }

        private void LoadBangKe()
        {
            try
            {
                var dsBangKe = _hoaDonVienPhiController.GetBangKeChoLapHoaDon()
                    .Select(x => new BangKeOption
                    {
                        MaBangKe = x.MaBangKe ?? 0,
                        TenHienThi = $"#{x.MaBangKe} - {x.DotDieuTri?.BenhNhan?.HoTen}"
                            + $" ({x.DotDieuTri?.BenhNhan?.SoCCCD}) - Vào {x.DotDieuTri?.NgayVao:dd/MM/yyyy}"
                            + $" - Tổng {x.TongTien:N0} đ"
                    })
                    .ToList();

                comboBoxBangKe.DisplayMember = "TenHienThi";
                comboBoxBangKe.ValueMember = "MaBangKe";
                comboBoxBangKe.DataSource = dsBangKe;

                if (dsBangKe.Count == 0)
                {
                    HienThiLoi("Không có bảng kê nào đủ điều kiện lập hóa đơn.");
                }

                buttonLuu.Enabled = dsBangKe.Count > 0;
                HienThiXemTruoc();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không tải được danh sách bảng kê");
                buttonLuu.Enabled = false;
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Không tải được danh sách bảng kê");
                buttonLuu.Enabled = false;
            }
        }

        private void HienThiLoi(string thongBao)
        {
            labelGhiChu.ForeColor = Color.FromArgb(192, 57, 43);
            labelGhiChu.Text = thongBao;
        }

        private void HienThiGhiChu(string thongBao)
        {
            labelGhiChu.ForeColor = Color.FromArgb(110, 122, 120);
            labelGhiChu.Text = thongBao;
        }

        private void HienThiXemTruoc()
        {
            if (comboBoxBangKe.SelectedItem is not BangKeOption option || option.MaBangKe <= 0)
            {
                XoaXemTruoc();
                return;
            }

            try
            {
                var xemTruoc = _hoaDonVienPhiController.XemTruocHoaDon(option.MaBangKe);
                var bn = xemTruoc.DotDieuTri?.BenhNhan;

                labelGiaTriBenhNhan.Text = $"{bn?.HoTen} - {bn?.SoCCCD}";
                labelGiaTriNgayVao.Text = xemTruoc.DotDieuTri?.NgayVao?.ToString("dd/MM/yyyy HH:mm") ?? "—";
                labelGiaTriDot.Text = $"#{xemTruoc.DotDieuTri?.MaDotDieuTri} ({xemTruoc.TenLoaiDoiTuongThanhToan}, tỷ lệ {xemTruoc.TyLeHuong:0.##}%)";
                labelGiaTriTongChiPhi.Text = $"{xemTruoc.TongChiPhi:N0} đ";
                labelGiaTriTienBHYT.Text = $"{xemTruoc.TienBHYTTra:N0} đ";
                labelGiaTriBenhNhanTra.Text = $"{xemTruoc.BenhNhanTra:N0} đ";
                labelGiaTriDaTamUng.Text = $"{xemTruoc.DaTamUng:N0} đ";
                labelGiaTriConNo.Text = $"{xemTruoc.ConNo:N0} đ";

                HienThiGhiChu(xemTruoc.ConNo == 0
                    ? "Bệnh nhân đã tạm ứng đủ chi phí, hóa đơn sẽ được đánh dấu đã thanh toán."
                    : "Sau khi lập hóa đơn, thu ngân có thể thu tiền tại màn hình quản lý hóa đơn.");

                buttonLuu.Enabled = true;
            }
            catch (ArgumentException ex)
            {
                XoaXemTruoc();
                HienThiLoi(ex.Message);
            }
            catch (SqlException ex)
            {
                XoaXemTruoc();
                HienThiLoi(ex.Message);
            }
        }

        private void XoaXemTruoc()
        {
            labelGiaTriBenhNhan.Text = "—";
            labelGiaTriNgayVao.Text = "—";
            labelGiaTriDot.Text = "—";
            labelGiaTriTongChiPhi.Text = "—";
            labelGiaTriTienBHYT.Text = "—";
            labelGiaTriBenhNhanTra.Text = "—";
            labelGiaTriDaTamUng.Text = "—";
            labelGiaTriConNo.Text = "—";
        }

        private void comboBoxBangKe_SelectedIndexChanged(object? sender, EventArgs e)
        {
            HienThiXemTruoc();
        }

        private void buttonHuy_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void buttonLuu_Click(object? sender, EventArgs e)
        {
            if (comboBoxBangKe.SelectedItem is not BangKeOption option || option.MaBangKe <= 0)
            {
                HienThiLoi("Vui lòng chọn bảng kê cần lập hóa đơn.");
                comboBoxBangKe.Focus();
                return;
            }

            try
            {
                _hoaDonVienPhiController.Create(new CreateHoaDonVienPhiDto(option.MaBangKe));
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
