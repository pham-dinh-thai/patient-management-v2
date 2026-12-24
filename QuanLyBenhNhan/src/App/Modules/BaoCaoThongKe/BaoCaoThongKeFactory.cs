using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong;

namespace QuanLyBenhNhan.src.App.Modules.BaoCaoThongKe
{
    internal static class BaoCaoThongKeFactory
    {
        public static BaoCaoThongKeController CreateController()
        {
            return new BaoCaoThongKeController(CreateService());
        }

        public static BaoCaoThongKeService CreateService()
        {
            return new BaoCaoThongKeService(
                CreateRepository(),
                NhatKyHoatDongFactory.CreateRepository());
        }

        public static BaoCaoThongKeRepository CreateRepository()
        {
            return new BaoCaoThongKeRepository();
        }
    }
}
