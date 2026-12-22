using System;

namespace QuanLyBenhNhan.Winforms.Modules.LoaiDoiTuongThanhToan.ReadModels
{
    public class QuanLyLoaiDoiTuongThanhToanReadModel
    {
        public int? MaLoai { get; set; }
        public string? TenLoai { get; set; }
        public decimal? TyLeHuong { get; set; }
        public bool? LaBHYT { get; set; }
        public string? MoTa { get; set; }
        public DateTime? NgayTao { get; set; }
        public DateTime? NgaySua { get; set; }
    }
}
