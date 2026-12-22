using QuanLyBenhNhan.src.App.Modules.Giuong;
using QuanLyBenhNhan.Winforms.Modules.Phong.ReadModels;
using QuanLyBenhNhan.src.App.Modules.Giuong.Dtos;
using QuanLyBenhNhan.src.App.Modules.Phong;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.Giuong
{
    public partial class ThemGiuongForm : Form
    {
        private readonly GiuongController _giuongController = GiuongFactory.CreateController();
        private readonly PhongController _phongController = PhongFactory.CreateController();

        public ThemGiuongForm()
        {
            InitializeComponent();

            LoadDanhSachPhong();
        }

        private void LoadDanhSachPhong()
        {
            comboBoxPhong.DataSource = _phongController.GetAll(null)
                .Select(x => x.ToQuanLyPhongReadModel()).Select(p => new { p.MaPhong, TenHienThi = $"{p.TenPhong} - {p.TenKhoa}" })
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
                var dto = new CreateGiuongDto(
                    Convert.ToInt32(comboBoxPhong.SelectedValue),
                    textBoxTenGiuong.Text,
                    textBoxLoaiGiuong.Text,
                    numericUpDownGiaGiuong.Value,
                    comboBoxTrangThai.Text
                );

                _giuongController.Create(dto);

                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không thể lưu giường");
            }
        }
    }
}
