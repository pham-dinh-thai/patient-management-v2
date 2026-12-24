using QuanLyBenhNhan.src.App.Modules.BangKeChiPhi;
using QuanLyBenhNhan.src.App.Modules.DotDieuTri;
using System;
using System.Collections.Generic;

namespace QuanLyBenhNhan.src.App.Modules.HoaDonVienPhi
{
    internal class HoaDonVienPhiModel
    {
        public int? MaHoaDon { get; set; }
        public DotDieuTriModel? DotDieuTri { get; set; }
        public int? MaBangKe { get; set; }
        public BangKeChiPhiModel? BangKe { get; set; }
        public decimal TongChiPhi { get; set; }
        public decimal TienBHYTTra { get; set; }
        public decimal BenhNhanTra { get; set; }
        public decimal DaTamUng { get; set; }
        public decimal ConNo { get; set; }
        public decimal SoTienDaThanhToan { get; set; }
        public string TrangThai { get; set; } = "ChuaThanhToan";
        public bool DaThanhToan { get; set; }
        public DateTime? NgayThanhToan { get; set; }
        public bool DaHuy { get; set; }
        public DateTime? DaHuyVaoThoiDiem { get; set; }
        public string? LyDoHuy { get; set; }
        public DateTime? NgayTao { get; set; }
        public DateTime? NgaySua { get; set; }

        public decimal? TyLeHuong { get; set; }
        public string? TenLoaiDoiTuongThanhToan { get; set; }
        public bool? LaBHYT { get; set; }
        public List<ChiTietBangKeModel> ChiTiets { get; set; } = new();

        public string TrangThaiHienThi
        {
            get
            {
                if (DaHuy)
                {
                    return "Đã hủy";
                }
                return TrangThai switch
                {
                    "DaThanhToan" => "Đã thanh toán",
                    "ThanhToanMotPhan" => "Thanh toán một phần",
                    _ => "Chưa thanh toán"
                };
            }
        }
    }

    internal class LoaiDoiTuongThanhToanTheoDot
    {
        public int MaLoai { get; set; }
        public string TenLoai { get; set; } = "";
        public decimal TyLeHuong { get; set; }
        public bool LaBHYT { get; set; }
    }
}
