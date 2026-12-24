using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace QuanLyBenhNhan.Winforms.Reports
{
    public sealed class ReportRequest
    {
        public string MaBaoCao { get; init; } = "";
        public int? MaChungTu { get; init; }
        public DateTime? From { get; init; }
        public DateTime? To { get; init; }
        public int? MaKhoa { get; init; }
        public string? TenKhoa { get; init; }
    }

    internal sealed class ReportThongTin
    {
        public string Nhan { get; set; } = "";
        public string GiaTri { get; set; } = "";
    }

    internal sealed class ReportTable
    {
        public string? TieuDe { get; set; }
        public List<string> Cot { get; } = new();
        public List<string[]> Dong { get; } = new();
        public string[]? DongTong { get; set; }
        public bool[]? CanPhai { get; set; }
        public float[]? DoRong { get; set; }
    }

    internal sealed class ReportData
    {
        public string MaBaoCao { get; set; } = "";
        public string TieuDe { get; set; } = "";
        public DateTime NgayIn { get; set; } = DateTime.Now;
        public string NguoiLap { get; set; } = "";
        public string? ThongTinLoc { get; set; }
        public List<ReportThongTin> ThongTin { get; } = new();
        public List<ReportTable> Bang { get; } = new();
        public List<string> GhiChu { get; } = new();
    }

    internal static class ReportFormat
    {
        private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

        public static string Tien(decimal? giaTri)
        {
            return $"{(giaTri ?? 0m).ToString("#,##0", Culture)} đ";
        }

        public static string So(decimal? giaTri, string format = "#,##0")
        {
            return (giaTri ?? 0m).ToString(format, Culture);
        }

        public static string Ngay(DateTime? giaTri)
        {
            return giaTri.HasValue ? giaTri.Value.ToString("dd/MM/yyyy", Culture) : "";
        }

        public static string NgayGio(DateTime? giaTri)
        {
            return giaTri.HasValue ? giaTri.Value.ToString("dd/MM/yyyy HH:mm", Culture) : "";
        }

        public static string TyLePhanTram(decimal? giaTri)
        {
            return $"{(giaTri ?? 0m).ToString("0.00", Culture)}%";
        }

        public static string TienBangChu(decimal soTien)
        {
            decimal lamTron = Math.Round(soTien, 0, MidpointRounding.AwayFromZero);
            if (lamTron == 0)
            {
                return "Không đồng";
            }

            bool am = lamTron < 0;
            decimal triTuyetDoi = Math.Abs(lamTron);
            if (triTuyetDoi > long.MaxValue)
            {
                return Tien(soTien);
            }

            long so = (long)triTuyetDoi;
            string[] donViNhom = { "", "nghìn", "triệu", "tỷ", "nghìn tỷ", "triệu tỷ" };
            var nhom = new List<int>();
            while (so > 0)
            {
                nhom.Add((int)(so % 1000));
                so /= 1000;
            }

            var sb = new StringBuilder();
            for (int i = nhom.Count - 1; i >= 0; i--)
            {
                int baSo = nhom[i];
                if (baSo == 0)
                {
                    continue;
                }

                if (sb.Length > 0)
                {
                    sb.Append(' ');
                }

                sb.Append(DocBaSo(baSo, i < nhom.Count - 1));
                if (i < donViNhom.Length && !string.IsNullOrEmpty(donViNhom[i]))
                {
                    sb.Append(' ').Append(donViNhom[i]);
                }
            }

            sb.Append(" đồng");
            string ketQua = sb.ToString();
            return am ? "Âm " + ketQua.ToLowerInvariant() : ketQua;
        }

        private static string DocBaSo(int so, bool dayDu)
        {
            int tram = so / 100;
            int chuc = (so / 10) % 10;
            int donVi = so % 10;
            var sb = new StringBuilder();

            if (dayDu || tram > 0)
            {
                sb.Append(ChuSo(tram)).Append(" trăm");
            }

            if (chuc == 0 && donVi == 0)
            {
                return sb.ToString().Trim();
            }

            if (chuc == 0)
            {
                if (sb.Length > 0)
                {
                    sb.Append(" lẻ");
                }
                else if (dayDu)
                {
                    sb.Append("lẻ");
                }

                if (sb.Length > 0)
                {
                    sb.Append(' ');
                }
                sb.Append(ChuSo(donVi));
                return sb.ToString().Trim();
            }

            if (sb.Length > 0)
            {
                sb.Append(' ');
            }

            if (chuc == 1)
            {
                sb.Append("mười");
            }
            else
            {
                sb.Append(ChuSo(chuc)).Append(" mươi");
            }

            if (donVi == 0)
            {
                return sb.ToString();
            }

            sb.Append(' ');
            if (donVi == 1 && chuc >= 2)
            {
                sb.Append("mốt");
            }
            else if (donVi == 4 && chuc >= 2)
            {
                sb.Append("tư");
            }
            else if (donVi == 5 && chuc >= 1)
            {
                sb.Append("lăm");
            }
            else
            {
                sb.Append(ChuSo(donVi));
            }

            return sb.ToString();
        }

        private static string ChuSo(int so)
        {
            return so switch
            {
                0 => "không",
                1 => "một",
                2 => "hai",
                3 => "ba",
                4 => "bốn",
                5 => "năm",
                6 => "sáu",
                7 => "bảy",
                8 => "tám",
                9 => "chín",
                _ => ""
            };
        }
    }
}
