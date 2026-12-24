using QuanLyBenhNhan.src.App.Modules.BangKeChiPhi;
using System;
using System.Collections.Generic;

namespace QuanLyBenhNhan.src.App.Modules.HoaDonVienPhi
{
    internal static class HoaDonVienPhiCalculator
    {
        public static (decimal TongChiPhi, decimal ChiPhiTrongPhamViBHYT) TinhTongChiPhi(
            IEnumerable<ChiTietBangKeModel> chiTiets)
        {
            decimal tongChiPhi = 0m;
            decimal chiPhiTrongPhamViBHYT = 0m;

            foreach (var chiTiet in chiTiets)
            {
                decimal soLuong = chiTiet.SoLuong ?? 0m;
                decimal donGia = chiTiet.DonGia ?? 0m;
                decimal thanhTien = chiTiet.ThanhTien ?? soLuong * donGia;
                tongChiPhi += thanhTien;

                if (chiTiet.TrongPhamViBHYT == true)
                {
                    decimal donGiaBHYT = chiTiet.GiaTranBHYT.HasValue
                        ? Math.Min(donGia, chiTiet.GiaTranBHYT.Value)
                        : donGia;
                    chiPhiTrongPhamViBHYT += donGiaBHYT * soLuong;
                }
            }

            return (
                Math.Round(tongChiPhi, 2, MidpointRounding.AwayFromZero),
                chiPhiTrongPhamViBHYT
            );
        }

        public static decimal TinhTienBHYT(
            decimal chiPhiTrongPhamViBHYT,
            decimal tyLeHuong,
            decimal tongChiPhi)
        {
            decimal tyLe = Math.Clamp(tyLeHuong, 0m, 1m);
            decimal tienBHYTTra = Math.Round(
                chiPhiTrongPhamViBHYT * tyLe, 2, MidpointRounding.AwayFromZero);
            return Math.Min(tienBHYTTra, tongChiPhi);
        }

        public static (decimal BenhNhanTra, decimal ConNo, string TrangThai, bool DaThanhToan)
            TinhNghiaVuThanhToan(decimal tongChiPhi, decimal tienBHYTTra, decimal daTamUng)
        {
            decimal benhNhanTra = tongChiPhi - tienBHYTTra;
            decimal conNo = Math.Max(0m, benhNhanTra - daTamUng);
            bool daThanhToan = conNo == 0m;
            string trangThai = daThanhToan ? "DaThanhToan" : "ChuaThanhToan";
            return (benhNhanTra, conNo, trangThai, daThanhToan);
        }

        public static (decimal ConNoMoi, string TrangThaiMoi, bool DaThanhToanMoi)
            TinhThanhToanMotPhan(decimal conNoHienTai, decimal soTien)
        {
            if (soTien <= 0m)
            {
                throw new ArgumentException("Số tiền thanh toán phải lớn hơn 0");
            }

            if (soTien > conNoHienTai)
            {
                throw new ArgumentException(
                    $"Số tiền thanh toán ({soTien:N0} đ) không được vượt quá số còn nợ ({conNoHienTai:N0} đ)");
            }

            decimal conNoMoi = Math.Max(0m, conNoHienTai - soTien);
            bool daThanhToanMoi = conNoMoi == 0m;
            string trangThaiMoi = daThanhToanMoi ? "DaThanhToan" : "ThanhToanMotPhan";
            return (conNoMoi, trangThaiMoi, daThanhToanMoi);
        }
    }
}
