using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.src.App.Modules.HoaDonVienPhi;
using QuanLyBenhNhan.src.App.Modules.HoaDonVienPhi.Dtos;
using QuanLyBenhNhan.Winforms.Common;
using QuanLyBenhNhan.Winforms.Modules.HoaDonVienPhi.ReadModels;
using QuanLyBenhNhan.Winforms.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.HoaDonVienPhi
{
    public partial class QuanLyHoaDonUserControl : UserControl
    {
        private readonly HoaDonVienPhiController _hoaDonVienPhiController = HoaDonVienPhiFactory.CreateController();
        private bool _dangTaiDuLieu;

        private sealed class TrangThaiOption
        {
            public string? GiaTri { get; init; }
            public string TenHienThi { get; init; } = "";
        }

        public QuanLyHoaDonUserControl()
        {
            InitializeComponent();

            dateTimePickerTu.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dateTimePickerDen.Value = DateTime.Today;

            comboBoxTrangThai.DisplayMember = "TenHienThi";
            comboBoxTrangThai.ValueMember = "GiaTri";
            comboBoxTrangThai.DataSource = new List<TrangThaiOption>
            {
                new() { GiaTri = null, TenHienThi = "Tất cả" },
                new() { GiaTri = "ChuaThanhToan", TenHienThi = "Chưa thanh toán" },
                new() { GiaTri = "ThanhToanMotPhan", TenHienThi = "Thanh toán một phần" },
                new() { GiaTri = "DaThanhToan", TenHienThi = "Đã thanh toán" },
                new() { GiaTri = "DaHuy", TenHienThi = "Đã hủy" }
            };

            dataGridViewHoaDon.AutoGenerateColumns = false;
            MaHoaDon.DataPropertyName = "MaHoaDon";
            MaDotDieuTri.DataPropertyName = "MaDotDieuTri";
            MaBangKe.DataPropertyName = "MaBangKe";
            HoTenBenhNhan.DataPropertyName = "HoTenBenhNhan";
            SoCCCD.DataPropertyName = "SoCCCD";
            NgayTao.DataPropertyName = "NgayTao";
            NgayTao.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            TrangThaiHienThi.DataPropertyName = "TrangThaiHienThi";
            TongChiPhi.DataPropertyName = "TongChiPhi";
            TongChiPhi.DefaultCellStyle.Format = "N0";
            TongChiPhi.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            TienBHYTTra.DataPropertyName = "TienBHYTTra";
            TienBHYTTra.DefaultCellStyle.Format = "N0";
            TienBHYTTra.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            BenhNhanTra.DataPropertyName = "BenhNhanTra";
            BenhNhanTra.DefaultCellStyle.Format = "N0";
            BenhNhanTra.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            DaTamUng.DataPropertyName = "DaTamUng";
            DaTamUng.DefaultCellStyle.Format = "N0";
            DaTamUng.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            ConNo.DataPropertyName = "ConNo";
            ConNo.DefaultCellStyle.Format = "N0";
            ConNo.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            SoTienDaThanhToan.DataPropertyName = "SoTienDaThanhToan";
            SoTienDaThanhToan.DefaultCellStyle.Format = "N0";
            SoTienDaThanhToan.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            DaThanhToan.DataPropertyName = "DaThanhToan";
            DaHuy.DataPropertyName = "DaHuy";
            dataGridViewHoaDon.DefaultCellStyle.NullValue = "";
            dataGridViewHoaDon.DataError += (_, e) => e.ThrowException = false;

            dataGridViewChiTiet.AutoGenerateColumns = false;
            TenKhoanMuc.DataPropertyName = "TenKhoanMuc";
            DonViTinh.DataPropertyName = "DonViTinh";
            SoLuong.DataPropertyName = "SoLuong";
            SoLuong.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            DonGia.DataPropertyName = "DonGia";
            DonGia.DefaultCellStyle.Format = "N0";
            DonGia.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            ThanhTien.DataPropertyName = "ThanhTien";
            ThanhTien.DefaultCellStyle.Format = "N0";
            ThanhTien.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            TrongPhamViBHYTHienThi.DataPropertyName = "TrongPhamViBHYTHienThi";
            GiaTranBHYT.DataPropertyName = "GiaTranBHYT";
            GiaTranBHYT.DefaultCellStyle.Format = "N0";
            GiaTranBHYT.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewChiTiet.DefaultCellStyle.NullValue = "";
            dataGridViewChiTiet.DataError += (_, e) => e.ThrowException = false;

            _ = new GridEmptyState(dataGridViewHoaDon, "Chưa có hóa đơn viện phí. Nhấn \"Lập hóa đơn\" để tạo mới.");
            _ = new GridEmptyState(dataGridViewChiTiet, "Chưa có chi tiết hóa đơn.");
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (!DesignMode)
            {
                LoadData(null);
            }
        }

        private string? LayTrangThaiDangChon()
        {
            return (comboBoxTrangThai.SelectedItem as TrangThaiOption)?.GiaTri;
        }

        private void LoadData(int? chonMaHoaDon)
        {
            try
            {
                _dangTaiDuLieu = true;
                UseWaitCursor = true;
                DateTime from = dateTimePickerTu.Value.Date;
                DateTime to = dateTimePickerDen.Value.Date;
                if (from > to)
                {
                    _dangTaiDuLieu = false;
                    UseWaitCursor = false;
                    MessageBox.Show("Từ ngày không được lớn hơn đến ngày", "Thông báo");
                    return;
                }

                var danhSach = _hoaDonVienPhiController.GetAll(null, from, to, LayTrangThaiDangChon())
                    .Select(x => x.ToQuanLyHoaDonReadModel())
                    .ToList();

                dataGridViewHoaDon.DataSource = danhSach;

                if (danhSach.Count > 0)
                {
                    int viTri = 0;
                    if (chonMaHoaDon.HasValue)
                    {
                        int timThay = danhSach.FindIndex(x => x.MaHoaDon == chonMaHoaDon.Value);
                        if (timThay >= 0)
                        {
                            viTri = timThay;
                        }
                    }

                    dataGridViewHoaDon.ClearSelection();
                    dataGridViewHoaDon.CurrentCell = dataGridViewHoaDon.Rows[viTri].Cells[0];
                    dataGridViewHoaDon.Rows[viTri].Selected = true;
                }

                _dangTaiDuLieu = false;
                UseWaitCursor = false;
                LoadChiTiet();
            }
            catch (ArgumentException ex)
            {
                _dangTaiDuLieu = false;
                UseWaitCursor = false;
                MessageBox.Show(ex.Message, "Không tải được danh sách hóa đơn");
            }
            catch (SqlException ex)
            {
                _dangTaiDuLieu = false;
                UseWaitCursor = false;
                MessageBox.Show(ex.Message, "Không tải được danh sách hóa đơn");
            }
        }

        private void LoadChiTiet()
        {
            var hoaDon = LayHoaDonDangChon();
            if (hoaDon?.MaHoaDon is null || hoaDon.MaHoaDon <= 0)
            {
                dataGridViewChiTiet.DataSource = null;
                return;
            }

            try
            {
                var chiTiet = _hoaDonVienPhiController.GetById(hoaDon.MaHoaDon.Value);
                dataGridViewChiTiet.DataSource = chiTiet?.ChiTiets
                    .Select(x => x.ToChiTietHoaDonReadModel())
                    .ToList() ?? new List<ChiTietHoaDonReadModel>();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không tải được chi tiết hóa đơn");
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Không tải được chi tiết hóa đơn");
            }
        }

        private QuanLyHoaDonReadModel? LayHoaDonDangChon()
        {
            return dataGridViewHoaDon.CurrentRow?.DataBoundItem as QuanLyHoaDonReadModel;
        }

        private void dataGridViewHoaDon_SelectionChanged(object? sender, EventArgs e)
        {
            if (_dangTaiDuLieu)
            {
                return;
            }
            LoadChiTiet();
        }

        private void buttonLoc_Click(object? sender, EventArgs e)
        {
            LoadData(LayHoaDonDangChon()?.MaHoaDon);
        }

        private void buttonLamMoi_Click(object? sender, EventArgs e)
        {
            LoadData(LayHoaDonDangChon()?.MaHoaDon);
        }

        private void buttonLapHoaDon_Click(object? sender, EventArgs e)
        {
            using var form = new LapHoaDonForm();
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                LoadData(null);
            }
        }

        private void buttonThanhToan_Click(object? sender, EventArgs e)
        {
            var hoaDon = LayHoaDonDangChon();
            if (hoaDon?.MaHoaDon is null)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần thanh toán", "Thông báo");
                return;
            }
            if (hoaDon.DaHuy)
            {
                MessageBox.Show("Hóa đơn đã bị hủy", "Thông báo");
                return;
            }
            if (hoaDon.DaThanhToan || hoaDon.ConNo <= 0)
            {
                MessageBox.Show("Hóa đơn đã được thanh toán đủ", "Thông báo");
                return;
            }

            using var form = new ThanhToanHoaDonForm(hoaDon);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                LoadData(hoaDon.MaHoaDon);
            }
        }

        private void buttonHuyHoaDon_Click(object? sender, EventArgs e)
        {
            var hoaDon = LayHoaDonDangChon();
            if (hoaDon?.MaHoaDon is null)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần hủy", "Thông báo");
                return;
            }
            if (hoaDon.DaHuy)
            {
                MessageBox.Show("Hóa đơn đã bị hủy", "Thông báo");
                return;
            }
            if (hoaDon.SoTienDaThanhToan > 0)
            {
                MessageBox.Show("Không thể hủy hóa đơn vì đã thu tiền", "Thông báo");
                return;
            }

            var xacNhan = MessageBox.Show(
                $"Hủy hóa đơn #{hoaDon.MaHoaDon} của bệnh nhân {hoaDon.HoTenBenhNhan}?",
                "Xác nhận hủy hóa đơn", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (xacNhan != DialogResult.Yes)
            {
                return;
            }

            string lyDoHuy = Microsoft.VisualBasic.Interaction.InputBox(
                "Nhập lý do hủy hóa đơn viện phí:", "Hủy hóa đơn viện phí");
            if (string.IsNullOrWhiteSpace(lyDoHuy))
            {
                return;
            }

            try
            {
                _hoaDonVienPhiController.Delete(new DeleteHoaDonVienPhiDto(hoaDon.MaHoaDon.Value, lyDoHuy));
                LoadData(hoaDon.MaHoaDon);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không thể hủy hóa đơn");
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Không thể hủy hóa đơn");
            }
        }

        private void buttonInHoaDon_Click(object? sender, EventArgs e)
        {
            var hoaDon = LayHoaDonDangChon();
            if (hoaDon?.MaHoaDon is null)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần in", "Thông báo");
                return;
            }

            using var form = new ReportViewerForm(new ReportRequest
            {
                MaBaoCao = ReportCatalog.HoaDonVienPhi,
                MaChungTu = hoaDon.MaHoaDon
            });
            form.ShowDialog(this);
        }

        private void dataGridViewChiTiet_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
