using QuanLyBenhNhan.src.App.Modules.PhanGiuong;
using QuanLyBenhNhan.Winforms.Modules.PhanGiuong.ReadModels;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.PhanGiuong
{
    public partial class QuanLyPhanGiuongUserControl : UserControl
    {
        private readonly PhanGiuongController _phanGiuongController = PhanGiuongFactory.CreateController();

        public QuanLyPhanGiuongUserControl()
        {
            InitializeComponent();

            dataGridViewPhanGiuong.AutoGenerateColumns = false;
            MaPhanGiuong.DataPropertyName = "MaPhanGiuong";
            MaDotDieuTri.DataPropertyName = "MaDotDieuTri";
            HoTenBenhNhan.DataPropertyName = "HoTenBenhNhan";
            TenKhoa.DataPropertyName = "TenKhoa";
            TenPhong.DataPropertyName = "TenPhong";
            TenGiuong.DataPropertyName = "TenGiuong";
            NgayBatDau.DataPropertyName = "NgayBatDau";
            NgayKetThuc.DataPropertyName = "NgayKetThuc";
            TrangThai.DataPropertyName = "TrangThai";
            GhiChu.DataPropertyName = "GhiChu";

            dataGridViewPhanGiuong.DefaultCellStyle.NullValue = "null";
            dataGridViewPhanGiuong.AllowUserToAddRows = false;
            dataGridViewPhanGiuong.DataError += (_, e) => e.ThrowException = false;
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
                dataGridViewPhanGiuong.DataSource = _phanGiuongController.GetAll(tuKhoa)
                    .Select(x => x.ToQuanLyPhanGiuongReadModel())
                    .ToList();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không tải được lịch sử phân giường");
            }
        }

        private void buttonTimKiem_Click(object sender, EventArgs e)
        {
            LoadData(textTimKiem.Text);
        }
    }
}
