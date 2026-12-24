using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.src.App.Modules.PhieuXuatVien;
using QuanLyBenhNhan.Winforms.Common;
using QuanLyBenhNhan.Winforms.Modules.PhieuXuatVien.ReadModels;
using QuanLyBenhNhan.Winforms.Reports;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.PhieuXuatVien
{
    public partial class QuanLyPhieuXuatVienUserControl : UserControl
    {
        private readonly PhieuXuatVienController _phieuXuatVienController = PhieuXuatVienFactory.CreateController();

        public QuanLyPhieuXuatVienUserControl()
        {
            InitializeComponent();

            dataGridViewPhieuXuatVien.AutoGenerateColumns = false;
            MaPhieuXuatVien.DataPropertyName = "MaPhieuXuatVien";
            MaDotDieuTri.DataPropertyName = "MaDotDieuTri";
            HoTenBenhNhan.DataPropertyName = "HoTenBenhNhan";
            NgayXuatVien.DataPropertyName = "NgayXuatVien";
            HinhThucRaVien.DataPropertyName = "HinhThucRaVien";
            ChanDoanRaVien.DataPropertyName = "ChanDoanRaVien";
            TinhTrangRaVien.DataPropertyName = "TinhTrangRaVien";
            HoTenBacSi.DataPropertyName = "HoTenBacSi";
            DaHuy.DataPropertyName = "DaHuy";
            DaHuy.Visible = false;

            dataGridViewPhieuXuatVien.DefaultCellStyle.NullValue = "null";
            dataGridViewPhieuXuatVien.AllowUserToAddRows = false;
            dataGridViewPhieuXuatVien.DataError += (_, e) => e.ThrowException = false;
            _ = new GridEmptyState(dataGridViewPhieuXuatVien, "Chưa có phiếu xuất viện phù hợp.");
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
                dataGridViewPhieuXuatVien.DataSource = _phieuXuatVienController.GetAll(tuKhoa)
                    .Select(x => x.ToQuanLyPhieuXuatVienReadModel())
                    .ToList();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không tải được danh sách phiếu xuất viện");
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

        private void buttonInPhieuXuatVien_Click(object sender, EventArgs e)
        {
            if (dataGridViewPhieuXuatVien.CurrentRow?.DataBoundItem is not QuanLyPhieuXuatVienReadModel phieu
                || phieu.MaPhieuXuatVien is null or <= 0)
            {
                MessageBox.Show("Vui lòng chọn phiếu xuất viện cần in", "Thông báo");
                return;
            }

            using var form = new ReportViewerForm(new ReportRequest
            {
                MaBaoCao = ReportCatalog.PhieuXuatVien,
                MaChungTu = phieu.MaPhieuXuatVien
            });
            form.ShowDialog(this);
        }

        private void buttonThemPhieuXuatVien_Click(object sender, EventArgs e)
        {
            using var form = new ThemPhieuXuatVienForm();

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                TaiLaiDanhSach();
            }
        }

        private void buttonXemPhieuXuatVien_Click(object sender, EventArgs e)
        {
            if (dataGridViewPhieuXuatVien.CurrentRow?.DataBoundItem is not QuanLyPhieuXuatVienReadModel phieu)
            {
                return;
            }

            try
            {
                var chiTiet = _phieuXuatVienController.GetById(phieu.MaPhieuXuatVien ?? 0);
                if (chiTiet is null)
                {
                    MessageBox.Show("Không tìm thấy phiếu xuất viện", "Thông báo");
                    return;
                }

                var ct = chiTiet.ToChiTietPhieuXuatVienReadModel();
                string noiDung =
                    $"Mã phiếu: #{ct.MaPhieuXuatVien}\n" +
                    $"Đợt điều trị: #{ct.MaDotDieuTri} (phiếu nhập #{ct.MaPhieuNhap})\n" +
                    $"Bệnh nhân: {ct.HoTenBenhNhan} - {ct.SoCCCD}\n" +
                    $"Ngày vào: {ct.NgayVao:dd/MM/yyyy}\n" +
                    $"Ngày xuất viện: {ct.NgayXuatVien:dd/MM/yyyy}\n" +
                    $"Chẩn đoán ra viện: {ct.ChanDoanRaVien}\n" +
                    $"Tình trạng ra viện: {ct.TinhTrangRaVien}\n" +
                    $"Hình thức ra viện: {ct.HinhThucRaVien}\n" +
                    $"Bác sĩ lập phiếu: {ct.HoTenBacSi}\n" +
                    $"Lời dặn: {(string.IsNullOrEmpty(ct.LoiDan) ? "(không có)" : ct.LoiDan)}\n" +
                    (ct.DaHuy == true
                        ? $"Trạng thái: Đã huỷ lúc {ct.DaHuyVaoThoiDiem:dd/MM/yyyy HH:mm} - Lý do: {ct.LyDoHuy}"
                        : "Trạng thái: Còn hiệu lực");

                MessageBox.Show(noiDung, $"Chi tiết phiếu xuất viện #{ct.MaPhieuXuatVien}");
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không thể xem phiếu");
            }
        }

        private void buttonXoaPhieuXuatVien_Click(object sender, EventArgs e)
        {
            if (dataGridViewPhieuXuatVien.CurrentRow?.DataBoundItem is not QuanLyPhieuXuatVienReadModel phieu)
            {
                return;
            }

            if (phieu.DaHuy == true)
            {
                MessageBox.Show("Phiếu đã bị huỷ", "Thông báo");
                return;
            }

            var xacNhan = MessageBox.Show(
                $"Huỷ phiếu xuất viện #{phieu.MaPhieuXuatVien} của bệnh nhân {phieu.HoTenBenhNhan}?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (xacNhan != DialogResult.Yes)
            {
                return;
            }

            string lyDoHuy = Microsoft.VisualBasic.Interaction.InputBox(
                "Nhập lý do huỷ phiếu:", "Huỷ phiếu xuất viện");

            if (string.IsNullOrWhiteSpace(lyDoHuy))
            {
                return;
            }

            try
            {
                _phieuXuatVienController.Delete(new src.App.Modules.PhieuXuatVien.Dtos.DeletePhieuXuatVienDto(phieu.MaPhieuXuatVien ?? 0, lyDoHuy));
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
