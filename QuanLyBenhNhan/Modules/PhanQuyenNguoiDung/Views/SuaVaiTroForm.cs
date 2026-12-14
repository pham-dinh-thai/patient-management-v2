using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Modules.PhanQuyenNguoiDung.Views
{
    public partial class SuaVaiTroForm : Form
    {
        readonly VaiTroModel _vaiTroModel;
        readonly VaiTroController _vaiTroController = new VaiTroController(new VaiTroService(new VaiTroRepository(new Database.DatabaseConnection())));
        internal SuaVaiTroForm(VaiTroModel vaiTroModel)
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
                _vaiTroController.Update(new Dtos.UpdateVaiTroDto(int.Parse(textMaVaiTro.Text), textTenVaiTro.Text));

                DialogResult = DialogResult.OK;
            } catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
