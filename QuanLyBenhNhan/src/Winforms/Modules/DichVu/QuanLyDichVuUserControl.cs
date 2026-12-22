using QuanLyBenhNhan.src.App.Modules.DichVu;
using QuanLyBenhNhan.Winforms.Modules.DichVu.ReadModels;
using System.Linq;
using System;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.DichVu
{
    public partial class QuanLyDichVuUserControl : UserControl
    {
        private readonly DichVuController _dichVuController = DichVuFactory.CreateController();

        public QuanLyDichVuUserControl()
        {
            InitializeComponent();

            dataGridViewDichVu.AutoGenerateColumns = false;
            MaDichVu.DataPropertyName = "MaDichVu";
            TenDichVu.DataPropertyName = "TenDichVu";
            NhomDichVu.DataPropertyName = "NhomDichVu";
            DonViTinh.DataPropertyName = "DonViTinh";
            DonGia.DataPropertyName = "DonGia";
            TrongPhamViBHYT.DataPropertyName = "TrongPhamViBHYT";
            NgayTao.DataPropertyName = "NgayTao";
            NgaySua.DataPropertyName = "NgaySua";

            dataGridViewDichVu.DefaultCellStyle.NullValue = "null";
            dataGridViewDichVu.AllowUserToAddRows = false;
            dataGridViewDichVu.DataError += (_, e) => e.ThrowException = false;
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
                dataGridViewDichVu.DataSource = _dichVuController.GetAll(tuKhoa).Select(x => x.ToQuanLyDichVuReadModel()).ToList();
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

        private void buttonThemDichVu_Click(object sender, EventArgs e)
        {
            using var form = new ThemDichVuForm();

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                LoadData(textTimKiem.Text);
            }
        }

        private void buttonSuaDichVu_Click(object sender, EventArgs e)
        {
            if (dataGridViewDichVu.CurrentRow?.DataBoundItem is not QuanLyDichVuReadModel dichVu)
            {
                return;
            }

            using var form = new SuaDichVuForm(dichVu.ToChiTietDichVuReadModel());

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                LoadData(textTimKiem.Text);
            }
        }

        private void buttonXoaDichVu_Click(object sender, EventArgs e)
        {
            if (dataGridViewDichVu.CurrentRow?.DataBoundItem is not QuanLyDichVuReadModel dichVu)
            {
                return;
            }

            var askingBeforeDelete = MessageBox.Show(
                $"Xoá dịch vụ \"{dichVu.TenDichVu}\"?",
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
                _dichVuController.Delete(dichVu.MaDichVu ?? 0);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không thể xoá dịch vụ");
                return;
            }

            LoadData(textTimKiem.Text);
        }
    }
}
