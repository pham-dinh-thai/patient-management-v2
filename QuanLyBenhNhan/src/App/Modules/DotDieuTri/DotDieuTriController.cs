using QuanLyBenhNhan.App.Common;
using System.Collections.Generic;

namespace QuanLyBenhNhan.src.App.Modules.DotDieuTri
{
    internal class DotDieuTriController
    {
        private readonly DotDieuTriService _dotDieuTriService;

        public DotDieuTriController(DotDieuTriService dotDieuTriService)
        {
            _dotDieuTriService = dotDieuTriService;
        }

        public List<DotDieuTriModel> GetAll(string? tuKhoa = null)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.NhanVienTiepNhan);

            return _dotDieuTriService.GetAll(tuKhoa);
        }

        public List<DotDieuTriModel> GetDangDieuTri(string? tuKhoa = null)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.ThuNgan);

            return _dotDieuTriService.GetDangDieuTri(tuKhoa);
        }

        public List<DotDieuTriModel> GetDangDieuTriChuaXuat(string? tuKhoa = null)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.BacSi);

            return _dotDieuTriService.GetDangDieuTriChuaXuat(tuKhoa);
        }
    }
}
