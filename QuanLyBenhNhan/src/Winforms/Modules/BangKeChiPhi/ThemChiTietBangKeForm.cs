using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.src.App.Modules.BangKeChiPhi;
using QuanLyBenhNhan.src.App.Modules.BangKeChiPhi.Dtos;
using QuanLyBenhNhan.src.App.Modules.DichVu;
using QuanLyBenhNhan.Winforms.Modules.BangKeChiPhi.ReadModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.BangKeChiPhi
{
    public partial class ThemChiTietBangKeForm : Form
    {
        private readonly BangKeChiPhiController _bangKeChiPhiController = BangKeChiPhiFactory.CreateController();
        private readonly DichVuController _dichVuController = DichVuFactory.CreateController();
        private readonly int _maBangKe;
        private readonly ChiTietBangKeReadModel? _chiTiet;
        private readonly bool _dangSua;

        private sealed class DichVuOption
        {
            public int? MaDichVu { get; init; }
            public string TenHienThi { get; init; } = "";
            public DichVuModel? DichVu { get; init; }
        }

        public ThemChiTietBangKeForm(int maBangKe, ChiTietBangKeReadModel? chiTiet = null)
        {
            _maBangKe = maBangKe;
            _chiTiet = chiTiet;
            _dangSua = chiTiet is not null;

            InitializeComponent();

            Text = _dangSua ? "Sửa chi tiết bảng kê" : "Thêm chi tiết bảng kê";
            labelTitle.Text = _dangSua ? "Sửa chi tiết bảng kê" : "Thêm chi tiết bảng kê";
            buttonLuu.Text = "Lưu";

            if (_dangSua)
            {
                NapDuLieuSua();
            }

            LoadDichVu();
        }

        private void NapDuLieuSua()
        {
            textBoxTenKhoanMuc.Text = _chiTiet?.TenKhoanMuc ?? "";
            textBoxDonViTinh.Text = _chiTiet?.DonViTinh ?? "";
            numericUpDownSoLuong.Value = Math.Clamp(_chiTiet?.SoLuong ?? 1, 1, 100000);
            numericUpDownDonGia.Value = Math.Clamp(_chiTiet?.DonGia ?? 0m, 0m, numericUpDownDonGia.Maximum);
            checkBoxTrongPhamViBHYT.Checked = _chiTiet?.TrongPhamViBHYT == true;
            if (_chiTiet?.GiaTranBHYT.HasValue == true)
            {
                checkBoxGiaTranBHYT.Checked = true;
                numericUpDownGiaTranBHYT.Value = Math.Clamp(
                    _chiTiet.GiaTranBHYT.Value, 0m, numericUpDownGiaTranBHYT.Maximum);
            }
        }

        private void LoadDichVu()
        {
            try
            {
                var dsDichVu = _dichVuController.GetAll()
                    .Select(x => new DichVuOption
                    {
                        MaDichVu = x.MaDichVu,
                        TenHienThi = $"#{x.MaDichVu} - {x.TenDichVu} - {x.DonGia:N0} đ"
                            + (x.TrongPhamViBHYT == true ? " (BHYT)" : ""),
                        DichVu = x
                    })
                    .ToList();

                var dsHienThi = new List<DichVuOption>();
                if (_dangSua)
                {
                    dsHienThi.Add(new DichVuOption
                    {
                        MaDichVu = _chiTiet?.MaDichVu,
                        TenHienThi = "(Giữ nguyên dịch vụ của chi tiết)",
                        DichVu = null
                    });
                }
                else
                {
                    if (dsDichVu.Count == 0)
                    {
                        dsHienThi.Add(new DichVuOption
                        {
                            MaDichVu = null,
                            TenHienThi = "(Chưa có dịch vụ - nhập thủ công)",
                            DichVu = null
                        });
                    }
                    dsHienThi.AddRange(dsDichVu);
                }

                comboBoxDichVu.DisplayMember = "TenHienThi";
                comboBoxDichVu.ValueMember = "MaDichVu";
                comboBoxDichVu.DataSource = dsHienThi;
                comboBoxDichVu.SelectedIndex = 0;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không tải được danh sách dịch vụ");
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Không tải được danh sách dịch vụ");
            }
        }

        private void comboBoxDichVu_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (comboBoxDichVu.SelectedItem is not DichVuOption { DichVu: not null } option)
            {
                return;
            }

            var dichVu = option.DichVu;
            textBoxTenKhoanMuc.Text = dichVu.TenDichVu ?? "";
            textBoxDonViTinh.Text = dichVu.DonViTinh ?? "";
            numericUpDownDonGia.Value = Math.Clamp(dichVu.DonGia ?? 0m, 0m, numericUpDownDonGia.Maximum);
            checkBoxTrongPhamViBHYT.Checked = dichVu.TrongPhamViBHYT == true;
        }

        private void checkBoxGiaTranBHYT_CheckedChanged(object? sender, EventArgs e)
        {
            numericUpDownGiaTranBHYT.Enabled = checkBoxGiaTranBHYT.Checked;
        }

        private void buttonHuy_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void buttonLuu_Click(object? sender, EventArgs e)
        {
            labelThongBao.Text = string.Empty;

            try
            {
                string tenKhoanMuc = textBoxTenKhoanMuc.Text.Trim();
                string? donViTinh = string.IsNullOrWhiteSpace(textBoxDonViTinh.Text)
                    ? null : textBoxDonViTinh.Text.Trim();
                int soLuong = (int)numericUpDownSoLuong.Value;
                decimal donGia = numericUpDownDonGia.Value;
                bool trongPhamViBHYT = checkBoxTrongPhamViBHYT.Checked;
                decimal? giaTranBHYT = checkBoxGiaTranBHYT.Checked
                    ? numericUpDownGiaTranBHYT.Value : null;

                if (!_dangSua)
                {
                    int? maDichVu = (comboBoxDichVu.SelectedItem as DichVuOption)?.MaDichVu;
                    var dto = new AddChiTiettBangKeDto(
                        _maBangKe,
                        tenKhoanMuc,
                        soLuong,
                        donGia,
                        trongPhamViBHYT,
                        maDichVu,
                        donViTinh,
                        giaTranBHYT
                    );
                    _bangKeChiPhiController.AddChiTiet(dto);
                }
                else
                {
                    int maChiTiet = _chiTiet?.MaChiTiet ?? 0;
                    var dto = new UpdateChiTietBangKeDto(
                        maChiTiet,
                        tenKhoanMuc,
                        soLuong,
                        donGia,
                        trongPhamViBHYT,
                        donViTinh,
                        giaTranBHYT
                    );
                    _bangKeChiPhiController.UpdateChiTiet(_maBangKe, dto);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ArgumentException ex)
            {
                labelThongBao.Text = ex.Message;
            }
            catch (SqlException ex)
            {
                labelThongBao.Text = ex.Message;
            }
        }
    }
}
