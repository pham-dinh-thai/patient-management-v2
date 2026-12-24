using System;

namespace QuanLyBenhNhan.src.App.Modules.BaoCaoThongKe
{
    internal class BaoCaoKhoaFilterDto
    {
        public DateTime From { get; }
        public DateTime To { get; }
        public int? MaKhoa { get; }

        public BaoCaoKhoaFilterDto(DateTime from, DateTime to, int? maKhoa = null)
        {
            if (from.Date > to.Date)
            {
                throw new ArgumentException("Từ ngày không được lớn hơn đến ngày");
            }

            From = from.Date;
            To = to.Date;
            MaKhoa = maKhoa is > 0 ? maKhoa : null;
        }
    }

    internal class BaoCaoThoiGianFilterDto
    {
        public DateTime From { get; }
        public DateTime To { get; }

        public BaoCaoThoiGianFilterDto(DateTime from, DateTime to)
        {
            if (from.Date > to.Date)
            {
                throw new ArgumentException("Từ ngày không được lớn hơn đến ngày");
            }

            From = from.Date;
            To = to.Date;
        }
    }

    internal class BaoCaoNhapVienItem
    {
        public int? MaKhoa { get; set; }
        public string TenKhoa { get; set; } = "";
        public int SoLuotNhapVien { get; set; }
        public int SoBenhNhan { get; set; }
    }

    internal class BaoCaoXuatVienItem
    {
        public int? MaKhoa { get; set; }
        public string TenKhoa { get; set; } = "";
        public int Thang { get; set; }
        public int Nam { get; set; }
        public int SoLuotXuatVien { get; set; }
        public string ThoiGian => $"{Thang:00}/{Nam}";
    }

    internal class BaoCaoThuVienPhiItem
    {
        public int Thang { get; set; }
        public int Nam { get; set; }
        public string ThoiGian => $"{Thang:00}/{Nam}";
        public int SoHoaDon { get; set; }
        public decimal TongChiPhi { get; set; }
        public decimal TienBHYTTra { get; set; }
        public decimal BenhNhanTra { get; set; }
        public decimal DaTamUng { get; set; }
        public decimal SoTienDaThanhToan { get; set; }
        public decimal ConNo { get; set; }
    }

    internal class BaoCaoCongSuatGiuongItem
    {
        public int? MaKhoa { get; set; }
        public string TenKhoa { get; set; } = "";
        public int SoGiuongHoatDong { get; set; }
        public int SoNgay { get; set; }
        public int TongNgayGiuong { get; set; }
        public int NgayGiuongSuDung { get; set; }
        public decimal TyLeSuDung { get; set; }
    }
}
