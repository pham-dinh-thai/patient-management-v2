using QuanLyBenhNhan.src.App.Modules.DotDieuTri;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.src.App.Modules.BangKeChiPhi
{
    internal class BangKeChiPhiModel
    {
        public int? MaBangKe { get; set; }
        public DotDieuTriModel? DotDieuTri { get; set; }
        public DateTime? NgayLap { get; set; }
        public decimal? TongTien { get; set; }
        public bool? DaChot { get; set; }
        public DateTime? DaChotVaoThoiDiem { get; set; }
        public bool? DaHuy { get; set; }
        public DateTime? DaHuyVaoThoiDiem { get; set; }
        public string? LyDoHuy { get; set; }
        public DateTime? NgayTao { get; set; }
        public DateTime? NgaySua { get; set; }
    }
}
