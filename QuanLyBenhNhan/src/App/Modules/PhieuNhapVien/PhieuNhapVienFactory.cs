using QuanLyBenhNhan.src.App.Modules.Giuong;
using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong;

namespace QuanLyBenhNhan.src.App.Modules.PhieuNhapVien
{
    internal static class PhieuNhapVienFactory
    {
        public static PhieuNhapVienController CreateController()
        {
            return new PhieuNhapVienController(CreateService());
        }

        public static PhieuNhapVienService CreateService()
        {
            return new PhieuNhapVienService(
                CreateRepository(), 
                NhatKyHoatDongFactory.CreateRepository(), 
                GiuongFactory.CreateRepository()
            );
        }

        public static PhieuNhapVienRepository CreateRepository()
        {
            return new PhieuNhapVienRepository();
        }
    }
}
