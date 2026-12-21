using System;

namespace QuanLyBenhNhan.src.App.Modules.LoaiDoiTuongThanhToan
{
    internal class LoaiDoiTuongThanhToanModel
    {
        public int? MaLoai { get; set; }
        public string? TenLoai { get; set; }
        public decimal? TyLeHuong { get; set; }
        public bool? LaBHYT { get; set; }
        public string? MoTa { get; set; }
        public bool? DaXoa { get; set; }
        public DateTime? DaXoaVaoThoiDiem { get; set; }
        public DateTime? NgayTao { get; set; }
        public DateTime? NgaySua { get; set; }
    }
}
