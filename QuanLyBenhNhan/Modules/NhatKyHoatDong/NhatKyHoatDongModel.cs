using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.Modules.NhatKyHoatDong
{
    internal class NhatKyHoatDongModel
    {
        public string MaNhatKy { get; }
        public DateTime ThoiDiemXayRa { get; }
        public string HanhDong { get; }
        public string TacNhan { get; }
        public string DoiTuongBiTacDong { get; }
        public string? Metadata { get; }
        public string DiaChiIp { get; }

        public NhatKyHoatDongModel(
            string maNhatKy,
            DateTime thoiDiemXayRa,
            string hanhDong,
            string tacNhan,
            string doiTuongBiTacDong,
            string diaChiIp,
            string? metadata = null)
        {
            MaNhatKy = maNhatKy ?? throw new ArgumentNullException(nameof(maNhatKy));
            ThoiDiemXayRa = thoiDiemXayRa;
            HanhDong = hanhDong ?? throw new ArgumentNullException(nameof(hanhDong));
            TacNhan = tacNhan ?? throw new ArgumentNullException(nameof(tacNhan));
            DoiTuongBiTacDong = doiTuongBiTacDong ?? throw new ArgumentNullException(nameof(doiTuongBiTacDong));
            DiaChiIp = diaChiIp;
            Metadata = metadata;
        }
    }
}