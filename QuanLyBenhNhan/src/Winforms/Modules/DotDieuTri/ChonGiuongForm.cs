using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.src.App.Modules.Giuong;
using QuanLyBenhNhan.src.App.Modules.PhanGiuong;
using QuanLyBenhNhan.src.App.Modules.PhanGiuong.Dtos;
using QuanLyBenhNhan.Winforms.Modules.DotDieuTri.ReadModels;
using QuanLyBenhNhan.Winforms.Modules.Giuong.ReadModels;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.DotDieuTri
{
    public partial class ChonGiuongForm : Form
    {
        private readonly PhanGiuongController _phanGiuongController = PhanGiuongFactory.CreateController();
        private readonly GiuongController _giuongController = GiuongFactory.CreateController();
        private readonly QuanLyDotDieuTriReadModel _dot;

        public ChonGiuongForm(QuanLyDotDieuTriReadModel dot)
        {
            InitializeComponent();
            _dot = dot;

            bool laChuyenGiuong = dot.MaGiuongHienTai.HasValue;
            string tieuDe = laChuyenGiuong ? "Chuyển giường cho bệnh nhân" : "Chọn giường cho bệnh nhân";
            Text = tieuDe;
            labelTitle.Text = tieuDe;
            labelGiuongMoi.Text = laChuyenGiuong ? "Giường mới" : "Chọn giường";

            labelGiaTriDot.Text = $"#{dot.MaDotDieuTri} - {dot.HoTenBenhNhan} (phiếu nhập #{dot.MaPhieuNhap})";
            labelGiaTriGiuongHienTai.Text = laChuyenGiuong
                ? $"{dot.TenKhoa} - {dot.TenPhong} - {dot.TenGiuong}"
                : "Chưa phân giường";

            LoadGiuongTrong();
        }

        private void LoadGiuongTrong()
        {
            try
            {
                var dsGiuong = _giuongController.GetTinhTrang()
                    .Select(x => x.ToTinhTrangGiuongReadModel())
                    .Where(x => x.TinhTrang == "Trống")
                    .Select(x => new
                    {
                        x.MaGiuong,
                        TenHienThi = $"{x.TenKhoa} - {x.TenPhong} - {x.TenGiuong} ({x.GiaGiuong:N0} đ/ngày)"
                    })
                    .ToList();

                comboBoxGiuong.DisplayMember = "TenHienThi";
                comboBoxGiuong.ValueMember = "MaGiuong";
                comboBoxGiuong.DataSource = dsGiuong;

                buttonLuu.Enabled = dsGiuong.Count > 0;
                if (dsGiuong.Count == 0)
                {
                    MessageBox.Show("Hiện không còn giường trống nào.", "Thông báo");
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không tải được danh sách giường trống");
                buttonLuu.Enabled = false;
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Không tải được danh sách giường trống");
                buttonLuu.Enabled = false;
            }
        }

        private void buttonHuy_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonLuu_Click(object sender, EventArgs e)
        {
            if (comboBoxGiuong.SelectedValue is not int maGiuong)
            {
                MessageBox.Show("Vui lòng chọn giường trống");
                return;
            }

            try
            {
                var dto = new PhanGiuongDto(
                    _dot.MaDotDieuTri ?? 0,
                    maGiuong,
                    textBoxGhiChu.Text
                );

                _phanGiuongController.ChonHoacChuyenGiuong(dto);

                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không thể phân giường");
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Không thể phân giường");
            }
        }
    }
}
