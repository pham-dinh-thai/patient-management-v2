using QuanLyBenhNhan.src.App.Modules.PhanQuyenNguoiDung;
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
    public partial class ThemVaiTroForm : Form
    {
        readonly VaiTroController _vaiTroController = PhanQuyenNguoiDungFactory.CreateController();

        public ThemVaiTroForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void ThemVaiTroForm_Load(object sender, EventArgs e)
        {

        } 

        private void button2_Click_1(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                _vaiTroController.Create(new CreateVaiTroDto(textBox1.Text));

                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 2627)
            {
                MessageBox.Show("Vai trò đã tồn tại");
            }
        }
    }
}
