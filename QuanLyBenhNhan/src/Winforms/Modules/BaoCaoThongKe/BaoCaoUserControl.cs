using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.src.App.Modules.BaoCaoThongKe;
using QuanLyBenhNhan.src.App.Modules.Khoa;
using QuanLyBenhNhan.Winforms.Common;
using QuanLyBenhNhan.Winforms.Modules.BaoCaoThongKe.ReadModels;
using QuanLyBenhNhan.Winforms.Reports;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.BaoCaoThongKe
{
    public partial class BaoCaoUserControl : UserControl
    {
        private const string MaLoaiNhapVien = "NHAP_VIEN";
        private const string MaLoaiXuatVien = "XUAT_VIEN";
        private const string MaLoaiThuVienPhi = "THU_VIEN_PHI";
        private const string MaLoaiCongSuatGiuong = "CONG_SUAT_GIUONG";

        private readonly BaoCaoThongKeController _baoCaoThongKeController = BaoCaoThongKeFactory.CreateController();
        private readonly ReportService _reportService = ReportFactory.CreateService();
        private bool _daKhoiTao;
        private bool _dangTaiDuLieu;

        private sealed class LoaiBaoCaoOption
        {
            public string MaLoai { get; init; } = "";
            public string TenHienThi { get; init; } = "";
        }

        private sealed class KhoaOption
        {
            public int? MaKhoa { get; init; }
            public string TenKhoa { get; init; } = "";
        }

        public BaoCaoUserControl()
        {
            InitializeComponent();

            dateTimePickerTu.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dateTimePickerDen.Value = DateTime.Today;

            comboBoxLoaiBaoCao.DisplayMember = "TenHienThi";
            comboBoxLoaiBaoCao.ValueMember = "MaLoai";
            comboBoxLoaiBaoCao.DataSource = new List<LoaiBaoCaoOption>
            {
                new() { MaLoai = MaLoaiNhapVien, TenHienThi = "Báo cáo nhập viện" },
                new() { MaLoai = MaLoaiXuatVien, TenHienThi = "Báo cáo xuất viện" },
                new() { MaLoai = MaLoaiThuVienPhi, TenHienThi = "Báo cáo thu viện phí" },
                new() { MaLoai = MaLoaiCongSuatGiuong, TenHienThi = "Báo cáo công suất giường" }
            };

            dataGridViewKetQua.AutoGenerateColumns = false;
            dataGridViewKetQua.DefaultCellStyle.NullValue = "";
            dataGridViewKetQua.DataError += (_, e) => e.ThrowException = false;
            _ = new GridEmptyState(dataGridViewKetQua, "Không có dữ liệu trong khoảng thời gian đã chọn.");
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (DesignMode)
            {
                return;
            }

            _dangTaiDuLieu = true;
            LoadKhoa();
            _dangTaiDuLieu = false;
            CapNhatBoLoc();
            LoadDuLieu();
            _daKhoiTao = true;
        }

        private void LoadKhoa()
        {
            try
            {
                var danhSachKhoa = KhoaFactory.CreateController().GetAll()
                    .Select(x => new KhoaOption
                    {
                        MaKhoa = x.MaKhoa,
                        TenKhoa = x.TenKhoa ?? ""
                    })
                    .OrderBy(x => x.TenKhoa)
                    .ToList();

                var options = new List<KhoaOption>
                {
                    new() { MaKhoa = null, TenKhoa = "Tất cả khoa" }
                };
                options.AddRange(danhSachKhoa);

                comboBoxKhoa.DisplayMember = "TenKhoa";
                comboBoxKhoa.ValueMember = "MaKhoa";
                comboBoxKhoa.DataSource = options;
                comboBoxKhoa.SelectedIndex = 0;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không tải được danh sách khoa");
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Không tải được danh sách khoa");
            }
        }

        private string LayMaLoaiDangChon()
        {
            return (comboBoxLoaiBaoCao.SelectedItem as LoaiBaoCaoOption)?.MaLoai ?? MaLoaiNhapVien;
        }

        private KhoaOption? LayKhoaDangChon()
        {
            return comboBoxKhoa.SelectedItem as KhoaOption;
        }

        private int? LayMaKhoaDangChon()
        {
            return LayMaLoaiDangChon() == MaLoaiThuVienPhi ? null : LayKhoaDangChon()?.MaKhoa;
        }

        private void CapNhatBoLoc()
        {
            bool laThuVienPhi = LayMaLoaiDangChon() == MaLoaiThuVienPhi;
            comboBoxKhoa.Enabled = !laThuVienPhi;
        }

        private bool KiemTraKhoangNgay()
        {
            if (dateTimePickerTu.Value.Date > dateTimePickerDen.Value.Date)
            {
                MessageBox.Show("Từ ngày không được lớn hơn đến ngày", "Thông báo");
                return false;
            }

            return true;
        }

        private void LoadDuLieu()
        {
            if (!KiemTraKhoangNgay())
            {
                return;
            }

            DateTime from = dateTimePickerTu.Value.Date;
            DateTime to = dateTimePickerDen.Value.Date;
            string maLoai = LayMaLoaiDangChon();
            int? maKhoa = LayMaKhoaDangChon();

            try
            {
                _dangTaiDuLieu = true;
                UseWaitCursor = true;
                CauHinhCot(maLoai);

                switch (maLoai)
                {
                    case MaLoaiNhapVien:
                    {
                        var items = _baoCaoThongKeController
                            .GetBaoCaoNhapVien(new BaoCaoKhoaFilterDto(from, to, maKhoa))
                            .Select(x => x.ToReadModel())
                            .ToList();
                        dataGridViewKetQua.DataSource = items;
                        labelKetQua.Text = $"Báo cáo nhập viện: {items.Count} khoa";
                        break;
                    }
                    case MaLoaiXuatVien:
                    {
                        var items = _baoCaoThongKeController
                            .GetBaoCaoXuatVien(new BaoCaoKhoaFilterDto(from, to, maKhoa))
                            .Select(x => x.ToReadModel())
                            .ToList();
                        dataGridViewKetQua.DataSource = items;
                        labelKetQua.Text = $"Báo cáo xuất viện: {items.Count} dòng";
                        break;
                    }
                    case MaLoaiThuVienPhi:
                    {
                        var items = _baoCaoThongKeController
                            .GetBaoCaoThuVienPhi(new BaoCaoThoiGianFilterDto(from, to))
                            .Select(x => x.ToReadModel())
                            .ToList();
                        dataGridViewKetQua.DataSource = items;
                        labelKetQua.Text = $"Báo cáo thu viện phí: {items.Count} tháng";
                        break;
                    }
                    case MaLoaiCongSuatGiuong:
                    {
                        var items = _baoCaoThongKeController
                            .GetBaoCaoCongSuatGiuong(new BaoCaoKhoaFilterDto(from, to, maKhoa))
                            .Select(x => x.ToReadModel())
                            .ToList();
                        dataGridViewKetQua.DataSource = items;
                        labelKetQua.Text = $"Báo cáo công suất giường: {items.Count} khoa";
                        break;
                    }
                }
            }
            catch (ArgumentException ex)
            {
                dataGridViewKetQua.DataSource = null;
                labelKetQua.Text = "Không tải được báo cáo";
                MessageBox.Show(ex.Message, "Không tải được báo cáo");
            }
            catch (SqlException ex)
            {
                dataGridViewKetQua.DataSource = null;
                labelKetQua.Text = "Không tải được báo cáo";
                MessageBox.Show(ex.Message, "Không tải được báo cáo");
            }
            finally
            {
                _dangTaiDuLieu = false;
                UseWaitCursor = false;
            }
        }

        private void CauHinhCot(string maLoai)
        {
            dataGridViewKetQua.DataSource = null;
            dataGridViewKetQua.Columns.Clear();

            switch (maLoai)
            {
                case MaLoaiNhapVien:
                    ThemCot("TenKhoa", "Khoa", fillWeight: 220);
                    ThemCot("SoLuotNhapVien", "Số lượt nhập viện", "N0", canPhai: true);
                    ThemCot("SoBenhNhan", "Số bệnh nhân", "N0", canPhai: true);
                    break;
                case MaLoaiXuatVien:
                    ThemCot("TenKhoa", "Khoa", fillWeight: 220);
                    ThemCot("ThoiGian", "Tháng/Năm", fillWeight: 110);
                    ThemCot("SoLuotXuatVien", "Số lượt xuất viện", "N0", canPhai: true);
                    break;
                case MaLoaiThuVienPhi:
                    ThemCot("ThoiGian", "Tháng/Năm", fillWeight: 90);
                    ThemCot("SoHoaDon", "Số hóa đơn", "N0", canPhai: true, fillWeight: 80);
                    ThemCot("TongChiPhi", "Tổng chi phí", "N0", canPhai: true);
                    ThemCot("TienBHYTTra", "BHYT trả", "N0", canPhai: true);
                    ThemCot("BenhNhanTra", "Bệnh nhân trả", "N0", canPhai: true);
                    ThemCot("DaTamUng", "Đã tạm ứng", "N0", canPhai: true);
                    ThemCot("SoTienDaThanhToan", "Đã thanh toán", "N0", canPhai: true);
                    ThemCot("ConNo", "Còn nợ", "N0", canPhai: true);
                    break;
                case MaLoaiCongSuatGiuong:
                    ThemCot("TenKhoa", "Khoa", fillWeight: 200);
                    ThemCot("SoGiuongHoatDong", "Số giường hoạt động", "N0", canPhai: true);
                    ThemCot("SoNgay", "Số ngày", "N0", canPhai: true, fillWeight: 70);
                    ThemCot("TongNgayGiuong", "Tổng ngày-giường", "N0", canPhai: true);
                    ThemCot("NgayGiuongSuDung", "Ngày-giường sử dụng", "N0", canPhai: true);
                    ThemCot("TyLeSuDung", "Tỷ lệ sử dụng (%)", "N2", canPhai: true);
                    break;
            }
        }

        private void ThemCot(
            string dataPropertyName,
            string headerText,
            string? format = null,
            bool canPhai = false,
            float fillWeight = 100)
        {
            var cot = new DataGridViewTextBoxColumn
            {
                Name = dataPropertyName,
                DataPropertyName = dataPropertyName,
                HeaderText = headerText,
                ReadOnly = true,
                FillWeight = fillWeight,
                MinimumWidth = 70,
                SortMode = DataGridViewColumnSortMode.Automatic
            };

            if (!string.IsNullOrWhiteSpace(format))
            {
                cot.DefaultCellStyle.Format = format;
            }

            if (canPhai)
            {
                cot.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            dataGridViewKetQua.Columns.Add(cot);
        }

        private static string LayMaBaoCaoCatalog(string maLoai)
        {
            return maLoai switch
            {
                MaLoaiNhapVien => ReportCatalog.BaoCaoNhapVien,
                MaLoaiXuatVien => ReportCatalog.BaoCaoXuatVien,
                MaLoaiThuVienPhi => ReportCatalog.BaoCaoThuVienPhi,
                MaLoaiCongSuatGiuong => ReportCatalog.BaoCaoCongSuatGiuong,
                _ => throw new InvalidOperationException("Chưa chọn loại báo cáo")
            };
        }

        private ReportRequest TaoYeuCauBaoCao()
        {
            string maLoai = LayMaLoaiDangChon();
            var khoa = LayKhoaDangChon();
            bool laThuVienPhi = maLoai == MaLoaiThuVienPhi;

            return new ReportRequest
            {
                MaBaoCao = LayMaBaoCaoCatalog(maLoai),
                From = dateTimePickerTu.Value.Date,
                To = dateTimePickerDen.Value.Date,
                MaKhoa = laThuVienPhi ? null : khoa?.MaKhoa,
                TenKhoa = laThuVienPhi || khoa?.MaKhoa is null ? null : khoa.TenKhoa
            };
        }

        private void comboBoxLoaiBaoCao_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!_daKhoiTao || _dangTaiDuLieu)
            {
                return;
            }

            CapNhatBoLoc();
            LoadDuLieu();
        }

        private void comboBoxKhoa_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!_daKhoiTao || _dangTaiDuLieu)
            {
                return;
            }

            LoadDuLieu();
        }

        private void dateTimePickerTu_ValueChanged(object? sender, EventArgs e)
        {
            if (!_daKhoiTao || _dangTaiDuLieu)
            {
                return;
            }

            LoadDuLieu();
        }

        private void dateTimePickerDen_ValueChanged(object? sender, EventArgs e)
        {
            if (!_daKhoiTao || _dangTaiDuLieu)
            {
                return;
            }

            LoadDuLieu();
        }

        private void buttonTaiLai_Click(object? sender, EventArgs e)
        {
            LoadDuLieu();
        }

        private void buttonXemBaoCao_Click(object? sender, EventArgs e)
        {
            if (!KiemTraKhoangNgay())
            {
                return;
            }

            try
            {
                using var form = new ReportViewerForm(TaoYeuCauBaoCao());
                form.ShowDialog(this);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không thể mở báo cáo");
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Không thể mở báo cáo");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể mở báo cáo");
            }
        }

        private void buttonXuatPdf_Click(object? sender, EventArgs e)
        {
            if (!KiemTraKhoangNgay())
            {
                return;
            }

            using SaveFileDialog dialog = TaoSaveDialog("PDF (*.pdf)|*.pdf", ".pdf", "Lưu báo cáo PDF");
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                _reportService.ExportPdf(TaoYeuCauBaoCao(), dialog.FileName);
                MessageBox.Show($"Đã xuất file PDF:\n{dialog.FileName}", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không thể xuất PDF", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Không thể xuất PDF", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Không thể xuất PDF", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (IOException ex)
            {
                MessageBox.Show(ex.Message, "Không thể xuất PDF", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Không thể xuất PDF", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể xuất PDF", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void buttonXuatExcel_Click(object? sender, EventArgs e)
        {
            if (!KiemTraKhoangNgay())
            {
                return;
            }

            using SaveFileDialog dialog = TaoSaveDialog("Excel (*.xlsx)|*.xlsx", ".xlsx", "Lưu báo cáo Excel");
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                _reportService.ExportExcel(TaoYeuCauBaoCao(), dialog.FileName);
                MessageBox.Show($"Đã xuất file Excel:\n{dialog.FileName}", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không thể xuất Excel", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Không thể xuất Excel", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Không thể xuất Excel", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (IOException ex)
            {
                MessageBox.Show(ex.Message, "Không thể xuất Excel", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Không thể xuất Excel", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể xuất Excel", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private SaveFileDialog TaoSaveDialog(string filter, string extension, string title)
        {
            string tenBaoCao = (comboBoxLoaiBaoCao.SelectedItem as LoaiBaoCaoOption)?.TenHienThi ?? "BaoCao";
            string tenFile = $"{tenBaoCao}_{DateTime.Now:yyyyMMdd_HHmmss}";
            foreach (char c in Path.GetInvalidFileNameChars())
            {
                tenFile = tenFile.Replace(c, '_');
            }

            return new SaveFileDialog
            {
                Filter = filter,
                DefaultExt = extension.TrimStart('.'),
                AddExtension = true,
                OverwritePrompt = true,
                FileName = tenFile + extension,
                Title = title
            };
        }
    }
}
