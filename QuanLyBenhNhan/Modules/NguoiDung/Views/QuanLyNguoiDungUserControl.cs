using QuanLyBenhNhan.Database;
using QuanLyBenhNhan.Modules.PhanQuyenNguoiDung;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Modules.NguoiDung.Views
{
    public partial class QuanLyNguoiDungUserControl : UserControl
    {
        readonly NguoiDungController _nguoiDungController = new NguoiDungController(new NguoiDungService(new NguoiDungRepository(new DatabaseConnection())));
        readonly VaiTroController _vaiTroController = new VaiTroController(new VaiTroService(new VaiTroRepository(new DatabaseConnection())));

        public QuanLyNguoiDungUserControl()
        {
            InitializeComponent();

            dataGridViewNguoiDung.AutoGenerateColumns = false;
            MaNguoiDung.DataPropertyName = "MaNguoiDung";
            HoTenNguoiDung.DataPropertyName = "HoTenNguoiDung";
            TenDangNhap.DataPropertyName = "TenDangNhap";
            Email.DataPropertyName = "Email";
            MaVaiTro.DataPropertyName = "MaVaiTro";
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
            MaVaiTro.DataSource = _vaiTroController.GetAll();
            dataGridViewNguoiDung.DataSource = _nguoiDungController.GetAll();
        }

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
            if (dataGridViewNguoiDung.CurrentRow?.DataBoundItem is not NguoiDungModel nguoiDung)
            {
                return;
            }

            using var form = new SuaNguoiDungForm(nguoiDung);

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void buttonXoaNguoiDung_Click(object sender, EventArgs e)
        {
            if (dataGridViewNguoiDung.CurrentRow?.DataBoundItem is not NguoiDungModel nguoiDung)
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
                _nguoiDungController.Delete(nguoiDung.MaNguoiDung);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }

            LoadData();
        }
    }
}
