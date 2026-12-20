using QuanLyBenhNhan.App.Database;
using QuanLyBenhNhan.App.Modules.NhatKyHoatDong;

namespace QuanLyBenhNhan.App.Modules.NguoiDung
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
            return new NguoiDungRepository(new DatabaseConnection());
        }
    }
}
