using QuanLyBenhNhan.src.App.Modules.DotDieuTri;
using QuanLyBenhNhan.src.App.Modules.NguoiDung;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.src.App.Modules.PhieuThuTamUng
{
    internal class PhieuThuTamUngModel
    {
        public int? MaPhieuThu { get; set; }
        public DotDieuTriModel? DotDieuTri { get; set; }
        public decimal? SoTien { get; set; }
        public DateTime? NgayThu { get; set; }
        public string? HinhThucThanhToan { get; set; }
        public NguoiDungModel? NguoiThu { get; set; }
        public string? GhiChu { get; set; }
        public bool DaHuy { get; set; }
        public DateTime? DaHuyVaoThoiDiem { get; set; }
        public string? LyDoHuy { get; set; }
        public DateTime? NgayTao { get; set; }
        public DateTime? NgayHuy { get; set; }
    }
}
