using QuanLyBenhNhan.App.Common;
using System;

namespace QuanLyBenhNhan.src.App.Modules.DichVu.Dtos
{
    internal class UpdateDichVuDto
    {
        public int MaDichVu { get; set; }
        public string TenDichVu { get; set; } = null!;
        public string? NhomDichVu { get; set; }
        public string? DonViTinh { get; set; }
        public decimal DonGia { get; set; }
        public bool TrongPhamViBHYT { get; set; }

        public UpdateDichVuDto(int maDichVu, string tenDichVu, string? nhomDichVu, string? donViTinh, decimal donGia, bool trongPhamViBHYT)
        {
            if (maDichVu <= 0)
            {
                throw new ArgumentException("Dịch vụ không hợp lệ");
            }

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

            MaDichVu = maDichVu;
            TenDichVu = tenDichVu.Trim();
            NhomDichVu = string.IsNullOrWhiteSpace(nhomDichVu) ? null : nhomDichVu.Trim();
            DonViTinh = string.IsNullOrWhiteSpace(donViTinh) ? null : donViTinh.Trim();
            DonGia = donGia;
            TrongPhamViBHYT = trongPhamViBHYT;
        }
    }
}
