using QuanLyBenhNhan.src.App.Modules.BenhNhan;
using QuanLyBenhNhan.src.App.Modules.BenhNhan.Dtos;
using System;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.BenhNhan
{
    public partial class ThemBenhNhanForm : Form
    {
        private readonly BenhNhanController _benhNhanController = BenhNhanFactory.CreateController();

        public ThemBenhNhanForm()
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
                var dto = new CreateBenhNhanDto(
                    textBoxHoTen.Text,
                    dateTimePickerNgaySinh.Value,
                    comboBoxGioiTinh.Text,
                    textBoxSoCCCD.Text,
                    textBoxSoBHYT.Text,
                    textBoxDiaChi.Text,
                    textBoxSoDienThoai.Text,
                    textBoxNgheNghiep.Text,
                    textBoxDanToc.Text,
                    textBoxNguoiThanLienHe.Text,
                    textBoxSDTNguoiThan.Text
                );

                _benhNhanController.Create(dto);

                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không thể lưu bệnh nhân");
            }
        }
    }
}
