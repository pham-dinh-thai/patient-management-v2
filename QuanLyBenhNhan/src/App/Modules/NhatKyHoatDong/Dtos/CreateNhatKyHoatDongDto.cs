using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong.Dtos
{
    internal sealed record CreateNhatKyHoatDongDto(
        DateTime ThoiDiemXayRa, 
        string HanhDong, 
        string TacNhan, 
        string DoiTuongBiTacDong, 
        string? Metadata, 
        string DiaChiIp
    );
}
