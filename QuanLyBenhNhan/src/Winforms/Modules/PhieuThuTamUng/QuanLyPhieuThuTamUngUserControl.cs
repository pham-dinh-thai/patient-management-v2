using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.src.App.Modules.PhieuThuTamUng;
using QuanLyBenhNhan.src.App.Modules.PhieuThuTamUng.Dtos;
using QuanLyBenhNhan.Winforms.Common;
using QuanLyBenhNhan.Winforms.Modules.PhieuThuTamUng.ReadModels;
using QuanLyBenhNhan.Winforms.Reports;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.PhieuThuTamUng
{
    public partial class QuanLyPhieuThuTamUngUserControl : UserControl
    {
        private readonly PhieuThuTamUngController _phieuThuTamUngController = PhieuThuTamUngFactory.CreateController();

        public QuanLyPhieuThuTamUngUserControl()
        {
            InitializeComponent();

            dataGridViewPhieuThuTamUng.AutoGenerateColumns = false;
            MaPhieuThu.DataPropertyName = "MaPhieuThu";
            MaDotDieuTri.DataPropertyName = "MaDotDieuTri";
            HoTenBenhNhan.DataPropertyName = "HoTenBenhNhan";
            SoTien.DataPropertyName = "SoTien";
            SoTien.DefaultCellStyle.Format = "N0";
            SoTien.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            HinhThucThanhToan.DataPropertyName = "HinhThucThanhToan";
            NgayThu.DataPropertyName = "NgayThu";
            NgayThu.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            HoTenNguoiThu.DataPropertyName = "HoTenNguoiThu";
            TrangThai.DataPropertyName = "TrangThai";
            DaHuy.DataPropertyName = "DaHuy";
            DaHuy.Visible = false;

            dataGridViewPhieuThuTamUng.DefaultCellStyle.NullValue = "null";
            dataGridViewPhieuThuTamUng.AllowUserToAddRows = false;
            dataGridViewPhieuThuTamUng.DataError += (_, e) => e.ThrowException = false;
            _ = new GridEmptyState(dataGridViewPhieuThuTamUng, "Chưa có phiếu thu tạm ứng phù hợp.");
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (!DesignMode)
            {
                LoadData(null);
            }
        }

        private void LoadData(string? tuKhoa)
        {
            try
            {
                UseWaitCursor = true;
                dataGridViewPhieuThuTamUng.DataSource = _phieuThuTamUngController.GetAll(tuKhoa)
                    .Select(x => x.ToQuanLyPhieuThuTamUngReadModel())
                    .ToList();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không tải được danh sách phiếu thu tạm ứng");
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Không tải được danh sách phiếu thu tạm ứng");
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        private void TaiLaiDanhSach()
        {
            LoadData(textTimKiem.Text);
        }

        private void buttonTimKiem_Click(object sender, EventArgs e)
        {
            TaiLaiDanhSach();
        }

        private void buttonInPhieuThu_Click(object sender, EventArgs e)
        {
            if (dataGridViewPhieuThuTamUng.CurrentRow?.DataBoundItem is not QuanLyPhieuThuTamUngReadModel phieu
                || phieu.MaPhieuThu is null or <= 0)
            {
                MessageBox.Show("Vui lòng chọn phiếu thu tạm ứng cần in", "Thông báo");
                return;
            }

            using var form = new ReportViewerForm(new ReportRequest
            {
                MaBaoCao = ReportCatalog.PhieuThuTamUng,
                MaChungTu = phieu.MaPhieuThu
            });
            form.ShowDialog(this);
        }

        private void textTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TaiLaiDanhSach();
                e.SuppressKeyPress = true;
            }
        }

        private void buttonThemPhieuThu_Click(object sender, EventArgs e)
        {
            using var form = new ThemPhieuThuTamUngForm();

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                TaiLaiDanhSach();
            }
        }

        private void buttonXemPhieuThu_Click(object sender, EventArgs e)
        {
            if (dataGridViewPhieuThuTamUng.CurrentRow?.DataBoundItem is not QuanLyPhieuThuTamUngReadModel phieu)
            {
                return;
            }

            try
            {
                var chiTiet = _phieuThuTamUngController.GetById(phieu.MaPhieuThu ?? 0);
                if (chiTiet is null)
                {
                    MessageBox.Show("Không tìm thấy phiếu thu tạm ứng", "Thông báo");
                    return;
                }

                var ct = chiTiet.ToChiTietPhieuThuTamUngReadModel();
                string noiDung =
                    $"Mã phiếu: #{ct.MaPhieuThu}\n" +
                    $"Đợt điều trị: #{ct.MaDotDieuTri} (phiếu nhập #{ct.MaPhieuNhap})\n" +
                    $"Bệnh nhân: {ct.HoTenBenhNhan} - {ct.SoCCCD}\n" +
                    $"Ngày vào viện: {ct.NgayVao:dd/MM/yyyy}\n" +
                    $"Số tiền thu: {ct.SoTien:N0} đ\n" +
                    $"Hình thức thanh toán: {ct.HinhThucThanhToan}\n" +
                    $"Ngày thu: {ct.NgayThu:dd/MM/yyyy HH:mm}\n" +
                    $"Người thu: {ct.HoTenNguoiThu}\n" +
                    $"Ghi chú: {(string.IsNullOrEmpty(ct.GhiChu) ? "(không có)" : ct.GhiChu)}\n" +
                    (ct.DaHuy == true
                        ? $"Trạng thái: Đã huỷ lúc {ct.DaHuyVaoThoiDiem:dd/MM/yyyy HH:mm} - Lý do: {ct.LyDoHuy}"
                        : "Trạng thái: Còn hiệu lực");

                MessageBox.Show(noiDung, $"Chi tiết phiếu thu tạm ứng #{ct.MaPhieuThu}");
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không thể xem phiếu");
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Không thể xem phiếu");
            }
        }

        private void buttonHuyPhieuThu_Click(object sender, EventArgs e)
        {
            if (dataGridViewPhieuThuTamUng.CurrentRow?.DataBoundItem is not QuanLyPhieuThuTamUngReadModel phieu)
            {
                return;
            }

            if (phieu.DaHuy == true)
            {
                MessageBox.Show("Phiếu thu này đã bị huỷ", "Thông báo");
                return;
            }

            var xacNhan = MessageBox.Show(
                $"Huỷ phiếu thu tạm ứng #{phieu.MaPhieuThu} ({phieu.SoTien:N0} đ) của bệnh nhân {phieu.HoTenBenhNhan}?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (xacNhan != DialogResult.Yes)
            {
                return;
            }

            string lyDoHuy = Microsoft.VisualBasic.Interaction.InputBox(
                "Nhập lý do huỷ phiếu thu tạm ứng:", "Huỷ phiếu thu tạm ứng");

            if (string.IsNullOrWhiteSpace(lyDoHuy))
            {
                return;
            }

            try
            {
                _phieuThuTamUngController.Delete(new DeletePhieuThuTamUngDto(phieu.MaPhieuThu ?? 0, lyDoHuy));
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không thể huỷ phiếu");
                return;
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Không thể huỷ phiếu");
                return;
            }

            TaiLaiDanhSach();
        }
    }
}
