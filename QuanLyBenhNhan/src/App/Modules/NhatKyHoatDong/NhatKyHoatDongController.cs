using QuanLyBenhNhan.App.Common;
using System.Collections.Generic;

namespace QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong
{
    internal class NhatKyHoatDongController
    {
        readonly NhatKyHoatDongService _nhatKyHoatDongService;

        public NhatKyHoatDongController(NhatKyHoatDongService nhatKyHoatDongService)
        {
            _nhatKyHoatDongService = nhatKyHoatDongService;
        }

        public List<NhatKyHoatDongModel> GetAll(string? tuKhoa)
        {
            GuardChecker.RequireRoles(Role.QuanTri);

            return _nhatKyHoatDongService.GetAll(tuKhoa);
        }
    }
}
