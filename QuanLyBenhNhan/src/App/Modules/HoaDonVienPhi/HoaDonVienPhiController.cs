using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Modules.BangKeChiPhi;
using QuanLyBenhNhan.src.App.Modules.HoaDonVienPhi.Dtos;
using System;
using System.Collections.Generic;

namespace QuanLyBenhNhan.src.App.Modules.HoaDonVienPhi
{
    internal class HoaDonVienPhiController
    {
        private readonly HoaDonVienPhiService _hoaDonVienPhiService;

        public HoaDonVienPhiController(HoaDonVienPhiService hoaDonVienPhiService)
        {
            _hoaDonVienPhiService = hoaDonVienPhiService;
        }

        public List<HoaDonVienPhiModel> GetAll(
            int? maDotDieuTri = null,
            DateTime? from = null,
            DateTime? to = null,
            string? trangThai = null)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.ThuNgan);
            return _hoaDonVienPhiService.GetAll(maDotDieuTri, from, to, trangThai);
        }

        public HoaDonVienPhiModel? GetById(int maHoaDon)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.ThuNgan);
            return _hoaDonVienPhiService.GetById(maHoaDon);
        }

        public List<BangKeChiPhiModel> GetBangKeChoLapHoaDon()
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.ThuNgan);
            return _hoaDonVienPhiService.GetBangKeChoLapHoaDon();
        }

        public HoaDonVienPhiModel XemTruocHoaDon(int maBangKe)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.ThuNgan);
            return _hoaDonVienPhiService.XemTruocHoaDon(maBangKe);
        }

        public void Create(CreateHoaDonVienPhiDto dto)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.ThuNgan);
            _hoaDonVienPhiService.Create(dto);
        }

        public void ThanhToan(ThanhToanHoaDonDto dto)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.ThuNgan);
            _hoaDonVienPhiService.ThanhToan(dto);
        }

        public void Delete(DeleteHoaDonVienPhiDto dto)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.ThuNgan);
            _hoaDonVienPhiService.Delete(dto);
        }
    }
}
