using QuanLyBenhNhan.src.App.Modules.DichVu;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.Xml;
using System.Text;

namespace QuanLyBenhNhan.src.App.Modules.BangKeChiPhi
{
    internal class ChiTietBangKeModel
    {
        public int? MaChiTiet { get; set; }
        public BangKeChiPhiModel? BangKe { get; set; }
        public DichVuModel? MaDichVu { get; set; }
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
