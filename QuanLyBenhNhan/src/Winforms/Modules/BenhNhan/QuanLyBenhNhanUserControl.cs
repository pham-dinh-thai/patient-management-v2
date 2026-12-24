using QuanLyBenhNhan.src.App.Modules.BenhNhan;
using QuanLyBenhNhan.Winforms.Common;
using QuanLyBenhNhan.Winforms.Modules.BenhNhan.ReadModels;
using System.Linq;
using System;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.BenhNhan
{
    public partial class QuanLyBenhNhanUserControl : UserControl
    {
        private readonly BenhNhanController _benhNhanController = BenhNhanFactory.CreateController();

        public QuanLyBenhNhanUserControl()
        {
            InitializeComponent();

            dataGridViewBenhNhan.AutoGenerateColumns = false;
            MaBenhNhan.DataPropertyName = "MaBenhNhan";
            HoTen.DataPropertyName = "HoTen";
            NgaySinh.DataPropertyName = "NgaySinh";
            GioiTinh.DataPropertyName = "GioiTinh";
            SoCCCD.DataPropertyName = "SoCCCD";
            SoBHYT.DataPropertyName = "SoBHYT";
            SoDienThoai.DataPropertyName = "SoDienThoai";
            NgayTao.DataPropertyName = "NgayTao";
            NgaySua.DataPropertyName = "NgaySua";

            dataGridViewBenhNhan.DefaultCellStyle.NullValue = "null";
            dataGridViewBenhNhan.AllowUserToAddRows = false;
            dataGridViewBenhNhan.DataError += (_, e) => e.ThrowException = false;
            _ = new GridEmptyState(dataGridViewBenhNhan, "Không tìm thấy bệnh nhân phù hợp.");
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
                UseWaitCursor = true;
                dataGridViewBenhNhan.DataSource = _benhNhanController.GetAll(tuKhoa).Select(x => x.ToQuanLyBenhNhanReadModel()).ToList();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không tải được danh sách");
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        private void buttonTimKiem_Click(object sender, EventArgs e)
        {
            LoadData(textTimKiem.Text);
        }

        private void buttonThem_Click(object sender, EventArgs e)
        {
            using var form = new ThemBenhNhanForm();

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                LoadData(textTimKiem.Text);
            }
        }

        private void buttonSua_Click(object sender, EventArgs e)
        {
            if (dataGridViewBenhNhan.CurrentRow?.DataBoundItem is not QuanLyBenhNhanReadModel benhNhan)
            {
                return;
            }

            using var form = new SuaBenhNhanForm(benhNhan.ToChiTietBenhNhanReadModel());

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                LoadData(textTimKiem.Text);
            }
        }

        private void buttonXoa_Click(object sender, EventArgs e)
        {
            if (dataGridViewBenhNhan.CurrentRow?.DataBoundItem is not QuanLyBenhNhanReadModel benhNhan)
            {
                return;
            }

            var askingBeforeDelete = MessageBox.Show(
                $"Xoá bệnh nhân \"{benhNhan.HoTen}\"?",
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
                _benhNhanController.Delete(benhNhan.MaBenhNhan ?? 0);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không thể xoá bệnh nhân");
                return;
            }

            LoadData(textTimKiem.Text);
        }
    }
}
