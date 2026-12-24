using QuanLyBenhNhan.App.Common;
using System.Collections.Generic;

namespace QuanLyBenhNhan.src.App.Modules.BaoCaoThongKe
{
    internal class BaoCaoThongKeController
    {
        private readonly BaoCaoThongKeService _baoCaoThongKeService;

        public BaoCaoThongKeController(BaoCaoThongKeService baoCaoThongKeService)
        {
            _baoCaoThongKeService = baoCaoThongKeService;
        }

        public List<BaoCaoNhapVienItem> GetBaoCaoNhapVien(BaoCaoKhoaFilterDto filter)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.ThuNgan, Role.BanQuanLy);
            return _baoCaoThongKeService.GetBaoCaoNhapVien(filter);
        }

        public List<BaoCaoXuatVienItem> GetBaoCaoXuatVien(BaoCaoKhoaFilterDto filter)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.ThuNgan, Role.BanQuanLy);
            return _baoCaoThongKeService.GetBaoCaoXuatVien(filter);
        }

        public List<BaoCaoThuVienPhiItem> GetBaoCaoThuVienPhi(BaoCaoThoiGianFilterDto filter)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.ThuNgan, Role.BanQuanLy);
            return _baoCaoThongKeService.GetBaoCaoThuVienPhi(filter);
        }

        public List<BaoCaoCongSuatGiuongItem> GetBaoCaoCongSuatGiuong(BaoCaoKhoaFilterDto filter)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.ThuNgan, Role.BanQuanLy);
            return _baoCaoThongKeService.GetBaoCaoCongSuatGiuong(filter);
        }

        public void GhiNhatKyIn(string maBaoCao, string moTa, object? thamSo)
        {
            GuardChecker.RequireAuth();
            _baoCaoThongKeService.GhiNhatKyIn(maBaoCao, moTa, thamSo);
        }
    }
}
