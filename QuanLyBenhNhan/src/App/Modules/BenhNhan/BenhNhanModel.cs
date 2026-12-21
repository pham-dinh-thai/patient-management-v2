using System;

namespace QuanLyBenhNhan.src.App.Modules.BenhNhan
{
    internal class BenhNhanModel
    {
        public int? MaBenhNhan { get; set; }
        public string? HoTen { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string? GioiTinh { get; set; }
        public string? SoCCCD { get; set; }
        public string? SoBHYT { get; set; }
        public string? DiaChi { get; set; }
        public string? SoDienThoai { get; set; }
        public string? NgheNghiep { get; set; }
        public string? DanToc { get; set; }
        public string? NguoiThanLienHe { get; set; }
        public string? SDTNguoiThan { get; set; }
        public bool? DaXoa { get; set; }
        public DateTime? DaXoaVaoThoiDiem { get; set; }
        public DateTime? NgayTao { get; set; }
        public DateTime? NgaySua { get; set; }
    }
}
