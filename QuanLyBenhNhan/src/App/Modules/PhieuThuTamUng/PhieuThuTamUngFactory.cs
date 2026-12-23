using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong;

namespace QuanLyBenhNhan.src.App.Modules.PhieuThuTamUng
{
    internal static class PhieuThuTamUngFactory
    {
        public static PhieuThuTamUngController CreateController()
        {
            return new PhieuThuTamUngController(CreateService());
        }

        public static PhieuThuTamUngService CreateService()
        {
            return new PhieuThuTamUngService(
                CreateRepository(),
                NhatKyHoatDongFactory.CreateRepository()
            );
        }

        public static PhieuThuTamUngRepository CreateRepository()
        {
            return new PhieuThuTamUngRepository();
        }
    }
}
