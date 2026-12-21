using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong;

namespace QuanLyBenhNhan.src.App.Modules.PhanQuyenNguoiDung
{
    internal static class PhanQuyenNguoiDungFactory
    {
        public static VaiTroController CreateController()
        {
            return new VaiTroController(CreateService());
        }

        public static VaiTroService CreateService()
        {
            return new VaiTroService(CreateRepository(), NhatKyHoatDongFactory.CreateRepository());
        }

        public static VaiTroRepository CreateRepository()
        {
            return new VaiTroRepository();
        }
    }
}
