using QuanLyBenhNhan.src.App.Modules.DichVu;
using QuanLyBenhNhan.src.App.Modules.DichVu.Dtos;
using System;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.DichVu
{
    public partial class ThemDichVuForm : Form
    {
        private readonly DichVuController _dichVuController = DichVuFactory.CreateController();

        public ThemDichVuForm()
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
                var dto = new CreateDichVuDto(
                    textBoxTenDichVu.Text,
                    textBoxNhomDichVu.Text,
                    textBoxDonViTinh.Text,
                    numericUpDownDonGia.Value,
                    checkBoxTrongPhamViBHYT.Checked
                );

                _dichVuController.Create(dto);

                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không thể lưu dịch vụ");
            }
        }
    }
}
