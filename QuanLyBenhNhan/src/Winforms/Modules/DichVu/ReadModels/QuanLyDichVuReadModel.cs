using System;

namespace QuanLyBenhNhan.Winforms.Modules.DichVu.ReadModels
{
    public class QuanLyDichVuReadModel
    {
        public int? MaDichVu { get; set; }
        public string? TenDichVu { get; set; }
        public string? NhomDichVu { get; set; }
        public string? DonViTinh { get; set; }
        public decimal? DonGia { get; set; }
        public bool? TrongPhamViBHYT { get; set; }
        public DateTime? NgayTao { get; set; }
        public DateTime? NgaySua { get; set; }
    }
}
