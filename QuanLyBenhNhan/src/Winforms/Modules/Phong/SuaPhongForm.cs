using QuanLyBenhNhan.src.App.Modules.Khoa;
using QuanLyBenhNhan.src.App.Modules.Phong;
using QuanLyBenhNhan.Winforms.Modules.Khoa.ReadModels;
using QuanLyBenhNhan.Winforms.Modules.Phong.ReadModels;
using System.Linq;
using QuanLyBenhNhan.src.App.Modules.Phong.Dtos;
using System;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.Phong
{
    public partial class SuaPhongForm : Form
    {
        private readonly ChiTietPhongReadModel _phongModel;
        private readonly PhongController _phongController = PhongFactory.CreateController();
        private readonly KhoaController _khoaController = KhoaFactory.CreateController();

        internal SuaPhongForm(ChiTietPhongReadModel phongModel)
        {
            InitializeComponent();

            _phongModel = phongModel;

            LoadDanhSachKhoa();

            comboBoxKhoa.SelectedValue = Convert.ToInt32(_phongModel.MaKhoa ?? 0);
            textBoxTenPhong.Text = _phongModel.TenPhong;
            textBoxLoaiPhong.Text = _phongModel.LoaiPhong;
            numericUpDownSucChua.Value = _phongModel.SucChua ?? 1;
        }

        private void LoadDanhSachKhoa()
        {
            comboBoxKhoa.DataSource = _khoaController.GetAll(null).Select(x => x.ToQuanLyKhoaReadModel()).ToList();
            comboBoxKhoa.DisplayMember = "TenKhoa";
            comboBoxKhoa.ValueMember = "MaKhoa";
        }

        private void buttonHuy_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonLuu_Click(object sender, EventArgs e)
        {
            try
            {
                var dto = new UpdatePhongDto(
                    _phongModel.MaPhong ?? 0,
                    Convert.ToInt32(comboBoxKhoa.SelectedValue),
                    textBoxTenPhong.Text,
                    textBoxLoaiPhong.Text,
                    (int)numericUpDownSucChua.Value
                );

                _phongController.Update(dto);

                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không thể lưu phòng");
            }
        }
    }
}
