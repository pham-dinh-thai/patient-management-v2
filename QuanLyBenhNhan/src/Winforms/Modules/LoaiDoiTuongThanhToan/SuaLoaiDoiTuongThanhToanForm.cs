using QuanLyBenhNhan.src.App.Modules.LoaiDoiTuongThanhToan;
using QuanLyBenhNhan.Winforms.Modules.LoaiDoiTuongThanhToan.ReadModels;
using QuanLyBenhNhan.src.App.Modules.LoaiDoiTuongThanhToan.Dtos;
using System;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.LoaiDoiTuongThanhToan
{
    public partial class SuaLoaiDoiTuongThanhToanForm : Form
    {
        private readonly ChiTietLoaiDoiTuongThanhToanReadModel _loaiModel;
        private readonly LoaiDoiTuongThanhToanController _loaiController =
            LoaiDoiTuongThanhToanFactory.CreateController();

        internal SuaLoaiDoiTuongThanhToanForm(ChiTietLoaiDoiTuongThanhToanReadModel loaiModel)
        {
            InitializeComponent();

            _loaiModel = loaiModel;

            textBoxTenLoai.Text = _loaiModel.TenLoai;
            numericUpDownTyLeHuong.Value = _loaiModel.TyLeHuong ?? 0;
            checkBoxLaBHYT.Checked = _loaiModel.LaBHYT ?? false;
            textBoxMoTa.Text = _loaiModel.MoTa;
        }

        private void buttonHuy_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonLuu_Click(object sender, EventArgs e)
        {
            try
            {
                var dto = new UpdateLoaiDoiTuongThanhToanDto(
                    _loaiModel.MaLoai ?? 0,
                    textBoxTenLoai.Text,
                    numericUpDownTyLeHuong.Value,
                    checkBoxLaBHYT.Checked,
                    textBoxMoTa.Text
                );

                _loaiController.Update(dto);

                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không thể lưu loại đối tượng thanh toán");
            }
        }
    }
}
