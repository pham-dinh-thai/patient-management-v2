using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong;

namespace QuanLyBenhNhan.src.App.Modules.BenhNhan
{
    internal static class BenhNhanFactory
    {
        public static BenhNhanController CreateController()
        {
            return new BenhNhanController(CreateService());
        }

        public static BenhNhanService CreateService()
        {
            return new BenhNhanService(CreateRepository(), NhatKyHoatDongFactory.CreateRepository());
        }

        public static BenhNhanRepository CreateRepository()
        {
            return new BenhNhanRepository();
        }
    }
}
