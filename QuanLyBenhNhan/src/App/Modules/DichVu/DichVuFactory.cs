using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong;

namespace QuanLyBenhNhan.src.App.Modules.DichVu
{
    internal static class DichVuFactory
    {
        public static DichVuController CreateController()
        {
            return new DichVuController(CreateService());
        }

        public static DichVuService CreateService()
        {
            return new DichVuService(CreateRepository(), NhatKyHoatDongFactory.CreateRepository());
        }

        public static DichVuRepository CreateRepository()
        {
            return new DichVuRepository();
        }
    }
}
