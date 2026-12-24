using System;

namespace QuanLyBenhNhan.src.App.Modules.BangKeChiPhi.Dtos
{
    internal class DeleteChiTietBangKeDto
    {
        public int MaBangKe { get; set; }
        public int MaChiTiet { get; set; }

        public DeleteChiTietBangKeDto(int maBangKe, int maChiTiet)
        {
            if (maBangKe <= 0)
            {
                throw new ArgumentException("Bảng kê chi phí không hợp lệ");
            }
            if (maChiTiet <= 0)
            {
                throw new ArgumentException("Chi tiết bảng kê không hợp lệ");
            }

            MaBangKe = maBangKe;
            MaChiTiet = maChiTiet;
        }
    }
}
