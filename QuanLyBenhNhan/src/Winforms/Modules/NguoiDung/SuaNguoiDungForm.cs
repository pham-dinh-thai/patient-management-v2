using QuanLyBenhNhan.src.App.Modules.NguoiDung.Dtos;
using QuanLyBenhNhan.src.App.Modules.PhanQuyenNguoiDung;
using QuanLyBenhNhan.src.App.Modules.NguoiDung;
using QuanLyBenhNhan.Winforms.Modules.NguoiDung.ReadModels;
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
    public partial class SuaNguoiDungForm : Form
    {
        readonly ChiTietNguoiDungReadModel _nguoiDungModel;
        readonly NguoiDungController _nguoiDungController = NguoiDungFactory.CreateController();
        readonly VaiTroController _vaiTroController = PhanQuyenNguoiDungFactory.CreateController();

        internal SuaNguoiDungForm(ChiTietNguoiDungReadModel nguoiDungModel)
        {
            InitializeComponent();

            _nguoiDungModel = nguoiDungModel;

            textBoxMaNguoiDung.Text = _nguoiDungModel.MaNguoiDung?.ToString() ?? "";
            textBoxTenDangNhap.Text = _nguoiDungModel.TenDangNhap ?? "";
            textBoxHoTen.Text = _nguoiDungModel.HoTenNguoiDung ?? "";
            textBoxEmail.Text = _nguoiDungModel.Email ?? "";
        }

        private void SuaNguoiDungForm_Load(object sender, EventArgs e)
        {
            var danhSachVaiTro = _vaiTroController.GetAll().Select(x => x.ToQuanLyVaiTroReadModel()).ToList();

            comboBoxVaiTro.DataSource = danhSachVaiTro;
            comboBoxVaiTro.DisplayMember = "TenVaiTro";
            comboBoxVaiTro.ValueMember = "MaVaiTro";
            comboBoxVaiTro.SelectedValue = _nguoiDungModel.MaVaiTro ?? 0;

            buttonLuu.Enabled = danhSachVaiTro.Count > 0;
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
                _nguoiDungController.Update(new UpdateNguoiDungDto(
                    _nguoiDungModel.MaNguoiDung ?? 0,
                    textBoxHoTen.Text,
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
                MessageBox.Show("Email đã tồn tại");
            }
        }

        private void buttonHuy_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
