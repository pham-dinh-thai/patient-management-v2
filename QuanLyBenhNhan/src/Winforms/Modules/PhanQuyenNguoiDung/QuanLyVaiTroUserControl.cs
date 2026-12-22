using QuanLyBenhNhan.src.App.Modules.PhanQuyenNguoiDung;
using QuanLyBenhNhan.Winforms.Modules.PhanQuyenNguoiDung.ReadModels;
using System.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.PhanQuyenNguoiDung
{
    public partial class QuanLyVaiTroUserControl : UserControl
    {
        private readonly VaiTroController _vaiTroController = PhanQuyenNguoiDungFactory.CreateController();

        public QuanLyVaiTroUserControl()
        {
            InitializeComponent();

            dataGridViewVaiTro.AutoGenerateColumns = false;
            MaVaiTro.DataPropertyName = "MaVaiTro";
            TenVaiTro.DataPropertyName = "TenVaiTro";
            NgayTao.DataPropertyName = "NgayTao";
            NgaySua.DataPropertyName = "NgaySua";

            dataGridViewVaiTro.DefaultCellStyle.NullValue = "null";
            dataGridViewVaiTro.AllowUserToAddRows = false;
            dataGridViewVaiTro.DataError += (_, e) => e.ThrowException = false;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!DesignMode) LoadData();
        }

        private void LoadData() => dataGridViewVaiTro.DataSource = _vaiTroController.GetAll().Select(x => x.ToQuanLyVaiTroReadModel()).ToList();

        private void buttonXoaVaiTro_Click(object sender, EventArgs e)
        {
            if (dataGridViewVaiTro.CurrentRow?.DataBoundItem is not QuanLyVaiTroReadModel vaiTro)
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
                _vaiTroController.Delete(vaiTro.MaVaiTro ?? 0);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }

            LoadData();
        }

        private void buttonThemVaiTro_Click(object sender, EventArgs e)
        {
            using var form = new ThemVaiTroForm();

            if (form.ShowDialog(this) == DialogResult.OK)
                LoadData();
        }

        private void buttonSuaVaiTro_Click(object sender, EventArgs e)
        {
            if (dataGridViewVaiTro.CurrentRow?.DataBoundItem is not QuanLyVaiTroReadModel vaiTro)
            {
                return;
            }

            using var form = new SuaVaiTroForm(vaiTro.ToChiTietVaiTroReadModel());

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                LoadData();
            }
        }
    }
}
