namespace QuanLyBenhNhan.Winforms.Modules.BaoCaoThongKe.ReadModels
{
    public class BaoCaoNhapVienReadModel
    {
        public string TenKhoa { get; set; } = "";
        public int SoLuotNhapVien { get; set; }
        public int SoBenhNhan { get; set; }
    }

    public class BaoCaoXuatVienReadModel
    {
        public string TenKhoa { get; set; } = "";
        public string ThoiGian { get; set; } = "";
        public int SoLuotXuatVien { get; set; }
    }

    public class BaoCaoThuVienPhiReadModel
    {
        public string ThoiGian { get; set; } = "";
        public int SoHoaDon { get; set; }
        public decimal TongChiPhi { get; set; }
        public decimal TienBHYTTra { get; set; }
        public decimal BenhNhanTra { get; set; }
        public decimal DaTamUng { get; set; }
        public decimal SoTienDaThanhToan { get; set; }
        public decimal ConNo { get; set; }
    }

    public class BaoCaoCongSuatGiuongReadModel
    {
        public string TenKhoa { get; set; } = "";
        public int SoGiuongHoatDong { get; set; }
        public int SoNgay { get; set; }
        public int TongNgayGiuong { get; set; }
        public int NgayGiuongSuDung { get; set; }
        public decimal TyLeSuDung { get; set; }
    }
}
