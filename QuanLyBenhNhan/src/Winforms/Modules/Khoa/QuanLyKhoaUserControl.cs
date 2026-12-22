using QuanLyBenhNhan.src.App.Modules.Khoa;
using QuanLyBenhNhan.Winforms.Modules.Khoa.ReadModels;
using System.Linq;
using System;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.Khoa
{
    public partial class QuanLyKhoaUserControl : UserControl
    {
        private readonly KhoaController _khoaController = KhoaFactory.CreateController();

        public QuanLyKhoaUserControl()
        {
            InitializeComponent();

            dataGridViewKhoa.AutoGenerateColumns = false;
            MaKhoa.DataPropertyName = "MaKhoa";
            TenKhoa.DataPropertyName = "TenKhoa";
            MoTa.DataPropertyName = "MoTa";
            NgayTao.DataPropertyName = "NgayTao";
            NgaySua.DataPropertyName = "NgaySua";

            dataGridViewKhoa.DefaultCellStyle.NullValue = "null";
            dataGridViewKhoa.AllowUserToAddRows = false;
            dataGridViewKhoa.DataError += (_, e) => e.ThrowException = false;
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
                dataGridViewKhoa.DataSource = _khoaController.GetAll(tuKhoa).Select(x => x.ToQuanLyKhoaReadModel()).ToList();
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

        private void buttonThemNguoiDung_Click(object sender, EventArgs e)
        {
            using var form = new ThemKhoaForm();

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                LoadData(textTimKiem.Text);
            }
        }

        private void buttonSuaNguoiDung_Click(object sender, EventArgs e)
        {
            if (dataGridViewKhoa.CurrentRow?.DataBoundItem is not QuanLyKhoaReadModel khoa)
            {
                return;
            }

            using var form = new SuaKhoaForm(khoa.ToChiTietKhoaReadModel());

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                LoadData(textTimKiem.Text);
            }
        }

        private void buttonXoaNguoiDung_Click(object sender, EventArgs e)
        {
            if (dataGridViewKhoa.CurrentRow?.DataBoundItem is not QuanLyKhoaReadModel khoa)
            {
                return;
            }

            var askingBeforeDelete = MessageBox.Show(
                $"Xoá khoa \"{khoa.TenKhoa}\"?",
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
                _khoaController.Delete(khoa.MaKhoa ?? 0);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không thể xoá khoa");
                return;
            }

            LoadData(textTimKiem.Text);
        }
    }
}
