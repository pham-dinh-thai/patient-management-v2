using QuanLyBenhNhan.src.App.Modules.Khoa;
using QuanLyBenhNhan.Winforms.Modules.Khoa.ReadModels;
using QuanLyBenhNhan.src.App.Modules.Khoa.Dtos;
using System;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.Khoa
{
    public partial class SuaKhoaForm : Form
    {
        private readonly ChiTietKhoaReadModel _khoaModel;
        private readonly KhoaController _khoaController = KhoaFactory.CreateController();

        internal SuaKhoaForm(ChiTietKhoaReadModel khoaModel)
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
