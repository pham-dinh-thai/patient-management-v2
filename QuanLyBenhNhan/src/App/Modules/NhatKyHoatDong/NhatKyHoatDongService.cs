using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.App.Modules.NhatKyHoatDong
{
    internal class NhatKyHoatDongService
    {
        readonly NhatKyHoatDongRepository _nhatKyHoatDongRepository;

        public NhatKyHoatDongService(NhatKyHoatDongRepository nhatKyHoatDongRepository)
        {
            _nhatKyHoatDongRepository = nhatKyHoatDongRepository;
        }
    }
}
