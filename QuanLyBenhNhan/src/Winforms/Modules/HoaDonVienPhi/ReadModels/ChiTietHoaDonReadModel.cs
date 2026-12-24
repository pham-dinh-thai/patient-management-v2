namespace QuanLyBenhNhan.Winforms.Modules.HoaDonVienPhi.ReadModels
{
    public class ChiTietHoaDonReadModel
    {
        public int? MaChiTiet { get; set; }
        public int? MaDichVu { get; set; }
        public string? TenKhoanMuc { get; set; }
        public string? DonViTinh { get; set; }
        public int? SoLuong { get; set; }
        public decimal? DonGia { get; set; }
        public decimal? ThanhTien { get; set; }
        public bool? TrongPhamViBHYT { get; set; }
        public decimal? GiaTranBHYT { get; set; }
        public string TrongPhamViBHYTHienThi { get; set; } = "";
    }
}
