using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong;

namespace QuanLyBenhNhan.src.App.Modules.PhanGiuong
{
    internal static class PhanGiuongFactory
    {
        public static PhanGiuongController CreateController()
        {
            return new PhanGiuongController(CreateService());
        }

        public static PhanGiuongService CreateService()
        {
            return new PhanGiuongService(
                CreateRepository(),
                NhatKyHoatDongFactory.CreateRepository()
            );
        }

        public static PhanGiuongRepository CreateRepository()
        {
            return new PhanGiuongRepository();
        }
    }
}
