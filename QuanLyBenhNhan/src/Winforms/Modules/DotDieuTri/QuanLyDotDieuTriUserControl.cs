using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.src.App.Modules.DotDieuTri;
using QuanLyBenhNhan.src.App.Modules.PhanGiuong;
using QuanLyBenhNhan.Winforms.Modules.DotDieuTri.ReadModels;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.DotDieuTri
{
    public partial class QuanLyDotDieuTriUserControl : UserControl
    {
        private readonly DotDieuTriController _dotDieuTriController = DotDieuTriFactory.CreateController();
        private readonly PhanGiuongController _phanGiuongController = PhanGiuongFactory.CreateController();

        public QuanLyDotDieuTriUserControl()
        {
            InitializeComponent();

            dataGridViewDotDieuTri.AutoGenerateColumns = false;
            MaDotDieuTri.DataPropertyName = "MaDotDieuTri";
            MaPhieuNhap.DataPropertyName = "MaPhieuNhap";
            HoTenBenhNhan.DataPropertyName = "HoTenBenhNhan";
            NgayVao.DataPropertyName = "NgayVao";
            NgayVao.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            NgayXuatVien.DataPropertyName = "NgayXuatVien";
            NgayXuatVien.DefaultCellStyle.Format = "dd/MM/yyyy";
            TenKhoa.DataPropertyName = "TenKhoa";
            TenPhong.DataPropertyName = "TenPhong";
            TenGiuong.DataPropertyName = "TenGiuong";
            TrangThai.DataPropertyName = "TrangThai";
            MaGiuongHienTai.DataPropertyName = "MaGiuongHienTai";
            MaGiuongHienTai.Visible = false;

            dataGridViewDotDieuTri.DefaultCellStyle.NullValue = "—";
            dataGridViewDotDieuTri.AllowUserToAddRows = false;
            dataGridViewDotDieuTri.DataError += (_, e) => e.ThrowException = false;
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
                dataGridViewDotDieuTri.DataSource = _dotDieuTriController.GetAll(tuKhoa)
                    .Select(x => x.ToQuanLyDotDieuTriReadModel())
                    .ToList();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không tải được danh sách đợt điều trị");
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Không tải được danh sách đợt điều trị");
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

        private void textTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TaiLaiDanhSach();
                e.SuppressKeyPress = true;
            }
        }

        private void buttonChonChuyenGiuong_Click(object sender, EventArgs e)
        {
            if (dataGridViewDotDieuTri.CurrentRow?.DataBoundItem is not QuanLyDotDieuTriReadModel dot)
            {
                return;
            }

            if (dot.TrangThai != "Đang điều trị")
            {
                MessageBox.Show(
                    $"Đợt điều trị #{dot.MaDotDieuTri} đang ở trạng thái \"{dot.TrangThai}\", không thể phân hoặc chuyển giường.",
                    "Thông báo");
                return;
            }

            using var form = new ChonGiuongForm(dot);

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                TaiLaiDanhSach();
            }
        }

        private void buttonXemLichSu_Click(object sender, EventArgs e)
        {
            if (dataGridViewDotDieuTri.CurrentRow?.DataBoundItem is not QuanLyDotDieuTriReadModel dot)
            {
                return;
            }

            int maDot = dot.MaDotDieuTri ?? 0;

            try
            {
                var lichSu = _phanGiuongController.GetAll(maDot.ToString())
                    .Where(x => x.MaDotDieuTri == maDot)
                    .OrderByDescending(x => x.MaPhanGiuong)
                    .ToList();

                if (lichSu.Count == 0)
                {
                    MessageBox.Show($"Đợt điều trị #{maDot} chưa có lịch sử phân giường.", "Lịch sử phân giường");
                    return;
                }

                string noiDung = string.Join("\n\n", lichSu.Select(x =>
                {
                    string viTri = $"{x.TenKhoa} - {x.TenPhong} - {x.TenGiuong}";
                    string thoiGian = x.NgayKetThuc.HasValue
                        ? $"{x.NgayBatDau:dd/MM/yyyy HH:mm} → {x.NgayKetThuc:dd/MM/yyyy HH:mm}"
                        : $"{x.NgayBatDau:dd/MM/yyyy HH:mm} → Hiện tại";
                    string ghiChu = string.IsNullOrWhiteSpace(x.GhiChu) ? "" : $"\nGhi chú: {x.GhiChu}";
                    return $"#{x.MaPhanGiuong} | {viTri}\n{thoiGian}{ghiChu}";
                }));

                MessageBox.Show(noiDung, $"Lịch sử phân giường - Đợt #{maDot}");
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không tải được lịch sử phân giường");
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Không tải được lịch sử phân giường");
            }
        }
    }
}
