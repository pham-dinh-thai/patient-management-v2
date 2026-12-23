using System;
using System.Collections.Generic;
using System.Security.Cryptography.Xml;
using System.Text;

namespace QuanLyBenhNhan.src.App.Modules.BangKeChiPhi.Dtos
{
    internal class AddChiTiettBangKeDto
    {
        public int MaBangKe { get; set; }
        public int? MaDichVu { get; set; }
        public string TenKhoanMuc { get; set; }
        public string? DonViTinh { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public bool TrongPhamViBHYT { get; set; }
        public decimal? GiaTranBHYT { get; set; }

        public AddChiTiettBangKeDto(
            int maBangKe,
            string tenKhoanMuc,
            int soLuong,
            decimal donGia,
            bool trongPhamViBHYT,
            int? maDichVu = null,
            string? donViTinh = null,
            decimal? giaTranBHYT = null
        )
        {
            MaBangKe = maBangKe;
            TenKhoanMuc = tenKhoanMuc;
            SoLuong = soLuong;
            DonGia = donGia;
            TrongPhamViBHYT = trongPhamViBHYT;
            MaDichVu = maDichVu;
            DonViTinh = donViTinh;
            GiaTranBHYT = giaTranBHYT;
        }
    }
}
