using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.src.App.Modules.BangKeChiPhi
{
    internal static class BangKeChiPhiFactory
    {
        public static BangKeChiPhiController CreateController()
        {
            return new BangKeChiPhiController(CreateService());
        }

        public static BangKeChiPhiService CreateService()
        {
            return new BangKeChiPhiService(
                CreateRepository(),
                NhatKyHoatDongFactory.CreateRepository()
            );
        }

        public static BangKeChiPhiRepository CreateRepository()
        {
            return new BangKeChiPhiRepository();
        }
    }
}
