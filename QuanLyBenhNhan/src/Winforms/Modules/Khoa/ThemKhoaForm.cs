using QuanLyBenhNhan.src.App.Modules.Khoa;
using QuanLyBenhNhan.src.App.Modules.Khoa.Dtos;
using System;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.Khoa
{
    public partial class ThemKhoaForm : Form
    {
        private readonly KhoaController _khoaController = KhoaFactory.CreateController();

        public ThemKhoaForm()
        {
            InitializeComponent();
        }

        private void buttonHuy_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonLuu_Click(object sender, EventArgs e)
        {
            try
            {
                var createKhoaDto = new CreateKhoaDto(
                    textBoxTenKhoa.Text,
                    TextBoxMoTa.Text
                );

                _khoaController.Create(createKhoaDto);

                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không thể lưu khoa");
            }
        }
    }
}
