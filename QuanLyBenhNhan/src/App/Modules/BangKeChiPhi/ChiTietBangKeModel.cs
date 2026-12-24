using QuanLyBenhNhan.src.App.Modules.DichVu;
using System;

namespace QuanLyBenhNhan.src.App.Modules.BangKeChiPhi
{
    internal class ChiTietBangKeModel
    {
        public int? MaChiTiet { get; set; }
        public int? MaBangKe { get; set; }
        public int? MaDichVu { get; set; }
        public DichVuModel? DichVu { get; set; }
        public string? TenKhoanMuc { get; set; }
        public string? DonViTinh { get; set; }
        public int? SoLuong { get; set; }
        public decimal? DonGia { get; set; }
        public decimal? ThanhTien { get; set; }
        public bool? TrongPhamViBHYT { get; set; }
        public decimal? GiaTranBHYT { get; set; }
        public bool? DaXoa { get; set; }
        public DateTime? DaXoaVaoThoiDiem { get; set; }
        public DateTime? NgayTao { get; set; }
        public DateTime? NgaySua { get; set; }
    }
}
