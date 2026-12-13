using QuanLyBenhNhan.Modules.PhanQuyenNguoiDung.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Modules.TrangChu.Views
{
    public partial class TrangChuView : Form
    {
        public TrangChuView()
        {
            InitializeComponent();
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void TrangChuView_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e) => OpenPage(new QuanLyVaiTroUserControl());

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void buttonQuanLyVaiTro_Click(object sender, EventArgs e) => OpenPage(new QuanLyVaiTroUserControl());

        private void OpenPage(UserControl trang)
        {
            foreach (Control cu in panel3.Controls.Cast<Control>().ToList())
                cu.Dispose();

            trang.Dock = DockStyle.Fill;
            panel3.Controls.Add(trang);
        }
    }
}
