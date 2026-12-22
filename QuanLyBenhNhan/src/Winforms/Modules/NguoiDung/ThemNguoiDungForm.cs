using QuanLyBenhNhan.src.App.Modules.NguoiDung.Dtos;
using QuanLyBenhNhan.src.App.Modules.PhanQuyenNguoiDung;
using QuanLyBenhNhan.src.App.Modules.NguoiDung;
using QuanLyBenhNhan.Winforms.Modules.PhanQuyenNguoiDung.ReadModels;
using System.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.NguoiDung
{
    public partial class ThemNguoiDungForm : Form
    {
        readonly NguoiDungController _nguoiDungController = NguoiDungFactory.CreateController();
        readonly VaiTroController _vaiTroController = PhanQuyenNguoiDungFactory.CreateController();

        public ThemNguoiDungForm()
        {
            InitializeComponent();
        }

        private void ThemNguoiDungForm_Load(object sender, EventArgs e)
        {
            var danhSachVaiTro = _vaiTroController.GetAll().Select(x => x.ToQuanLyVaiTroReadModel()).ToList();

            comboBoxVaiTro.DataSource = danhSachVaiTro;
            comboBoxVaiTro.DisplayMember = "TenVaiTro";
            comboBoxVaiTro.ValueMember = "MaVaiTro";
            comboBoxVaiTro.SelectedIndex = danhSachVaiTro.Count > 0 ? 0 : -1;

            buttonLuu.Enabled = danhSachVaiTro.Count > 0;

            if (danhSachVaiTro.Count == 0)
            {
                MessageBox.Show("Chưa có vai trò nào. Vui lòng tạo vai trò trước khi thêm người dùng.");
            }
        }

        private void buttonLuu_Click(object sender, EventArgs e)
        {
            if (comboBoxVaiTro.SelectedValue is not int maVaiTro)
            {
                MessageBox.Show("Vui lòng chọn vai trò");
                return;
            }

            try
            {
                _nguoiDungController.Create(new CreateNguoiDungDto(
                    textBoxHoTen.Text,
                    textBoxTenDangNhap.Text,
                    textBoxMatKhau.Text,
                    textBoxEmail.Text,
                    maVaiTro
                ));

                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number is 2627 or 2601)
            {
                MessageBox.Show("Tên đăng nhập hoặc email đã tồn tại");
            }
        }

        private void buttonHuy_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
