using QuanLyBenhNhan.App.Common;
using System;
using System.Linq;

namespace QuanLyBenhNhan.src.App.Modules.BenhNhan.Dtos
{
    internal class CreateBenhNhanDto
    {
        private static readonly string[] GioiTinhHopLe = { "Nam", "Nữ", "Khác" };

        public string HoTen { get; set; } = null!;
        public DateTime NgaySinh { get; set; }
        public string? GioiTinh { get; set; }
        public string SoCCCD { get; set; } = null!;
        public string? SoBHYT { get; set; }
        public string? DiaChi { get; set; }
        public string? SoDienThoai { get; set; }
        public string? NgheNghiep { get; set; }
        public string? DanToc { get; set; }
        public string? NguoiThanLienHe { get; set; }
        public string? SDTNguoiThan { get; set; }

        public CreateBenhNhanDto(
            string hoTen,
            DateTime ngaySinh,
            string? gioiTinh,
            string soCCCD,
            string? soBHYT,
            string? diaChi,
            string? soDienThoai,
            string? ngheNghiep,
            string? danToc,
            string? nguoiThanLienHe,
            string? sdtNguoiThan
        )
        {
            StringValidator.NotNullOrEmpty(hoTen);
            StringValidator.MaxLength(hoTen, 150);

            KiemTraNgaySinh(ngaySinh);

            if (gioiTinh is not null && !GioiTinhHopLe.Contains(gioiTinh))
            {
                throw new ArgumentException("Giới tính không hợp lệ");
            }

            KiemTraSoCCCD(soCCCD);

            StringValidator.MaxLength(soBHYT ?? string.Empty, 20);
            StringValidator.MaxLength(diaChi ?? string.Empty, 300);
            StringValidator.MaxLength(soDienThoai ?? string.Empty, 20);
            StringValidator.MaxLength(ngheNghiep ?? string.Empty, 150);
            StringValidator.MaxLength(danToc ?? string.Empty, 50);
            StringValidator.MaxLength(nguoiThanLienHe ?? string.Empty, 150);
            StringValidator.MaxLength(sdtNguoiThan ?? string.Empty, 20);

            HoTen = hoTen.Trim();
            NgaySinh = ngaySinh.Date;
            GioiTinh = string.IsNullOrWhiteSpace(gioiTinh) ? null : gioiTinh.Trim();
            SoCCCD = soCCCD.Trim();
            SoBHYT = CatChuoi(soBHYT);
            DiaChi = CatChuoi(diaChi);
            SoDienThoai = CatChuoi(soDienThoai);
            NgheNghiep = CatChuoi(ngheNghiep);
            DanToc = CatChuoi(danToc);
            NguoiThanLienHe = CatChuoi(nguoiThanLienHe);
            SDTNguoiThan = CatChuoi(sdtNguoiThan);
        }

        internal static void KiemTraNgaySinh(DateTime ngaySinh)
        {
            if (ngaySinh.Date > DateTime.Today)
            {
                throw new ArgumentException("Ngày sinh không được ở tương lai");
            }

            if (ngaySinh.Date < new DateTime(1900, 1, 1))
            {
                throw new ArgumentException("Ngày sinh không hợp lệ");
            }
        }

        internal static void KiemTraSoCCCD(string soCCCD)
        {
            string so = soCCCD?.Trim() ?? string.Empty;

            if (so.Length is < 9 or > 20 || !so.All(char.IsDigit))
            {
                throw new ArgumentException("Số CCCD phải là 9 đến 20 chữ số");
            }
        }

        internal static string? CatChuoi(string? giaTri)
        {
            return string.IsNullOrWhiteSpace(giaTri) ? null : giaTri.Trim();
        }
    }
}
