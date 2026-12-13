using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace QuanLyBenhNhan.Modules.PhanQuyenNguoiDung
{
    internal class VaiTroModel
    {
        public int MaVaiTro { get; }
        public string TenVaiTro { get; private set; }
        public bool DaXoa { get; private set; }
        public DateTime? DaXoaVaoThoiDiem { get; private set; }
        public DateTime NgayTao { get; }
        public DateTime? NgaySua { get; private set; }

        public VaiTroModel(int maVaiTro, string tenVaiTro, bool daXoa, DateTime? daXoaVaoThoiDiem, DateTime ngayTao, DateTime? ngaySua)
        {
            MaVaiTro = maVaiTro;
            TenVaiTro = tenVaiTro;
            DaXoa = daXoa;
            DaXoaVaoThoiDiem = daXoaVaoThoiDiem;
            NgayTao = ngayTao;
            NgaySua = ngaySua;
        }
    }
}
