using QuanLyBenhNhan.src.App.Modules.XacThucNguoiDung.Dtos;
using QuanLyBenhNhan.src.App.Modules.XacThucNguoiDung;
using System;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.XacThucNguoiDung
{
    public partial class DangNhapForm : Form
    {
        private readonly XacThucNguoiDungController _xacThucNguoiDungController =
            XacThucNguoiDungFactory.CreateController();

        public DangNhapForm()
        {
            InitializeComponent();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            textTenDangNhap.Focus();
        }

        private void buttonDangNhap_Click(object sender, EventArgs e)
        {
            labelThongBao.Text = string.Empty;
            buttonDangNhap.Enabled = false;

            try
            {
                _xacThucNguoiDungController.Login(new LoginDto(textTenDangNhap.Text, textMatKhau.Text));

                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex)
            {
                labelThongBao.Text = ex.Message;

                textMatKhau.SelectAll();
                textMatKhau.Focus();
            }
            catch (Exception)
            {
                labelThongBao.Text = "Không thể kết nối đến cơ sở dữ liệu. Vui lòng thử lại sau.";
            }
            finally
            {
                buttonDangNhap.Enabled = true;
            }
        }

        private void checkBoxHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            textMatKhau.UseSystemPasswordChar = !checkBoxHienMatKhau.Checked;
        }

        private void textBox_TextChanged(object sender, EventArgs e)
        {
            labelThongBao.Text = string.Empty;
        }

        private void labelDonVi_Click(object sender, EventArgs e)
        {

        }

        private void labelTenHeThong_Click(object sender, EventArgs e)
        {

        }
    }
}
