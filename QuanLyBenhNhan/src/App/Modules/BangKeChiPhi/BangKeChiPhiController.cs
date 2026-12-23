using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Modules.BangKeChiPhi.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.src.App.Modules.BangKeChiPhi
{
    internal class BangKeChiPhiController
    {
        private readonly BangKeChiPhiService _bangKeChiPhiService;

        public BangKeChiPhiController(BangKeChiPhiService bangKeChiPhiService)
        {
            _bangKeChiPhiService = bangKeChiPhiService;
        }

        public void Create(CreateBangKeChiPhiDto dto)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.ThuNgan);
            _bangKeChiPhiService.Create(dto);
        }

        public void AddChiTiet(AddChiTiettBangKeDto dto)
        {
            GuardChecker.RequireRoles(Role.QuanTri, Role.ThuNgan);
            _bangKeChiPhiService.AddChiTiet(dto);
        }
    }
}
