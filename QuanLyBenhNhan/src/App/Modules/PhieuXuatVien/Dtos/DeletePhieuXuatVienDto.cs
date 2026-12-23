using System;

namespace QuanLyBenhNhan.src.App.Modules.PhieuXuatVien.Dtos
{
    internal class DeletePhieuXuatVienDto
    {
        public int MaPhieuXuatVien { get; set; }
        public string LyDoHuy { get; set; }

        public DeletePhieuXuatVienDto(int maPhieuXuatVien, string lyDoHuy)
        {
            if (string.IsNullOrWhiteSpace(lyDoHuy))
            {
                throw new ArgumentException("Lý do huỷ không được để trống");
            }

            lyDoHuy = lyDoHuy.Trim();

            if (lyDoHuy.Length > 255)
            {
                throw new ArgumentException("Lý do huỷ tối đa 255 ký tự");
            }

            MaPhieuXuatVien = maPhieuXuatVien;
            LyDoHuy = lyDoHuy;
        }
    }
}
