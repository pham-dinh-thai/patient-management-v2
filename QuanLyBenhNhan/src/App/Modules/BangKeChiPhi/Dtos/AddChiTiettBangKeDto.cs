using QuanLyBenhNhan.App.Common;
using System;

namespace QuanLyBenhNhan.src.App.Modules.BangKeChiPhi.Dtos
{
    internal class AddChiTiettBangKeDto
    {
        public int MaBangKe { get; set; }
        public int? MaDichVu { get; set; }
        public string TenKhoanMuc { get; set; }
        public string? DonViTinh { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public bool TrongPhamViBHYT { get; set; }
        public decimal? GiaTranBHYT { get; set; }

        public AddChiTiettBangKeDto(
            int maBangKe,
            string tenKhoanMuc,
            int soLuong,
            decimal donGia,
            bool trongPhamViBHYT,
            int? maDichVu = null,
            string? donViTinh = null,
            decimal? giaTranBHYT = null
        )
        {
            if (maBangKe <= 0)
            {
                throw new ArgumentException("Bảng kê chi phí không hợp lệ");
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

            MaBangKe = maBangKe;
            MaDichVu = maDichVu is > 0 ? maDichVu : null;
            TenKhoanMuc = tenKhoanMuc.Trim();
            DonViTinh = string.IsNullOrWhiteSpace(donViTinh) ? null : donViTinh.Trim();
            SoLuong = soLuong;
            DonGia = donGia;
            TrongPhamViBHYT = trongPhamViBHYT;
            GiaTranBHYT = giaTranBHYT;
        }
    }
}
