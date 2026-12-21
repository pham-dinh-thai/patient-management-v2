using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong;

namespace QuanLyBenhNhan.src.App.Modules.Khoa
{
    internal static class KhoaFactory
    {
        public static KhoaController CreateController()
        {
            return new KhoaController(CreateService());
        }

        public static KhoaService CreateService()
        {
            return new KhoaService(CreateRepository(), NhatKyHoatDongFactory.CreateRepository());
        }

        public static KhoaRepository CreateRepository()
        {
            return new KhoaRepository();
        }
    }
}
