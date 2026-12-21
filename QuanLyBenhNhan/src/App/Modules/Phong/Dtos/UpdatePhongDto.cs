using QuanLyBenhNhan.App.Common;
using System;

namespace QuanLyBenhNhan.src.App.Modules.Phong.Dtos
{
    internal class UpdatePhongDto
    {
        public int MaPhong { get; set; }
        public int MaKhoa { get; set; }
        public string TenPhong { get; set; } = null!;
        public string? LoaiPhong { get; set; }
        public int SucChua { get; set; }

        public UpdatePhongDto(int maPhong, int maKhoa, string tenPhong, string? loaiPhong, int sucChua)
        {
            if (maPhong <= 0)
            {
                throw new ArgumentException("Phòng không hợp lệ");
            }

            if (maKhoa <= 0)
            {
                throw new ArgumentException("Khoa không hợp lệ");
            }

            StringValidator.NotNullOrEmpty(tenPhong);
            StringValidator.MaxLength(tenPhong, 100);

            if (loaiPhong is not null)
            {
                StringValidator.MaxLength(loaiPhong, 50);
            }

            if (sucChua <= 0)
            {
                throw new ArgumentException("Sức chứa phải lớn hơn 0");
            }

            MaPhong = maPhong;
            MaKhoa = maKhoa;
            TenPhong = tenPhong.Trim();
            LoaiPhong = string.IsNullOrWhiteSpace(loaiPhong) ? null : loaiPhong.Trim();
            SucChua = sucChua;
        }
    }
}
