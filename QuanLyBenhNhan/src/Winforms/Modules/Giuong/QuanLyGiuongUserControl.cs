using QuanLyBenhNhan.src.App.Modules.Giuong;
using QuanLyBenhNhan.Winforms.Modules.Giuong.ReadModels;
using System.Linq;
using System;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.Giuong
{
    public partial class QuanLyGiuongUserControl : UserControl
    {
        private readonly GiuongController _giuongController = GiuongFactory.CreateController();

        public QuanLyGiuongUserControl()
        {
            InitializeComponent();

            dataGridViewGiuong.AutoGenerateColumns = false;
            MaGiuong.DataPropertyName = "MaGiuong";
            TenGiuong.DataPropertyName = "TenGiuong";
            TenPhong.DataPropertyName = "TenPhong";
            TenKhoa.DataPropertyName = "TenKhoa";
            LoaiGiuong.DataPropertyName = "LoaiGiuong";
            GiaGiuong.DataPropertyName = "GiaGiuong";
            TrangThai.DataPropertyName = "TrangThai";
            NgayTao.DataPropertyName = "NgayTao";
            NgaySua.DataPropertyName = "NgaySua";

            dataGridViewGiuong.DefaultCellStyle.NullValue = "null";
            dataGridViewGiuong.AllowUserToAddRows = false;
            dataGridViewGiuong.DataError += (_, e) => e.ThrowException = false;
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
                dataGridViewGiuong.DataSource = _giuongController.GetAll(tuKhoa).Select(x => x.ToQuanLyGiuongReadModel()).ToList();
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

        private void buttonThemGiuong_Click(object sender, EventArgs e)
        {
            using var form = new ThemGiuongForm();

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                LoadData(textTimKiem.Text);
            }
        }

        private void buttonSuaGiuong_Click(object sender, EventArgs e)
        {
            if (dataGridViewGiuong.CurrentRow?.DataBoundItem is not QuanLyGiuongReadModel giuong)
            {
                return;
            }

            using var form = new SuaGiuongForm(giuong.ToChiTietGiuongReadModel());

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                LoadData(textTimKiem.Text);
            }
        }

        private void buttonXoaGiuong_Click(object sender, EventArgs e)
        {
            if (dataGridViewGiuong.CurrentRow?.DataBoundItem is not QuanLyGiuongReadModel giuong)
            {
                return;
            }

            var askingBeforeDelete = MessageBox.Show(
                $"Xoá giường \"{giuong.TenGiuong}\"?",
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
                _giuongController.Delete(giuong.MaGiuong ?? 0);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không thể xoá giường");
                return;
            }

            LoadData(textTimKiem.Text);
        }
    }
}
