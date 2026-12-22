using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong;

namespace QuanLyBenhNhan.Winforms.Modules.NhatKyHoatDong.ReadModels
{
    internal static class NhatKyHoatDongReadModelMapper
    {
        public static QuanLyNhatKyHoatDongReadModel ToQuanLyNhatKyHoatDongReadModel(this NhatKyHoatDongModel model) => new()
        {
            MaNhatKy = model.MaNhatKy,
            ThoiDiemXayRa = model.ThoiDiemXayRa,
            HanhDong = model.HanhDong,
            TacNhan = model.TacNhan,
            DoiTuongBiTacDong = model.DoiTuongBiTacDong,
            Metadata = model.Metadata,
            DiaChiIp = model.DiaChiIp
        };
    }
}