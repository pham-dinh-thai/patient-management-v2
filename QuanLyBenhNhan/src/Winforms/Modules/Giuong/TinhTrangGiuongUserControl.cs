using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.src.App.Modules.Giuong;
using QuanLyBenhNhan.Winforms.Modules.Giuong.ReadModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.Giuong
{
    public partial class TinhTrangGiuongUserControl : UserControl
    {
        private readonly GiuongController _giuongController = GiuongFactory.CreateController();

        public TinhTrangGiuongUserControl()
        {
            InitializeComponent();

            dataGridViewGiuong.AutoGenerateColumns = false;
            TenKhoa.DataPropertyName = "TenKhoa";
            TenPhong.DataPropertyName = "TenPhong";
            TenGiuong.DataPropertyName = "TenGiuong";
            LoaiGiuong.DataPropertyName = "LoaiGiuong";
            TinhTrang.DataPropertyName = "TinhTrang";
            HoTenBenhNhan.DataPropertyName = "HoTenBenhNhan";
            MaPhieuNhapVien.DataPropertyName = "MaPhieuNhapVien";
            NgayNhapVien.DataPropertyName = "NgayNhapVien";

            dataGridViewGiuong.DefaultCellStyle.NullValue = "";
            dataGridViewGiuong.AllowUserToAddRows = false;
            dataGridViewGiuong.DataError += (_, e) => e.ThrowException = false;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (!DesignMode)
            {
                LoadData(null, null);
            }
        }

        private void LoadData(string? tuKhoa, string? tinhTrang)
        {
            try
            {
                List<TinhTrangGiuongReadModel> danhSach = _giuongController.GetTinhTrang(tuKhoa, tinhTrang)
                    .Select(x => x.ToTinhTrangGiuongReadModel())
                    .ToList();

                dataGridViewGiuong.DataSource = danhSach;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không tải được tình trạng giường");
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Không tải được tình trạng giường");
            }
        }

        private void buttonTimKiem_Click(object sender, EventArgs e)
        {
            string? tinhTrang = comboTinhTrang.SelectedIndex > 0
                ? comboTinhTrang.SelectedItem?.ToString()
                : null;

            LoadData(textTimKiem.Text, tinhTrang);
        }
    }
}
