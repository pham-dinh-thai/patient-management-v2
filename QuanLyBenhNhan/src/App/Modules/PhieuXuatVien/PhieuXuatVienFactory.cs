using QuanLyBenhNhan.src.App.Modules.DotDieuTri;
using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong;

namespace QuanLyBenhNhan.src.App.Modules.PhieuXuatVien
{
    internal static class PhieuXuatVienFactory
    {
        public static PhieuXuatVienController CreateController()
        {
            return new PhieuXuatVienController(CreateService());
        }

        public static PhieuXuatVienService CreateService()
        {
            return new PhieuXuatVienService(
                CreateRepository(),
                DotDieuTriFactory.CreateRepository(),
                NhatKyHoatDongFactory.CreateRepository()
            );
        }

        public static PhieuXuatVienRepository CreateRepository()
        {
            return new PhieuXuatVienRepository();
        }
    }
}
