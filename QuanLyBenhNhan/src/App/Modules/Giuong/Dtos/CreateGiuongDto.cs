using QuanLyBenhNhan.App.Common;
using System;
using System.Linq;

namespace QuanLyBenhNhan.src.App.Modules.Giuong.Dtos
{
    internal class CreateGiuongDto
    {
        private static readonly string[] TrangThaiHopLe = { "Trống", "Đang dùng", "Bảo trì" };

        public int MaPhong { get; set; }
        public string TenGiuong { get; set; } = null!;
        public string? LoaiGiuong { get; set; }
        public decimal GiaGiuong { get; set; }
        public string TrangThai { get; set; } = null!;

        public CreateGiuongDto(int maPhong, string tenGiuong, string? loaiGiuong, decimal giaGiuong, string trangThai)
        {
            if (maPhong <= 0)
            {
                throw new ArgumentException("Phòng không hợp lệ");
            }

            StringValidator.NotNullOrEmpty(tenGiuong);
            StringValidator.MaxLength(tenGiuong, 50);

            if (loaiGiuong is not null)
            {
                StringValidator.MaxLength(loaiGiuong, 50);
            }

            if (giaGiuong < 0)
            {
                throw new ArgumentException("Giá giường không được âm");
            }

            if (!TrangThaiHopLe.Contains(trangThai))
            {
                throw new ArgumentException("Trạng thái giường không hợp lệ");
            }

            MaPhong = maPhong;
            TenGiuong = tenGiuong.Trim();
            LoaiGiuong = string.IsNullOrWhiteSpace(loaiGiuong) ? null : loaiGiuong.Trim();
            GiaGiuong = giaGiuong;
            TrangThai = trangThai;
        }
    }
}
