using System;

namespace QuanLyBenhNhan.Winforms.Modules.Phong.ReadModels
{
    public class QuanLyPhongReadModel
    {
        public int? MaPhong { get; set; }
        public int? MaKhoa { get; set; }
        public string? TenKhoa { get; set; }
        public string? TenPhong { get; set; }
        public string? LoaiPhong { get; set; }
        public int? SucChua { get; set; }
        public DateTime? NgayTao { get; set; }
        public DateTime? NgaySua { get; set; }
    }
}
