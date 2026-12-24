using QuanLyBenhNhan.src.App.Modules.BaoCaoThongKe;

namespace QuanLyBenhNhan.Winforms.Modules.BaoCaoThongKe.ReadModels
{
    internal static class BaoCaoReadModelMapper
    {
        public static BaoCaoNhapVienReadModel ToReadModel(this BaoCaoNhapVienItem item)
        {
            return new BaoCaoNhapVienReadModel
            {
                TenKhoa = item.TenKhoa,
                SoLuotNhapVien = item.SoLuotNhapVien,
                SoBenhNhan = item.SoBenhNhan
            };
        }

        public static BaoCaoXuatVienReadModel ToReadModel(this BaoCaoXuatVienItem item)
        {
            return new BaoCaoXuatVienReadModel
            {
                TenKhoa = item.TenKhoa,
                ThoiGian = item.ThoiGian,
                SoLuotXuatVien = item.SoLuotXuatVien
            };
        }

        public static BaoCaoThuVienPhiReadModel ToReadModel(this BaoCaoThuVienPhiItem item)
        {
            return new BaoCaoThuVienPhiReadModel
            {
                ThoiGian = item.ThoiGian,
                SoHoaDon = item.SoHoaDon,
                TongChiPhi = item.TongChiPhi,
                TienBHYTTra = item.TienBHYTTra,
                BenhNhanTra = item.BenhNhanTra,
                DaTamUng = item.DaTamUng,
                SoTienDaThanhToan = item.SoTienDaThanhToan,
                ConNo = item.ConNo
            };
        }

        public static BaoCaoCongSuatGiuongReadModel ToReadModel(this BaoCaoCongSuatGiuongItem item)
        {
            return new BaoCaoCongSuatGiuongReadModel
            {
                TenKhoa = item.TenKhoa,
                SoGiuongHoatDong = item.SoGiuongHoatDong,
                SoNgay = item.SoNgay,
                TongNgayGiuong = item.TongNgayGiuong,
                NgayGiuongSuDung = item.NgayGiuongSuDung,
                TyLeSuDung = item.TyLeSuDung
            };
        }
    }
}
