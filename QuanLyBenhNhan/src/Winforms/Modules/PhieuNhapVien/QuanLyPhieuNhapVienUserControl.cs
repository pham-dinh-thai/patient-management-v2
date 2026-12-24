using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.src.App.Modules.PhieuNhapVien;
using QuanLyBenhNhan.Winforms.Common;
using QuanLyBenhNhan.Winforms.Modules.PhieuNhapVien.ReadModels;
using QuanLyBenhNhan.Winforms.Reports;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.PhieuNhapVien
{
    public partial class QuanLyPhieuNhapVienUserControl : UserControl
    {
        private readonly PhieuNhapVienController _phieuNhapVienController = PhieuNhapVienFactory.CreateController();

        public QuanLyPhieuNhapVienUserControl()
        {
            InitializeComponent();

            dataGridViewPhieuNhapVien.AutoGenerateColumns = false;
            MaPhieuNhapVien.DataPropertyName = "MaPhieuNhapVien";
            NgayNhapVien.DataPropertyName = "NgayNhapVien";
            HoTenBenhNhan.DataPropertyName = "HoTenBenhNhan";
            TenLoaiDoiTuong.DataPropertyName = "TenLoaiDoiTuongThanhToan";
            HoTenBacSi.DataPropertyName = "HoTenBacSi";

            dataGridViewPhieuNhapVien.DefaultCellStyle.NullValue = "null";
            dataGridViewPhieuNhapVien.AllowUserToAddRows = false;
            dataGridViewPhieuNhapVien.DataError += (_, e) => e.ThrowException = false;
            _ = new GridEmptyState(dataGridViewPhieuNhapVien, "Chưa có phiếu nhập viện phù hợp.");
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
                dataGridViewPhieuNhapVien.DataSource = _phieuNhapVienController.GetAll(tuKhoa)
                    .Select(x => x.ToQuanLyPhieuNhapVienReadModel())
                    .ToList();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không tải được danh sách phiếu nhập viện");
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

        private void buttonInPhieuNhapVien_Click(object sender, EventArgs e)
        {
            if (dataGridViewPhieuNhapVien.CurrentRow?.DataBoundItem is not QuanLyPhieuNhapVienReadModel phieu
                || phieu.MaPhieuNhapVien is null or <= 0)
            {
                MessageBox.Show("Vui lòng chọn phiếu nhập viện cần in", "Thông báo");
                return;
            }

            using var form = new ReportViewerForm(new ReportRequest
            {
                MaBaoCao = ReportCatalog.PhieuNhapVien,
                MaChungTu = phieu.MaPhieuNhapVien
            });
            form.ShowDialog(this);
        }

        private void buttonThemPhieuNhapVien_Click(object sender, EventArgs e)
        {
            using var form = new ThemPhieuNhapVienForm();

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                TaiLaiDanhSach();
            }
        }

        private void buttonXoaPhieuNhapVien_Click(object sender, EventArgs e)
        {
            if (dataGridViewPhieuNhapVien.CurrentRow?.DataBoundItem is not QuanLyPhieuNhapVienReadModel phieu)
            {
                return;
            }

            if (phieu.DaHuy == true)
            {
                MessageBox.Show("Phiếu đã bị huỷ", "Thông báo");
                return;
            }

            var xacNhan = MessageBox.Show(
                $"Huỷ phiếu #{phieu.MaPhieuNhapVien} của bệnh nhân {phieu.HoTenBenhNhan}?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (xacNhan != DialogResult.Yes)
            {
                return;
            }

            string lyDoHuy = Microsoft.VisualBasic.Interaction.InputBox(
                "Nhập lý do huỷ phiếu:", "Huỷ phiếu nhập viện");

            if (string.IsNullOrWhiteSpace(lyDoHuy))
            {
                return;
            }

            try
            {
                _phieuNhapVienController.Delete(new src.App.Modules.PhieuNhapVien.Dtos.DeletePhieuNhapVienDto(phieu.MaPhieuNhapVien ?? 0, lyDoHuy));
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
