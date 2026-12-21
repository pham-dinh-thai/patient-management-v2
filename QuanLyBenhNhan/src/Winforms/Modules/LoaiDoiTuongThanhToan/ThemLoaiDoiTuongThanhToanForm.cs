using QuanLyBenhNhan.src.App.Modules.LoaiDoiTuongThanhToan;
using QuanLyBenhNhan.src.App.Modules.LoaiDoiTuongThanhToan.Dtos;
using System;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.LoaiDoiTuongThanhToan
{
    public partial class ThemLoaiDoiTuongThanhToanForm : Form
    {
        private readonly LoaiDoiTuongThanhToanController _loaiController =
            LoaiDoiTuongThanhToanFactory.CreateController();

        public ThemLoaiDoiTuongThanhToanForm()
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
                var dto = new CreateLoaiDoiTuongThanhToanDto(
                    textBoxTenLoai.Text,
                    numericUpDownTyLeHuong.Value,
                    checkBoxLaBHYT.Checked,
                    textBoxMoTa.Text
                );

                _loaiController.Create(dto);

                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không thể lưu loại đối tượng thanh toán");
            }
        }
    }
}
