using QuanLyBenhNhan.src.App.Modules.LoaiDoiTuongThanhToan;
using QuanLyBenhNhan.Winforms.Modules.LoaiDoiTuongThanhToan.ReadModels;
using System.Linq;
using System;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.LoaiDoiTuongThanhToan
{
    public partial class QuanLyLoaiDoiTuongThanhToanUserControl : UserControl
    {
        private readonly LoaiDoiTuongThanhToanController _loaiController =
            LoaiDoiTuongThanhToanFactory.CreateController();

        public QuanLyLoaiDoiTuongThanhToanUserControl()
        {
            InitializeComponent();

            dataGridViewLoai.AutoGenerateColumns = false;
            MaLoai.DataPropertyName = "MaLoai";
            TenLoai.DataPropertyName = "TenLoai";
            TyLeHuong.DataPropertyName = "TyLeHuong";
            LaBHYT.DataPropertyName = "LaBHYT";
            MoTa.DataPropertyName = "MoTa";
            NgayTao.DataPropertyName = "NgayTao";
            NgaySua.DataPropertyName = "NgaySua";

            dataGridViewLoai.DefaultCellStyle.NullValue = "null";
            dataGridViewLoai.AllowUserToAddRows = false;
            dataGridViewLoai.DataError += (_, e) => e.ThrowException = false;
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
                dataGridViewLoai.DataSource = _loaiController.GetAll(tuKhoa).Select(x => x.ToQuanLyLoaiDoiTuongThanhToanReadModel()).ToList();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không tải được danh sách");
            }
        }

        private void buttonTimKiem_Click(object sender, EventArgs e)
        {
            LoadData(textTimKiem.Text);
        }

        private void buttonThem_Click(object sender, EventArgs e)
        {
            using var form = new ThemLoaiDoiTuongThanhToanForm();

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                LoadData(textTimKiem.Text);
            }
        }

        private void buttonSua_Click(object sender, EventArgs e)
        {
            if (dataGridViewLoai.CurrentRow?.DataBoundItem is not QuanLyLoaiDoiTuongThanhToanReadModel loai)
            {
                return;
            }

            using var form = new SuaLoaiDoiTuongThanhToanForm(loai.ToChiTietLoaiDoiTuongThanhToanReadModel());

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                LoadData(textTimKiem.Text);
            }
        }

        private void buttonXoa_Click(object sender, EventArgs e)
        {
            if (dataGridViewLoai.CurrentRow?.DataBoundItem is not QuanLyLoaiDoiTuongThanhToanReadModel loai)
            {
                return;
            }

            var askingBeforeDelete = MessageBox.Show(
                $"Xoá loại đối tượng thanh toán \"{loai.TenLoai}\"?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (askingBeforeDelete != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _loaiController.Delete(loai.MaLoai ?? 0);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không thể xoá loại đối tượng thanh toán");
                return;
            }

            LoadData(textTimKiem.Text);
        }
    }
}
