using System;

namespace QuanLyBenhNhan.src.App.Modules.Khoa
{
    internal class KhoaModel
    {
        public int? MaKhoa { get; set; }
        public string? TenKhoa { get; set; }
        public string? MoTa { get; set; }
        public bool? DaXoa { get; set; }
        public DateTime? DaXoaVaoThoiDiem { get; set; }
        public DateTime? NgayTao { get; set; }
        public DateTime? NgaySua { get; set; }
    }
}
