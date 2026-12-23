using QuanLyBenhNhan.App.Common;
using System;

namespace QuanLyBenhNhan.src.App.Modules.PhieuXuatVien.Dtos
{
    internal class CreatePhieuXuatVienDto
    {
        public static readonly string[] HinhThucRaVienHopLe =
            { "Ra viện", "Chuyển viện", "Xin về", "Tử vong" };

        public int MaDotDieuTri { get; set; }
        public int MaBacSi { get; set; }
        public DateTime NgayXuatVien { get; set; }
        public string ChanDoanRaVien { get; set; }
        public string TinhTrangRaVien { get; set; }
        public string HinhThucRaVien { get; set; }
        public string? LoiDan { get; set; }

        public CreatePhieuXuatVienDto(
            int maDotDieuTri,
            int maBacSi,
            DateTime ngayXuatVien,
            string chanDoanRaVien,
            string tinhTrangRaVien,
            string hinhThucRaVien,
            string? loiDan)
        {
            if (maDotDieuTri <= 0)
            {
                throw new ArgumentException("Vui lòng chọn đợt điều trị");
            }

            if (ngayXuatVien.Date > DateTime.Today)
            {
                throw new ArgumentException("Ngày xuất viện không được lớn hơn hôm nay");
            }

            chanDoanRaVien = chanDoanRaVien?.Trim() ?? string.Empty;
            tinhTrangRaVien = tinhTrangRaVien?.Trim() ?? string.Empty;
            hinhThucRaVien = hinhThucRaVien?.Trim() ?? string.Empty;

            StringValidator.NotNullOrEmpty(chanDoanRaVien);
            StringValidator.NotNullOrEmpty(tinhTrangRaVien);
            StringValidator.MaxLength(chanDoanRaVien, 255);
            StringValidator.MaxLength(tinhTrangRaVien, 100);

            if (!Array.Exists(HinhThucRaVienHopLe, x => x == hinhThucRaVien))
            {
                throw new ArgumentException("Hình thức ra viện không hợp lệ");
            }

            MaDotDieuTri = maDotDieuTri;
            MaBacSi = maBacSi;
            NgayXuatVien = ngayXuatVien.Date;
            ChanDoanRaVien = chanDoanRaVien;
            TinhTrangRaVien = tinhTrangRaVien;
            HinhThucRaVien = hinhThucRaVien;
            LoiDan = string.IsNullOrWhiteSpace(loiDan) ? null : loiDan.Trim();
        }
    }
}
