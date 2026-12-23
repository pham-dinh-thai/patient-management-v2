using QuanLyBenhNhan.App.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.src.App.Modules.PhieuNhapVien.Dtos
{
    internal class CreatePhieuNhapVienDto
    {
        public int MaBenhNhan { get; set; }
        public int MaLoaiDoiTuongThanhToan { get; set; }
        public int MaGiuong { get; set; }
        public int MaBacSi { get; set; }
        public string LyDoNhapVien { get; set; }
        public string ChanDoanSoBo { get; set; }
        public string? GhiChu { get; set; }

        public CreatePhieuNhapVienDto(
            int maBenhNhan,
            int maLoaiDoiTuongThanhToan,
            int maGiuong,
            int maBacSi,
            string lyDoNhapVien,
            string chanDoanSoBo,
            string ghiChu
        )
        {
            if (maBenhNhan <= 0 || maLoaiDoiTuongThanhToan <= 0 || maGiuong <= 0 || maBacSi <= 0)
            {
                throw new ArgumentException("Vui lòng chọn đủ bệnh nhân, đối tượng thanh toán, giường và bác sĩ");
            }

            lyDoNhapVien = lyDoNhapVien?.Trim() ?? string.Empty;
            chanDoanSoBo = chanDoanSoBo?.Trim() ?? string.Empty;

            StringValidator.NotNullOrEmpty(lyDoNhapVien);
            StringValidator.NotNullOrEmpty(chanDoanSoBo);
            StringValidator.MaxLength(lyDoNhapVien, 255);
            StringValidator.MaxLength(chanDoanSoBo, 255);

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
