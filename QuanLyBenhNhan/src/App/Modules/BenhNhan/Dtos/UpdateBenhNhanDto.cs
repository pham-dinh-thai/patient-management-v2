using QuanLyBenhNhan.App.Common;
using System;
using System.Linq;

namespace QuanLyBenhNhan.src.App.Modules.BenhNhan.Dtos
{
    internal class UpdateBenhNhanDto
    {
        private static readonly string[] GioiTinhHopLe = { "Nam", "Nữ", "Khác" };

        public int MaBenhNhan { get; set; }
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

        public UpdateBenhNhanDto(
            int maBenhNhan,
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
            if (maBenhNhan <= 0)
            {
                throw new ArgumentException("Bệnh nhân không hợp lệ");
            }

            StringValidator.NotNullOrEmpty(hoTen);
            StringValidator.MaxLength(hoTen, 150);

            CreateBenhNhanDto.KiemTraNgaySinh(ngaySinh);

            if (gioiTinh is not null && !GioiTinhHopLe.Contains(gioiTinh))
            {
                throw new ArgumentException("Giới tính không hợp lệ");
            }

            CreateBenhNhanDto.KiemTraSoCCCD(soCCCD);

            StringValidator.MaxLength(soBHYT ?? string.Empty, 20);
            StringValidator.MaxLength(diaChi ?? string.Empty, 300);
            StringValidator.MaxLength(soDienThoai ?? string.Empty, 20);
            StringValidator.MaxLength(ngheNghiep ?? string.Empty, 150);
            StringValidator.MaxLength(danToc ?? string.Empty, 50);
            StringValidator.MaxLength(nguoiThanLienHe ?? string.Empty, 150);
            StringValidator.MaxLength(sdtNguoiThan ?? string.Empty, 20);

            MaBenhNhan = maBenhNhan;
            HoTen = hoTen.Trim();
            NgaySinh = ngaySinh.Date;
            GioiTinh = string.IsNullOrWhiteSpace(gioiTinh) ? null : gioiTinh.Trim();
            SoCCCD = soCCCD.Trim();
            SoBHYT = CreateBenhNhanDto.CatChuoi(soBHYT);
            DiaChi = CreateBenhNhanDto.CatChuoi(diaChi);
            SoDienThoai = CreateBenhNhanDto.CatChuoi(soDienThoai);
            NgheNghiep = CreateBenhNhanDto.CatChuoi(ngheNghiep);
            DanToc = CreateBenhNhanDto.CatChuoi(danToc);
            NguoiThanLienHe = CreateBenhNhanDto.CatChuoi(nguoiThanLienHe);
            SDTNguoiThan = CreateBenhNhanDto.CatChuoi(sdtNguoiThan);
        }
    }
}
