using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.src.App.Modules.PhieuNhapVien.Dtos
{
    internal class DeletePhieuNhapVienDto
    {
        public int MaPhieuNhapVien { get; set; }
        public string LyDoHuy { get; set; }

        public DeletePhieuNhapVienDto(int maPhieuNhapVien, string lyDoHuy)
        {
            if (string.IsNullOrWhiteSpace(lyDoHuy))
            {
                throw new ArgumentException("Lý do huỷ không được để trống");
            }

            lyDoHuy = lyDoHuy.Trim();

            if (lyDoHuy.Length > 255)
            {
                throw new ArgumentException("Lý do huỷ tối đa 255 ký tự");
            }

            MaPhieuNhapVien = maPhieuNhapVien;
            LyDoHuy = lyDoHuy;
        }
    }
}
