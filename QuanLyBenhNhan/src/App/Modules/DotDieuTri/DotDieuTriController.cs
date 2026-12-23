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

        public List<DotDieuTriModel> GetDangDieuTriChuaXuat(string? tuKhoa = null)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.BacSi);

            return _dotDieuTriService.GetDangDieuTriChuaXuat(tuKhoa);
        }
    }
}
