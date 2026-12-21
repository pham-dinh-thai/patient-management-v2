using System;

namespace QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong.Dtos
{
    internal class CreateNhatKyHoatDongDto
    {
        public DateTime ThoiDiemXayRa { get; set; }
        public string HanhDong { get; set; } = null!;
        public string TacNhan { get; set; } = null!;
        public string DoiTuongBiTacDong { get; set; } = null!;
        public string? Metadata { get; set; }
        public string DiaChiIp { get; set; } = null!;
    }
}
