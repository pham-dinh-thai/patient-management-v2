using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.src.App.Modules.BangKeChiPhi;
using QuanLyBenhNhan.src.App.Modules.BangKeChiPhi.Dtos;
using QuanLyBenhNhan.src.App.Modules.DotDieuTri;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.BangKeChiPhi
{
    public partial class LapBangKeForm : Form
    {
        private readonly BangKeChiPhiController _bangKeChiPhiController = BangKeChiPhiFactory.CreateController();

        private sealed class DotDieuTriOption
        {
            public int MaDotDieuTri { get; init; }
            public string TenHienThi { get; init; } = "";
            public DotDieuTriModel? Dot { get; init; }
        }

        public LapBangKeForm()
        {
            InitializeComponent();
            LoadDotDieuTri();
        }

        private void LoadDotDieuTri()
        {
            try
            {
                var dsDot = _bangKeChiPhiController.GetDanhSachDotCoTheLapBangKe()
                    .Select(x => new DotDieuTriOption
                    {
                        MaDotDieuTri = x.MaDotDieuTri ?? 0,
                        Dot = x,
                        TenHienThi = $"#{x.MaDotDieuTri} - {x.BenhNhan?.HoTen} ({x.BenhNhan?.SoCCCD})"
                            + $" - Vào {x.NgayVao:dd/MM/yyyy} - {x.TrangThai}"
                    })
                    .ToList();

                comboBoxDotDieuTri.DisplayMember = "TenHienThi";
                comboBoxDotDieuTri.ValueMember = "MaDotDieuTri";
                comboBoxDotDieuTri.DataSource = dsDot;
                buttonLuu.Enabled = dsDot.Count > 0;
                HienThiThongTinDot();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không tải được danh sách đợt điều trị");
                buttonLuu.Enabled = false;
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Không tải được danh sách đợt điều trị");
                buttonLuu.Enabled = false;
            }
        }

        private void HienThiThongTinDot()
        {
            if (comboBoxDotDieuTri.SelectedItem is not DotDieuTriOption option || option.Dot is null)
            {
                labelGiaTriBenhNhan.Text = "—";
                labelGiaTriNgayVao.Text = "—";
                labelGiaTriNgayRa.Text = "—";
                labelGiaTriTrangThai.Text = "—";
                return;
            }

            var dot = option.Dot;
            labelGiaTriBenhNhan.Text = $"{dot.BenhNhan?.HoTen} - {dot.BenhNhan?.SoCCCD}";
            labelGiaTriNgayVao.Text = dot.NgayVao?.ToString("dd/MM/yyyy HH:mm") ?? "—";
            labelGiaTriNgayRa.Text = dot.NgayRa?.ToString("dd/MM/yyyy HH:mm") ?? "—";
            labelGiaTriTrangThai.Text = dot.TrangThai ?? "—";
        }

        private void comboBoxDotDieuTri_SelectedIndexChanged(object? sender, EventArgs e)
        {
            labelGhiChu.ForeColor = Color.FromArgb(110, 122, 120);
            labelGhiChu.Text = "Hệ thống tự động tổng hợp tiền giường và tạo bảng kê chi phí.";
            HienThiThongTinDot();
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

        private void buttonLuu_Click(object? sender, EventArgs e)
        {
            if (comboBoxDotDieuTri.SelectedItem is not DotDieuTriOption option || option.MaDotDieuTri <= 0)
            {
                HienThiLoi("Vui lòng chọn đợt điều trị cần lập bảng kê.");
                comboBoxDotDieuTri.Focus();
                return;
            }

            try
            {
                _bangKeChiPhiController.Create(new CreateBangKeChiPhiDto
                {
                    MaDotDieuTri = option.MaDotDieuTri
                });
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
