using QuanLyBenhNhan.App.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QuanLyBenhNhan.src.App.Modules.PhieuThuTamUng.Dtos
{
    internal class CreatePhieuThuTamUngDto
    {
        public static readonly string[] HinhThucThanhToanHopLe =
        {
            "Tiền mặt",
            "Chuyển khoản",
            "Thẻ"
        };

        public int MaDotDieuTri { get; set; }
        public decimal SoTien { get; set; }
        public string HinhThucThanhToan { get; set; }
        public int MaNguoiThu { get; set; }
        public string? GhiChu { get; set; }

        public CreatePhieuThuTamUngDto(
            int maDotDieuTri,
            decimal soTien,
            string hinhThucThanhToan,
            int maNguoiThu,
            string? ghiChu
        )
        {
            if (maDotDieuTri <= 0)
            {
                throw new ArgumentException("Vui lòng chọn đợt điều trị hợp lệ");
            }
            if (soTien <= 0)
            {
                throw new ArgumentException("Số tiền thu phải lớn hơn 0");
            }
            StringValidator.NotNullOrEmpty(hinhThucThanhToan);
            hinhThucThanhToan = hinhThucThanhToan.Trim();
            if (!HinhThucThanhToanHopLe.Contains(hinhThucThanhToan))
            {
                throw new ArgumentException("Hình thức thanh toán không hợp lệ");
            }

            MaDotDieuTri = maDotDieuTri;
            SoTien = soTien;
            HinhThucThanhToan = hinhThucThanhToan;
            MaNguoiThu = maNguoiThu;
            GhiChu = string.IsNullOrWhiteSpace(ghiChu) ? null : ghiChu.Trim();
        }
    }
}
