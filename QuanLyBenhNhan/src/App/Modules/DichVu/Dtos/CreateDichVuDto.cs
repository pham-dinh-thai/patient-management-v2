using QuanLyBenhNhan.App.Common;
using System;

namespace QuanLyBenhNhan.src.App.Modules.DichVu.Dtos
{
    internal class CreateDichVuDto
    {
        public string TenDichVu { get; set; } = null!;
        public string? NhomDichVu { get; set; }
        public string? DonViTinh { get; set; }
        public decimal DonGia { get; set; }
        public bool TrongPhamViBHYT { get; set; }

        public CreateDichVuDto(string tenDichVu, string? nhomDichVu, string? donViTinh, decimal donGia, bool trongPhamViBHYT)
        {
            StringValidator.NotNullOrEmpty(tenDichVu);
            StringValidator.MaxLength(tenDichVu, 200);

            if (nhomDichVu is not null)
            {
                StringValidator.MaxLength(nhomDichVu, 100);
            }

            if (donViTinh is not null)
            {
                StringValidator.MaxLength(donViTinh, 50);
            }

            if (donGia < 0)
            {
                throw new ArgumentException("Đơn giá không được âm");
            }

            TenDichVu = tenDichVu.Trim();
            NhomDichVu = string.IsNullOrWhiteSpace(nhomDichVu) ? null : nhomDichVu.Trim();
            DonViTinh = string.IsNullOrWhiteSpace(donViTinh) ? null : donViTinh.Trim();
            DonGia = donGia;
            TrongPhamViBHYT = trongPhamViBHYT;
        }
    }
}
