using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.src.App.Modules.Giuong.Dtos
{
    internal class UpdateTrangThaiGiuongDto
    {
        private static readonly string[] TrangThaiHopLe = { "Trống", "Đang dùng", "Bảo trì" };

        public int MaGiuong { get; set; }
        public string TrangThai { get; set; } = null!;

        public UpdateTrangThaiGiuongDto(int maGiuong, string trangThai)
        {
            if (maGiuong <= 0)
            {
                throw new ArgumentException("Giường không hợp lệ");
            }

            if (!TrangThaiHopLe.Contains(trangThai))
            {
                throw new ArgumentException("Trạng thái giường không hợp lệ");
            }

            MaGiuong = maGiuong;
            TrangThai = trangThai;
        }
    }
}
