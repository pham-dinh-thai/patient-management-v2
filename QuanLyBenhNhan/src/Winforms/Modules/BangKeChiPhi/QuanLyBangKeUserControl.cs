using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.src.App.Modules.BangKeChiPhi;
using QuanLyBenhNhan.src.App.Modules.BangKeChiPhi.Dtos;
using QuanLyBenhNhan.Winforms.Common;
using QuanLyBenhNhan.Winforms.Modules.BangKeChiPhi.ReadModels;
using QuanLyBenhNhan.Winforms.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.BangKeChiPhi
{
    public partial class QuanLyBangKeUserControl : UserControl
    {
        private readonly BangKeChiPhiController _bangKeChiPhiController = BangKeChiPhiFactory.CreateController();
        private bool _dangTaiDuLieu;

        public QuanLyBangKeUserControl()
        {
            InitializeComponent();

            dataGridViewBangKe.AutoGenerateColumns = false;
            MaBangKe.DataPropertyName = "MaBangKe";
            MaDotDieuTri.DataPropertyName = "MaDotDieuTri";
            HoTenBenhNhan.DataPropertyName = "HoTenBenhNhan";
            SoCCCD.DataPropertyName = "SoCCCD";
            NgayVao.DataPropertyName = "NgayVao";
            NgayVao.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            NgayRa.DataPropertyName = "NgayRa";
            NgayRa.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            NgayLap.DataPropertyName = "NgayLap";
            NgayLap.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            TongTien.DataPropertyName = "TongTien";
            TongTien.DefaultCellStyle.Format = "N0";
            TongTien.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            TrangThaiBangKe.DataPropertyName = "TrangThaiBangKe";
            dataGridViewBangKe.DefaultCellStyle.NullValue = "";
            dataGridViewBangKe.DataError += (_, e) => e.ThrowException = false;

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
            TrongPhamViBHYT.DataPropertyName = "TrongPhamViBHYTHienThi";
            GiaTranBHYT.DataPropertyName = "GiaTranBHYT";
            GiaTranBHYT.DefaultCellStyle.Format = "N0";
            GiaTranBHYT.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewChiTiet.DefaultCellStyle.NullValue = "";
            dataGridViewChiTiet.DataError += (_, e) => e.ThrowException = false;

            _ = new GridEmptyState(dataGridViewBangKe, "Chưa có bảng kê chi phí. Nhấn \"Lập bảng kê\" để tạo mới.");
            _ = new GridEmptyState(dataGridViewChiTiet, "Chưa có chi tiết cho bảng kê này.");
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (!DesignMode)
            {
                LoadData(null);
            }
        }

        private void LoadData(int? chonMaBangKe)
        {
            try
            {
                _dangTaiDuLieu = true;
                UseWaitCursor = true;
                var danhSach = _bangKeChiPhiController.GetAll()
                    .Select(x => x.ToQuanLyBangKeReadModel())
                    .ToList();

                dataGridViewBangKe.DataSource = danhSach;

                if (danhSach.Count > 0)
                {
                    int viTri = 0;
                    if (chonMaBangKe.HasValue)
                    {
                        int timThay = danhSach.FindIndex(x => x.MaBangKe == chonMaBangKe.Value);
                        if (timThay >= 0)
                        {
                            viTri = timThay;
                        }
                    }

                    dataGridViewBangKe.ClearSelection();
                    dataGridViewBangKe.CurrentCell = dataGridViewBangKe.Rows[viTri].Cells[0];
                    dataGridViewBangKe.Rows[viTri].Selected = true;
                }

                _dangTaiDuLieu = false;
                UseWaitCursor = false;
                LoadChiTiet();
            }
            catch (ArgumentException ex)
            {
                _dangTaiDuLieu = false;
                UseWaitCursor = false;
                MessageBox.Show(ex.Message, "Không tải được danh sách bảng kê");
            }
            catch (SqlException ex)
            {
                _dangTaiDuLieu = false;
                UseWaitCursor = false;
                MessageBox.Show(ex.Message, "Không tải được danh sách bảng kê");
            }
        }

        private void LoadChiTiet()
        {
            var bangKe = LayBangKeDangChon();
            if (bangKe?.MaBangKe is null || bangKe.MaBangKe <= 0)
            {
                dataGridViewChiTiet.DataSource = null;
                return;
            }

            try
            {
                var chiTiet = _bangKeChiPhiController.GetById(bangKe.MaBangKe.Value);
                dataGridViewChiTiet.DataSource = chiTiet?.ChiTiets
                    .Select(x => x.ToChiTietBangKeReadModel())
                    .ToList() ?? new List<ChiTietBangKeReadModel>();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không tải được chi tiết bảng kê");
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Không tải được chi tiết bảng kê");
            }
        }

        private QuanLyBangKeChiPhiReadModel? LayBangKeDangChon()
        {
            return dataGridViewBangKe.CurrentRow?.DataBoundItem as QuanLyBangKeChiPhiReadModel;
        }

        private ChiTietBangKeReadModel? LayChiTietDangChon()
        {
            return dataGridViewChiTiet.CurrentRow?.DataBoundItem as ChiTietBangKeReadModel;
        }

        private void dataGridViewBangKe_SelectionChanged(object? sender, EventArgs e)
        {
            if (_dangTaiDuLieu)
            {
                return;
            }
            LoadChiTiet();
        }

        private void buttonLamMoi_Click(object? sender, EventArgs e)
        {
            LoadData(LayBangKeDangChon()?.MaBangKe);
        }

        private void buttonLapBangKe_Click(object? sender, EventArgs e)
        {
            using var form = new LapBangKeForm();
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                LoadData(null);
            }
        }

        private void buttonThemChiTiet_Click(object? sender, EventArgs e)
        {
            var bangKe = LayBangKeDangChon();
            if (bangKe?.MaBangKe is null)
            {
                MessageBox.Show("Vui lòng chọn bảng kê chi phí", "Thông báo");
                return;
            }
            if (bangKe.DaChot == true)
            {
                MessageBox.Show("Bảng kê đã chốt, không thể thêm chi tiết", "Thông báo");
                return;
            }
            if (bangKe.DaHuy == true)
            {
                MessageBox.Show("Bảng kê đã hủy, không thể thêm chi tiết", "Thông báo");
                return;
            }

            using var form = new ThemChiTietBangKeForm(bangKe.MaBangKe.Value);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                LoadData(bangKe.MaBangKe);
            }
        }

        private void buttonSuaChiTiet_Click(object? sender, EventArgs e)
        {
            var bangKe = LayBangKeDangChon();
            var chiTiet = LayChiTietDangChon();
            if (bangKe?.MaBangKe is null || chiTiet?.MaChiTiet is null)
            {
                MessageBox.Show("Vui lòng chọn bảng kê và chi tiết cần sửa", "Thông báo");
                return;
            }
            if (bangKe.DaChot == true)
            {
                MessageBox.Show("Bảng kê đã chốt, không thể sửa chi tiết", "Thông báo");
                return;
            }
            if (bangKe.DaHuy == true)
            {
                MessageBox.Show("Bảng kê đã hủy, không thể sửa chi tiết", "Thông báo");
                return;
            }

            try
            {
                using var form = new ThemChiTietBangKeForm(bangKe.MaBangKe.Value, chiTiet);
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadData(bangKe.MaBangKe);
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không thể sửa chi tiết bảng kê");
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Không thể sửa chi tiết bảng kê");
            }
        }

        private void buttonXoaChiTiet_Click(object? sender, EventArgs e)
        {
            var bangKe = LayBangKeDangChon();
            var chiTiet = LayChiTietDangChon();
            if (bangKe?.MaBangKe is null || chiTiet?.MaChiTiet is null)
            {
                MessageBox.Show("Vui lòng chọn bảng kê và chi tiết cần xóa", "Thông báo");
                return;
            }
            if (bangKe.DaChot == true)
            {
                MessageBox.Show("Bảng kê đã chốt, không thể xóa chi tiết", "Thông báo");
                return;
            }
            if (bangKe.DaHuy == true)
            {
                MessageBox.Show("Bảng kê đã hủy, không thể xóa chi tiết", "Thông báo");
                return;
            }

            var xacNhan = MessageBox.Show(
                $"Xóa chi tiết \"{chiTiet.TenKhoanMuc}\" khỏi bảng kê #{bangKe.MaBangKe}?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (xacNhan != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _bangKeChiPhiController.DeleteChiTiet(
                    new DeleteChiTietBangKeDto(bangKe.MaBangKe.Value, chiTiet.MaChiTiet.Value));
                LoadData(bangKe.MaBangKe);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không thể xóa chi tiết bảng kê");
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Không thể xóa chi tiết bảng kê");
            }
        }

        private void buttonChot_Click(object? sender, EventArgs e)
        {
            var bangKe = LayBangKeDangChon();
            if (bangKe?.MaBangKe is null)
            {
                MessageBox.Show("Vui lòng chọn bảng kê cần chốt", "Thông báo");
                return;
            }
            if (bangKe.DaChot == true)
            {
                MessageBox.Show("Bảng kê đã được chốt", "Thông báo");
                return;
            }
            if (bangKe.DaHuy == true)
            {
                MessageBox.Show("Bảng kê đã bị hủy", "Thông báo");
                return;
            }

            var xacNhan = MessageBox.Show(
                $"Chốt bảng kê #{bangKe.MaBangKe} với tổng tiền {bangKe.TongTien:N0} đ?\nSau khi chốt sẽ không thể thêm/sửa/xóa chi tiết.",
                "Xác nhận chốt bảng kê", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (xacNhan != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _bangKeChiPhiController.Chot(bangKe.MaBangKe.Value);
                LoadData(bangKe.MaBangKe);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không thể chốt bảng kê");
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Không thể chốt bảng kê");
            }
        }

        private void buttonHuy_Click(object? sender, EventArgs e)
        {
            var bangKe = LayBangKeDangChon();
            if (bangKe?.MaBangKe is null)
            {
                MessageBox.Show("Vui lòng chọn bảng kê cần hủy", "Thông báo");
                return;
            }
            if (bangKe.DaHuy == true)
            {
                MessageBox.Show("Bảng kê đã bị hủy", "Thông báo");
                return;
            }

            var xacNhan = MessageBox.Show(
                $"Hủy bảng kê #{bangKe.MaBangKe} của bệnh nhân {bangKe.HoTenBenhNhan}?",
                "Xác nhận hủy bảng kê", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (xacNhan != DialogResult.Yes)
            {
                return;
            }

            string lyDoHuy = Microsoft.VisualBasic.Interaction.InputBox(
                "Nhập lý do hủy bảng kê chi phí:", "Hủy bảng kê chi phí");
            if (string.IsNullOrWhiteSpace(lyDoHuy))
            {
                return;
            }

            try
            {
                _bangKeChiPhiController.Delete(new DeleteBangKeChiPhiDto(bangKe.MaBangKe.Value, lyDoHuy));
                LoadData(bangKe.MaBangKe);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không thể hủy bảng kê");
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Không thể hủy bảng kê");
            }
        }

        private void buttonIn_Click(object? sender, EventArgs e)
        {
            var bangKe = LayBangKeDangChon();
            if (bangKe?.MaBangKe is null)
            {
                MessageBox.Show("Vui lòng chọn bảng kê cần in", "Thông báo");
                return;
            }

            using var form = new ReportViewerForm(new ReportRequest
            {
                MaBaoCao = ReportCatalog.BangKeChiPhi,
                MaChungTu = bangKe.MaBangKe
            });
            form.ShowDialog(this);
        }
    }
}
