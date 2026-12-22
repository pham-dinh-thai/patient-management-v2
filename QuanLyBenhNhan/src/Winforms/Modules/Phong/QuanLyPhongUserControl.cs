using QuanLyBenhNhan.src.App.Modules.Phong;
using QuanLyBenhNhan.Winforms.Modules.Phong.ReadModels;
using System.Linq;
using System;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.Phong
{
    public partial class QuanLyPhongUserControl : UserControl
    {
        private readonly PhongController _phongController = PhongFactory.CreateController();

        public QuanLyPhongUserControl()
        {
            InitializeComponent();

            dataGridViewPhong.AutoGenerateColumns = false;
            MaPhong.DataPropertyName = "MaPhong";
            TenPhong.DataPropertyName = "TenPhong";
            TenKhoa.DataPropertyName = "TenKhoa";
            LoaiPhong.DataPropertyName = "LoaiPhong";
            SucChua.DataPropertyName = "SucChua";
            NgayTao.DataPropertyName = "NgayTao";
            NgaySua.DataPropertyName = "NgaySua";

            dataGridViewPhong.DefaultCellStyle.NullValue = "null";
            dataGridViewPhong.AllowUserToAddRows = false;
            dataGridViewPhong.DataError += (_, e) => e.ThrowException = false;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (!DesignMode)
            {
                LoadData(null);
            }
        }

        private void LoadData(string? tuKhoa)
        {
            try
            {
                dataGridViewPhong.DataSource = _phongController.GetAll(tuKhoa).Select(x => x.ToQuanLyPhongReadModel()).ToList();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không tải được danh sách");
            }
        }

        private void buttonTimKiem_Click(object sender, EventArgs e)
        {
            LoadData(textTimKiem.Text);
        }

        private void buttonThemPhong_Click(object sender, EventArgs e)
        {
            using var form = new ThemPhongForm();

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                LoadData(textTimKiem.Text);
            }
        }

        private void buttonSuaPhong_Click(object sender, EventArgs e)
        {
            if (dataGridViewPhong.CurrentRow?.DataBoundItem is not QuanLyPhongReadModel phong)
            {
                return;
            }

            using var form = new SuaPhongForm(phong.ToChiTietPhongReadModel());

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                LoadData(textTimKiem.Text);
            }
        }

        private void buttonXoaPhong_Click(object sender, EventArgs e)
        {
            if (dataGridViewPhong.CurrentRow?.DataBoundItem is not QuanLyPhongReadModel phong)
            {
                return;
            }

            var askingBeforeDelete = MessageBox.Show(
                $"Xoá phòng \"{phong.TenPhong}\"?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (askingBeforeDelete != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _phongController.Delete(phong.MaPhong ?? 0);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không thể xoá phòng");
                return;
            }

            LoadData(textTimKiem.Text);
        }
    }
}
