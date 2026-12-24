using QuanLyBenhNhan.App.Common;
using System;
using System.Collections.Generic;
using System.Linq;

namespace QuanLyBenhNhan.Winforms.Reports
{
    internal sealed class ReportDefinition
    {
        public string MaBaoCao { get; }
        public string TenBaoCao { get; }
        public string MoTa { get; }
        public Role[] VaiTroChoPhep { get; }

        public ReportDefinition(string maBaoCao, string tenBaoCao, string moTa, params Role[] vaiTroChoPhep)
        {
            MaBaoCao = maBaoCao;
            TenBaoCao = tenBaoCao;
            MoTa = moTa;
            VaiTroChoPhep = vaiTroChoPhep;
        }
    }

    internal static class ReportCatalog
    {
        public const string TenBenhVien = "BỆNH VIỆN ĐA KHOA";
        public const string DiaChiBenhVien = "123 Đường Nguyễn Văn Cừ, TP. Hồ Chí Minh";
        public const string DienThoaiBenhVien = "Điện thoại: 1900 0000";

        public const string PhieuNhapVien = "PHIEU_NHAP_VIEN";
        public const string PhieuXuatVien = "PHIEU_XUAT_VIEN";
        public const string PhieuThuTamUng = "PHIEU_THU_TAM_UNG";
        public const string BangKeChiPhi = "BANG_KE_CHI_PHI";
        public const string HoaDonVienPhi = "HOA_DON_VIEN_PHI";
        public const string BaoCaoNhapVien = "BC_NHAP_VIEN";
        public const string BaoCaoXuatVien = "BC_XUAT_VIEN";
        public const string BaoCaoThuVienPhi = "BC_THU_VIEN_PHI";
        public const string BaoCaoCongSuatGiuong = "BC_CONG_SUAT_GIUONG";

        private static readonly ReportDefinition[] DanhMucMau =
        {
            new(PhieuNhapVien, "Phiếu nhập viện", "Phiếu nhập viện in theo mẫu A5/A4",
                Role.QuanTri, Role.NhanVienTiepNhan),
            new(PhieuXuatVien, "Phiếu xuất viện", "Phiếu xuất viện có chẩn đoán và lời dặn",
                Role.QuanTri, Role.BacSi),
            new(PhieuThuTamUng, "Phiếu thu tạm ứng", "Phiếu thu tạm ứng 2 liên",
                Role.QuanTri, Role.ThuNgan),
            new(BangKeChiPhi, "Bảng kê chi phí", "Bảng kê chi phí điều trị",
                Role.QuanTri, Role.ThuNgan),
            new(HoaDonVienPhi, "Hóa đơn viện phí", "Hóa đơn thanh toán viện phí",
                Role.QuanTri, Role.ThuNgan),
            new(BaoCaoNhapVien, "Báo cáo nhập viện", "Thống kê lượt nhập viện theo khoa",
                Role.QuanTri, Role.ThuNgan, Role.BanQuanLy),
            new(BaoCaoXuatVien, "Báo cáo xuất viện", "Thống kê lượt xuất viện theo khoa/tháng",
                Role.QuanTri, Role.ThuNgan, Role.BanQuanLy),
            new(BaoCaoThuVienPhi, "Báo cáo thu viện phí", "Thống kê thu viện phí theo tháng",
                Role.QuanTri, Role.ThuNgan, Role.BanQuanLy),
            new(BaoCaoCongSuatGiuong, "Báo cáo công suất giường", "Thống kê ngày-giường và tỷ lệ sử dụng",
                Role.QuanTri, Role.ThuNgan, Role.BanQuanLy)
        };

        public static IReadOnlyList<ReportDefinition> TatCa => DanhMucMau;

        public static ReportDefinition Lay(string maBaoCao)
        {
            if (string.IsNullOrWhiteSpace(maBaoCao))
            {
                throw new ArgumentException("Mã báo cáo không được bỏ trống");
            }

            return DanhMucMau.FirstOrDefault(x => x.MaBaoCao == maBaoCao.Trim())
                ?? throw new ArgumentException($"Mẫu báo cáo '{maBaoCao}' không tồn tại");
        }
    }
}
