using QuanLyBenhNhan.App.Common;
using System;

namespace QuanLyBenhNhan.src.App.Modules.BangKeChiPhi.Dtos
{
    internal class UpdateChiTietBangKeDto
    {
        public int MaChiTiet { get; set; }
        public string TenKhoanMuc { get; set; }
        public string? DonViTinh { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public bool TrongPhamViBHYT { get; set; }
        public decimal? GiaTranBHYT { get; set; }

        public UpdateChiTietBangKeDto(
            int maChiTiet,
            string tenKhoanMuc,
            int soLuong,
            decimal donGia,
            bool trongPhamViBHYT,
            string? donViTinh = null,
            decimal? giaTranBHYT = null
        )
        {
            if (maChiTiet <= 0)
            {
                throw new ArgumentException("Chi tiết bảng kê không hợp lệ");
            }
            StringValidator.NotNullOrEmpty(tenKhoanMuc);
            if (string.IsNullOrWhiteSpace(tenKhoanMuc))
            {
                throw new ArgumentException("Tên khoản mục không được bỏ trống");
            }
            if (soLuong <= 0)
            {
                throw new ArgumentException("Số lượng phải lớn hơn 0");
            }
            if (donGia < 0)
            {
                throw new ArgumentException("Đơn giá không được âm");
            }
            if (giaTranBHYT.HasValue && giaTranBHYT < 0)
            {
                throw new ArgumentException("Giá trần BHYT không được âm");
            }

            MaChiTiet = maChiTiet;
            TenKhoanMuc = tenKhoanMuc.Trim();
            DonViTinh = string.IsNullOrWhiteSpace(donViTinh) ? null : donViTinh.Trim();
            SoLuong = soLuong;
            DonGia = donGia;
            TrongPhamViBHYT = trongPhamViBHYT;
            GiaTranBHYT = giaTranBHYT;
        }
    }
}
