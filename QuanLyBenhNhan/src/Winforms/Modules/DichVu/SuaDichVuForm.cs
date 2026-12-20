using QuanLyBenhNhan.App.Modules.DichVu;
using QuanLyBenhNhan.App.Modules.DichVu.Dtos;
using System;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.DichVu
{
    public partial class SuaDichVuForm : Form
    {
        private readonly DichVuModel _dichVuModel;
        private readonly DichVuController _dichVuController = DichVuFactory.CreateController();

        internal SuaDichVuForm(DichVuModel dichVuModel)
        {
            InitializeComponent();

            _dichVuModel = dichVuModel;

            textBoxTenDichVu.Text = _dichVuModel.TenDichVu;
            textBoxNhomDichVu.Text = _dichVuModel.NhomDichVu;
            textBoxDonViTinh.Text = _dichVuModel.DonViTinh;
            numericUpDownDonGia.Value = _dichVuModel.DonGia ?? 0;
            checkBoxTrongPhamViBHYT.Checked = _dichVuModel.TrongPhamViBHYT ?? false;
        }

        private void buttonHuy_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonLuu_Click(object sender, EventArgs e)
        {
            try
            {
                var dto = new UpdateDichVuDto(
                    _dichVuModel.MaDichVu ?? 0,
                    textBoxTenDichVu.Text,
                    textBoxNhomDichVu.Text,
                    textBoxDonViTinh.Text,
                    numericUpDownDonGia.Value,
                    checkBoxTrongPhamViBHYT.Checked
                );

                _dichVuController.Update(dto);

                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không thể lưu dịch vụ");
            }
        }
    }
}
