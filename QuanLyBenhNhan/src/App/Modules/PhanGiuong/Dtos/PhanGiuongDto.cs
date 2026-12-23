using System;

namespace QuanLyBenhNhan.src.App.Modules.PhanGiuong.Dtos
{
    internal class PhanGiuongDto
    {
        public int MaDotDieuTri { get; set; }
        public int MaGiuong { get; set; }
        public string? GhiChu { get; set; }

        public PhanGiuongDto(int maDotDieuTri, int maGiuong, string? ghiChu = null)
        {
            if (maDotDieuTri <= 0)
            {
                throw new ArgumentException("Vui lòng chọn đợt điều trị hợp lệ");
            }

            if (maGiuong <= 0)
            {
                throw new ArgumentException("Vui lòng chọn giường hợp lệ");
            }

            MaDotDieuTri = maDotDieuTri;
            MaGiuong = maGiuong;
            GhiChu = string.IsNullOrWhiteSpace(ghiChu) ? null : ghiChu.Trim();
        }
    }
}
