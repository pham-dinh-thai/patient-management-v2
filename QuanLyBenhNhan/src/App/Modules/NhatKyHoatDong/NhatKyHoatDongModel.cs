using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.App.Modules.NhatKyHoatDong
{
    internal class NhatKyHoatDongModel
    {
        public string? MaNhatKy { get; set; }
        public DateTime? ThoiDiemXayRa { get; set; }
        public string? HanhDong { get; set; }
        public string? TacNhan { get; set; }
        public string? DoiTuongBiTacDong { get; set; }
        public string? Metadata { get; set; }
        public string? DiaChiIp { get; set; }
    }
}