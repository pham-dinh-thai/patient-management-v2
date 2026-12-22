using QuanLyBenhNhan.src.App.Modules.BenhNhan;
using QuanLyBenhNhan.Winforms.Modules.BenhNhan.ReadModels;
using QuanLyBenhNhan.src.App.Modules.BenhNhan.Dtos;
using System;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.BenhNhan
{
    public partial class SuaBenhNhanForm : Form
    {
        private readonly ChiTietBenhNhanReadModel _benhNhanModel;
        private readonly BenhNhanController _benhNhanController = BenhNhanFactory.CreateController();

        internal SuaBenhNhanForm(ChiTietBenhNhanReadModel benhNhanModel)
        {
            InitializeComponent();

            _benhNhanModel = benhNhanModel;

            textBoxHoTen.Text = _benhNhanModel.HoTen;
            dateTimePickerNgaySinh.Value = _benhNhanModel.NgaySinh ?? DateTime.Today;
            comboBoxGioiTinh.Text = _benhNhanModel.GioiTinh ?? string.Empty;
            textBoxSoCCCD.Text = _benhNhanModel.SoCCCD;
            textBoxSoBHYT.Text = _benhNhanModel.SoBHYT;
            textBoxDiaChi.Text = _benhNhanModel.DiaChi;
            textBoxSoDienThoai.Text = _benhNhanModel.SoDienThoai;
            textBoxNgheNghiep.Text = _benhNhanModel.NgheNghiep;
            textBoxDanToc.Text = _benhNhanModel.DanToc;
            textBoxNguoiThanLienHe.Text = _benhNhanModel.NguoiThanLienHe;
            textBoxSDTNguoiThan.Text = _benhNhanModel.SDTNguoiThan;
        }

        private void buttonHuy_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonLuu_Click(object sender, EventArgs e)
        {
            try
            {
                var dto = new UpdateBenhNhanDto(
                    _benhNhanModel.MaBenhNhan ?? 0,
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

                _benhNhanController.Update(dto);

                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không thể lưu bệnh nhân");
            }
        }
    }
}
