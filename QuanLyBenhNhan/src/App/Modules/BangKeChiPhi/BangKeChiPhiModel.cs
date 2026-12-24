using QuanLyBenhNhan.src.App.Modules.DotDieuTri;
using System;
using System.Collections.Generic;

namespace QuanLyBenhNhan.src.App.Modules.BangKeChiPhi
{
    internal class BangKeChiPhiModel
    {
        public int? MaBangKe { get; set; }
        public DotDieuTriModel? DotDieuTri { get; set; }
        public DateTime? NgayLap { get; set; }
        public decimal? TongTien { get; set; }
        public bool? DaChot { get; set; }
        public DateTime? DaChotVaoThoiDiem { get; set; }
        public bool? DaHuy { get; set; }
        public DateTime? DaHuyVaoThoiDiem { get; set; }
        public string? LyDoHuy { get; set; }
        public DateTime? NgayTao { get; set; }
        public DateTime? NgaySua { get; set; }

        public List<ChiTietBangKeModel> ChiTiets { get; set; } = new();
    }

    internal class PhanGiuongTinhTien
    {
        public int MaPhanGiuong { get; set; }
        public int MaGiuong { get; set; }
        public string TenGiuong { get; set; } = "";
        public string TenPhong { get; set; } = "";
        public string TenKhoa { get; set; } = "";
        public decimal GiaGiuong { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime? NgayKetThuc { get; set; }
        public DateTime? NgayRa { get; set; }
        public string TrangThaiDot { get; set; } = "";
    }

    internal class DotDieuTriLapBangKeInfo
    {
        public int MaDotDieuTri { get; set; }
        public int MaPhieuNhap { get; set; }
        public string TrangThai { get; set; } = "";
        public DateTime? NgayRa { get; set; }
        public bool DotDaXoa { get; set; }
        public bool BenhNhanDaXoa { get; set; }
        public bool PhieuNhapDaHuy { get; set; }
        public int? MaBangKeHieuLuc { get; set; }
        public int? MaHoaDonHieuLuc { get; set; }
    }
}
