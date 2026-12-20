using QuanLyBenhNhan.App.Common;
using System.Collections.Generic;

namespace QuanLyBenhNhan.App.Modules.NhatKyHoatDong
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
            PermissionChecker.EnsureQuanTri();

            return _nhatKyHoatDongService.GetAll(tuKhoa);
        }
    }
}
