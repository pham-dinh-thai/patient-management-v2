using System;

namespace QuanLyBenhNhan.src.App.Modules.BangKeChiPhi
{
    internal static class BangKeChiPhiCalculator
    {
        public static int TinhSoNgayGiuong(
            DateTime ngayBatDau,
            DateTime? ngayKetThuc,
            DateTime? ngayRa,
            DateTime ngayTao)
        {
            DateTime batDau = ngayBatDau.Date;
            DateTime ketThuc = (ngayKetThuc ?? ngayRa ?? ngayTao).Date;
            int soNgay = (ketThuc - batDau).Days;
            return soNgay <= 0 ? 1 : soNgay;
        }
    }
}
