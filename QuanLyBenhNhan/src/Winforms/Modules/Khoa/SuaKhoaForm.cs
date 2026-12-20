using QuanLyBenhNhan.App.Modules.Khoa;
using QuanLyBenhNhan.App.Modules.Khoa.Dtos;
using System;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.Khoa
{
    public partial class SuaKhoaForm : Form
    {
        private readonly KhoaModel _khoaModel;
        private readonly KhoaController _khoaController = KhoaFactory.CreateController();

        internal SuaKhoaForm(KhoaModel khoaModel)
        {
            InitializeComponent();

            _khoaModel = khoaModel;

            textBoxTenKhoa.Text = _khoaModel.TenKhoa;
            textBoxMoTa.Text = _khoaModel.MoTa;
        }

        private void buttonHuy_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonLuu_Click(object sender, EventArgs e)
        {
            try
            {
                var updateKhoaDto = new UpdateKhoaDto(
                    _khoaModel.MaKhoa ?? 0,
                    textBoxTenKhoa.Text,
                    textBoxMoTa.Text
                );

                _khoaController.Update(updateKhoaDto);

                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không thể lưu khoa");
            }
        }
    }
}
