using QuanLyBenhNhan.App.Modules.Giuong;
using QuanLyBenhNhan.App.Modules.Giuong.Dtos;
using QuanLyBenhNhan.App.Modules.Phong;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.Giuong
{
    public partial class SuaGiuongForm : Form
    {
        private readonly GiuongModel _giuongModel;
        private readonly GiuongController _giuongController = GiuongFactory.CreateController();
        private readonly PhongController _phongController = PhongFactory.CreateController();

        internal SuaGiuongForm(GiuongModel giuongModel)
        {
            InitializeComponent();

            _giuongModel = giuongModel;

            LoadDanhSachPhong();

            comboBoxPhong.SelectedValue = Convert.ToInt32(_giuongModel.MaPhong ?? 0);
            textBoxTenGiuong.Text = _giuongModel.TenGiuong;
            textBoxLoaiGiuong.Text = _giuongModel.LoaiGiuong;
            numericUpDownGiaGiuong.Value = _giuongModel.GiaGiuong ?? 0;
            comboBoxTrangThai.Text = _giuongModel.TrangThai ?? "Trống";
        }

        private void LoadDanhSachPhong()
        {
            comboBoxPhong.DataSource = _phongController.GetAll(null)
                .Select(p => new { p.MaPhong, TenHienThi = $"{p.TenPhong} - {p.TenKhoa}" })
                .ToList();
            comboBoxPhong.DisplayMember = "TenHienThi";
            comboBoxPhong.ValueMember = "MaPhong";
        }

        private void buttonHuy_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonLuu_Click(object sender, EventArgs e)
        {
            try
            {
                var dto = new UpdateGiuongDto(
                    _giuongModel.MaGiuong ?? 0,
                    Convert.ToInt32(comboBoxPhong.SelectedValue),
                    textBoxTenGiuong.Text,
                    textBoxLoaiGiuong.Text,
                    numericUpDownGiaGiuong.Value,
                    comboBoxTrangThai.Text
                );

                _giuongController.Update(dto);

                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không thể lưu giường");
            }
        }
    }
}
