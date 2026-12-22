using QuanLyBenhNhan.src.App.Modules.NguoiDung;
using QuanLyBenhNhan.Winforms.Modules.NguoiDung.ReadModels;
using System.Linq;
using System;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.NguoiDung
{
    public partial class QuanLyNguoiDungUserControl : UserControl
    {
        readonly NguoiDungController _nguoiDungController = NguoiDungFactory.CreateController();

        public QuanLyNguoiDungUserControl()
        {
            InitializeComponent();

            dataGridViewNguoiDung.AutoGenerateColumns = false;
            MaNguoiDung.DataPropertyName = "MaNguoiDung";
            HoTenNguoiDung.DataPropertyName = "HoTenNguoiDung";
            TenDangNhap.DataPropertyName = "TenDangNhap";
            Email.DataPropertyName = "Email";
            TenVaiTro.DataPropertyName = "TenVaiTro";
            NgayTao.DataPropertyName = "NgayTao";
            NgaySua.DataPropertyName = "NgaySua";

            dataGridViewNguoiDung.DefaultCellStyle.NullValue = "null";
            dataGridViewNguoiDung.AllowUserToAddRows = false;
            dataGridViewNguoiDung.DataError += (_, e) => e.ThrowException = false;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!DesignMode) LoadData();
        }

        private void LoadData()
        {
            TaiDanhSachNguoiDung();
        }

        private void TaiDanhSachNguoiDung()
        {
            dataGridViewNguoiDung.DataSource = _nguoiDungController.GetAll(textTimKiem.Text.Trim()).Select(x => x.ToQuanLyNguoiDungReadModel()).ToList();
        }

        private void buttonTimKiem_Click(object sender, EventArgs e) => TaiDanhSachNguoiDung();

        private void buttonThemNguoiDung_Click(object sender, EventArgs e)
        {
            using var form = new ThemNguoiDungForm();

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void buttonSuaNguoiDung_Click(object sender, EventArgs e)
        {
            if (dataGridViewNguoiDung.CurrentRow?.DataBoundItem is not QuanLyNguoiDungReadModel nguoiDung)
            {
                return;
            }

            using var form = new SuaNguoiDungForm(nguoiDung.ToChiTietNguoiDungReadModel());

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void buttonXoaNguoiDung_Click(object sender, EventArgs e)
        {
            if (dataGridViewNguoiDung.CurrentRow?.DataBoundItem is not QuanLyNguoiDungReadModel nguoiDung)
            {
                return;
            }

            var askingBeforeDelete = MessageBox.Show($"Xoá người dùng \"{nguoiDung.HoTenNguoiDung}\"?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (askingBeforeDelete != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _nguoiDungController.Delete(nguoiDung.MaNguoiDung ?? 0);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }

            LoadData();
        }

        private void labelTieuDe_Click(object sender, EventArgs e)
        {

        }
    }
}
