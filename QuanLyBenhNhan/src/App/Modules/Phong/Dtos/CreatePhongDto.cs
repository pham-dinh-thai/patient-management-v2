using QuanLyBenhNhan.App.Common;
using System;

namespace QuanLyBenhNhan.src.App.Modules.Phong.Dtos
{
    internal class CreatePhongDto
    {
        public int MaKhoa { get; set; }
        public string TenPhong { get; set; } = null!;
        public string? LoaiPhong { get; set; }
        public int SucChua { get; set; }

        public CreatePhongDto(int maKhoa, string tenPhong, string? loaiPhong, int sucChua)
        {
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

            MaKhoa = maKhoa;
            TenPhong = tenPhong.Trim();
            LoaiPhong = string.IsNullOrWhiteSpace(loaiPhong) ? null : loaiPhong.Trim();
            SucChua = sucChua;
        }
    }
}
