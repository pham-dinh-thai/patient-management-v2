using QuanLyBenhNhan.src.App.Modules.PhanQuyenNguoiDung;
using QuanLyBenhNhan.Winforms.Modules.PhanQuyenNguoiDung.ReadModels;
using QuanLyBenhNhan.src.App.Modules.PhanQuyenNguoiDung.Dtos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.PhanQuyenNguoiDung
{
    public partial class SuaVaiTroForm : Form
    {
        readonly ChiTietVaiTroReadModel _vaiTroModel;
        readonly VaiTroController _vaiTroController = PhanQuyenNguoiDungFactory.CreateController();
        internal SuaVaiTroForm(ChiTietVaiTroReadModel vaiTroModel)
        {
            InitializeComponent();

            _vaiTroModel = vaiTroModel;

            textMaVaiTro.Text = _vaiTroModel.MaVaiTro.ToString();
            textTenVaiTro.Text = _vaiTroModel.TenVaiTro;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                _vaiTroController.Update(new UpdateVaiTroDto(int.Parse(textMaVaiTro.Text), textTenVaiTro.Text));

                DialogResult = DialogResult.OK;
            } catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
