using QuanLyBenhNhan.App.Common;

namespace QuanLyBenhNhan.src.App.Modules.PhieuNhapVien.Dtos
{
    internal class UpdatePhieuNhapVienDto
    {
        public int MaPhieuNhapVien { get; set; }
        public int MaBenhNhan { get; set; }
        public int MaLoaiDoiTuongThanhToan { get; set; }
        public int MaGiuong { get; set; }
        public int MaBacSi { get; set; }
        public string LyDoNhapVien { get; set; }
        public string ChanDoanSoBo { get; set; }
        public string? GhiChu { get; set; }

        public UpdatePhieuNhapVienDto(
            int maPhieuNhapVien,
            int maBenhNhan,
            int maLoaiDoiTuongThanhToan,
            int maGiuong,
            int maBacSi,
            string lyDoNhapVien,
            string chanDoanSoBo,
            string ghiChu
        )
        {
            StringValidator.NotNullOrEmpty(lyDoNhapVien);
            StringValidator.NotNullOrEmpty(chanDoanSoBo);
            StringValidator.MaxLength(lyDoNhapVien, 255);
            StringValidator.MaxLength(chanDoanSoBo, 255);

            MaPhieuNhapVien = maPhieuNhapVien;
            MaBenhNhan = maBenhNhan;
            MaLoaiDoiTuongThanhToan = maLoaiDoiTuongThanhToan;
            MaGiuong = maGiuong;
            MaBacSi = maBacSi;
            LyDoNhapVien = lyDoNhapVien;
            ChanDoanSoBo = chanDoanSoBo;
            GhiChu = string.IsNullOrEmpty(ghiChu) ? null : ghiChu.Trim();
        }
    }
}
