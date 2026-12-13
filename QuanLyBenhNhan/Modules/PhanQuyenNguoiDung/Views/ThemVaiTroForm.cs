using QuanLyBenhNhan.Database;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Modules.PhanQuyenNguoiDung.Views
{
    public partial class ThemVaiTroForm : Form
    {
        readonly VaiTroController _vaiTroController = new VaiTroController(new VaiTroService(new VaiTroRepository(new DatabaseConnection())));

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
                _vaiTroController.Create(new Dtos.CreateVaiTroDto(textBox1.Text));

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
