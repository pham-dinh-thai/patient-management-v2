using QuanLyBenhNhan.App.Common;
using System;

namespace QuanLyBenhNhan.src.App.Modules.BangKeChiPhi.Dtos
{
    internal class DeleteBangKeChiPhiDto
    {
        public int MaBangKe { get; set; }
        public string LyDoHuy { get; set; }

        public DeleteBangKeChiPhiDto(int maBangKe, string lyDoHuy)
        {
            if (maBangKe <= 0)
            {
                throw new ArgumentException("Bảng kê chi phí không hợp lệ");
            }
            StringValidator.NotNullOrEmpty(lyDoHuy);
            if (string.IsNullOrWhiteSpace(lyDoHuy))
            {
                throw new ArgumentException("Lý do hủy không được bỏ trống");
            }

            MaBangKe = maBangKe;
            LyDoHuy = lyDoHuy.Trim();
        }
    }
}
