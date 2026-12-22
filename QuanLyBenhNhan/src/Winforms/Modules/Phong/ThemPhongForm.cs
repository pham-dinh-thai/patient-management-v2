using QuanLyBenhNhan.src.App.Modules.Khoa;
using QuanLyBenhNhan.src.App.Modules.Phong;
using QuanLyBenhNhan.Winforms.Modules.Khoa.ReadModels;
using System.Linq;
using QuanLyBenhNhan.src.App.Modules.Phong.Dtos;
using System;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.Phong
{
    public partial class ThemPhongForm : Form
    {
        private readonly PhongController _phongController = PhongFactory.CreateController();
        private readonly KhoaController _khoaController = KhoaFactory.CreateController();

        public ThemPhongForm()
        {
            InitializeComponent();

            LoadDanhSachKhoa();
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
                var dto = new CreatePhongDto(
                    Convert.ToInt32(comboBoxKhoa.SelectedValue),
                    textBoxTenPhong.Text,
                    textBoxLoaiPhong.Text,
                    (int)numericUpDownSucChua.Value
                );

                _phongController.Create(dto);

                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không thể lưu phòng");
            }
        }
    }
}
