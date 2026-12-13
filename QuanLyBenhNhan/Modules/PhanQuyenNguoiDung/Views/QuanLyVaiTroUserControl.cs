using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Modules.PhanQuyenNguoiDung.Views
{
    public partial class QuanLyVaiTroUserControl : UserControl
    {
        private readonly VaiTroController _vaiTroController = new VaiTroController(new VaiTroService(new VaiTroRepository(new Database.DatabaseConnection())));

        public QuanLyVaiTroUserControl()
        {
            InitializeComponent();

            dataGridView1.AutoGenerateColumns = false;
            MaVaiTro.DataPropertyName = "MaVaiTro";
            TenVaiTro.DataPropertyName = "TenVaiTro";
            NgayTao.DataPropertyName = "NgayTao";
            NgaySua.DataPropertyName = "NgaySua";

            dataGridView1.DefaultCellStyle.NullValue = "null";
            dataGridView1.AllowUserToAddRows = false;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!DesignMode) LoadData();
        }

        private void LoadData() => dataGridView1.DataSource = _vaiTroController.GetAll();

        private void buttonXoaVaiTro_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow?.DataBoundItem is not VaiTroModel vaiTro)
            {
                return;
            }

            var askingBeforeDelete = MessageBox.Show($"Xoá vai trò \"{vaiTro.TenVaiTro}\"?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (askingBeforeDelete != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _vaiTroController.Delete(vaiTro.MaVaiTro);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }

            LoadData();
        }

        private void themVaiTro_Click(object sender, EventArgs e)
        {
            using var form = new ThemVaiTroForm();

            if (form.ShowDialog(this) == DialogResult.OK)
                LoadData();
        }

        private void buttonSuaVaiTro_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow?.DataBoundItem is not VaiTroModel vaiTro)
            {
                return;
            }

            using var form = new SuaVaiTroForm(vaiTro);

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                LoadData();
            }
        }
    }
}
