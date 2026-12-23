using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Modules.DotDieuTri;
using QuanLyBenhNhan.src.App.Modules.PhieuThuTamUng;
using QuanLyBenhNhan.src.App.Modules.PhieuThuTamUng.Dtos;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.PhieuThuTamUng
{
    public partial class ThemPhieuThuTamUngForm : Form
    {
        private readonly PhieuThuTamUngController _phieuThuTamUngController = PhieuThuTamUngFactory.CreateController();
        private readonly DotDieuTriController _dotDieuTriController = DotDieuTriFactory.CreateController();

        public ThemPhieuThuTamUngForm()
        {
            InitializeComponent();

            labelTenNguoiThu.Text = LoginSession.Current.HoTenNguoiDung;

            comboBoxHinhThucThanhToan.Items.AddRange(CreatePhieuThuTamUngDto.HinhThucThanhToanHopLe);
            comboBoxHinhThucThanhToan.SelectedIndex = 0;

            LoadCombos();
        }

        private void LoadCombos()
        {
            try
            {
                var dsDot = _dotDieuTriController.GetDangDieuTri()
                    .Select(x => new
                    {
                        x.MaDotDieuTri,
                        TenHienThi = $"#{x.MaDotDieuTri} - {x.BenhNhan?.HoTen} ({x.BenhNhan?.SoCCCD}) - Vào {x.NgayVao:dd/MM/yyyy}"
                    })
                    .ToList();

                comboBoxDotDieuTri.DisplayMember = "TenHienThi";
                comboBoxDotDieuTri.ValueMember = "MaDotDieuTri";
                comboBoxDotDieuTri.DataSource = dsDot;

                buttonLuu.Enabled = dsDot.Count > 0 && LoginSession.Current.MaNguoiDung > 0;
                CapNhatTongTamUng();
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

        private void CapNhatTongTamUng()
        {
            if (comboBoxDotDieuTri.SelectedValue is not int maDotDieuTri)
            {
                labelGiaTriDaTamUng.Text = "0 đ";
                return;
            }

            try
            {
                decimal daTamUng = _phieuThuTamUngController.GetTongTamUng(maDotDieuTri);
                labelGiaTriDaTamUng.Text = $"{daTamUng:N0} đ";
            }
            catch (Exception)
            {
                labelGiaTriDaTamUng.Text = "—";
            }
        }

        private void comboBoxDotDieuTri_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatTongTamUng();
        }

        private void buttonHuy_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonLuu_Click(object sender, EventArgs e)
        {
            if (comboBoxDotDieuTri.SelectedValue is not int maDotDieuTri)
            {
                MessageBox.Show("Vui lòng chọn đợt điều trị cần thu tạm ứng");
                return;
            }

            try
            {
                var dto = new CreatePhieuThuTamUngDto(
                    maDotDieuTri,
                    numericUpDownSoTien.Value,
                    comboBoxHinhThucThanhToan.SelectedItem?.ToString() ?? string.Empty,
                    LoginSession.Current.MaNguoiDung,
                    textBoxGhiChu.Text
                );

                _phieuThuTamUngController.Create(dto);

                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không thể lập phiếu thu");
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Không thể lập phiếu thu");
            }
        }
    }
}
