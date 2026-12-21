using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong;

namespace QuanLyBenhNhan.src.App.Modules.NguoiDung
{
    internal static class NguoiDungFactory
    {
        public static NguoiDungController CreateController()
        {
            return new NguoiDungController(CreateService());
        }

        public static NguoiDungService CreateService()
        {
            return new NguoiDungService(CreateRepository(), NhatKyHoatDongFactory.CreateRepository());
        }

        public static NguoiDungRepository CreateRepository()
        {
            return new NguoiDungRepository();
        }
    }
}
