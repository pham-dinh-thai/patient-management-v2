using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Modules.PhanGiuong.Dtos;
using System.Collections.Generic;

namespace QuanLyBenhNhan.src.App.Modules.PhanGiuong
{
    internal class PhanGiuongController
    {
        private readonly PhanGiuongService _phanGiuongService;

        public PhanGiuongController(PhanGiuongService phanGiuongService)
        {
            _phanGiuongService = phanGiuongService;
        }

        public List<PhanGiuongModel> GetAll(string? tuKhoa = null)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.NhanVienTiepNhan);

            return _phanGiuongService.GetAll(tuKhoa);
        }

        public void ChonHoacChuyenGiuong(PhanGiuongDto dto)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.NhanVienTiepNhan);

            _phanGiuongService.ChonHoacChuyenGiuong(dto);
        }
    }
}
