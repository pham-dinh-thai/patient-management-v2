using QuanLyBenhNhan.App.Common;
using System;

namespace QuanLyBenhNhan.src.App.Modules.HoaDonVienPhi.Dtos
{
    internal class CreateHoaDonVienPhiDto
    {
        public int MaBangKe { get; set; }

        public CreateHoaDonVienPhiDto(int maBangKe)
        {
            if (maBangKe <= 0)
            {
                throw new ArgumentException("Vui lòng chọn bảng kê chi phí để lập hóa đơn");
            }

            MaBangKe = maBangKe;
        }
    }

    internal class ThanhToanHoaDonDto
    {
        public static readonly string[] HinhThucThanhToanHopLe =
        {
            "Tiền mặt",
            "Chuyển khoản",
            "Thẻ"
        };

        public int MaHoaDon { get; set; }
        public decimal SoTien { get; set; }
        public string HinhThuc { get; set; }

        public ThanhToanHoaDonDto(int maHoaDon, decimal soTien, string hinhThuc)
        {
            if (maHoaDon <= 0)
            {
                throw new ArgumentException("Hóa đơn viện phí không hợp lệ");
            }
            if (soTien <= 0)
            {
                throw new ArgumentException("Số tiền thanh toán phải lớn hơn 0");
            }
            StringValidator.NotNullOrEmpty(hinhThuc);
            if (!Array.Exists(HinhThucThanhToanHopLe, x => x == hinhThuc))
            {
                throw new ArgumentException("Hình thức thanh toán không hợp lệ");
            }

            MaHoaDon = maHoaDon;
            SoTien = soTien;
            HinhThuc = hinhThuc;
        }
    }

    internal class DeleteHoaDonVienPhiDto
    {
        public int MaHoaDon { get; set; }
        public string LyDoHuy { get; set; }

        public DeleteHoaDonVienPhiDto(int maHoaDon, string lyDoHuy)
        {
            if (maHoaDon <= 0)
            {
                throw new ArgumentException("Hóa đơn viện phí không hợp lệ");
            }
            StringValidator.NotNullOrEmpty(lyDoHuy);
            if (string.IsNullOrWhiteSpace(lyDoHuy))
            {
                throw new ArgumentException("Lý do hủy không được bỏ trống");
            }

            MaHoaDon = maHoaDon;
            LyDoHuy = lyDoHuy.Trim();
        }
    }
}
