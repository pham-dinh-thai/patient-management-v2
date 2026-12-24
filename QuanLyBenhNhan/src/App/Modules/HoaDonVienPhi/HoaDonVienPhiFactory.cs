using QuanLyBenhNhan.src.App.Modules.BangKeChiPhi;
using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong;

namespace QuanLyBenhNhan.src.App.Modules.HoaDonVienPhi
{
    internal static class HoaDonVienPhiFactory
    {
        public static HoaDonVienPhiController CreateController()
        {
            return new HoaDonVienPhiController(CreateService());
        }

        public static HoaDonVienPhiService CreateService()
        {
            return new HoaDonVienPhiService(
                CreateRepository(),
                BangKeChiPhiFactory.CreateRepository(),
                NhatKyHoatDongFactory.CreateRepository()
            );
        }

        public static HoaDonVienPhiRepository CreateRepository()
        {
            return new HoaDonVienPhiRepository();
        }
    }
}
