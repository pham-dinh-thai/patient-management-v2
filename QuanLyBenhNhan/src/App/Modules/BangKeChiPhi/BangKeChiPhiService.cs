using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Common;
using QuanLyBenhNhan.src.App.Modules.BangKeChiPhi.Dtos;
using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong;
using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong.Dtos;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace QuanLyBenhNhan.src.App.Modules.BangKeChiPhi
{
    internal class BangKeChiPhiService
    {
        private readonly BangKeChiPhiRepository _bangKeChiPhiRepository;
        private readonly NhatKyHoatDongRepository _nhatKyHoatDongRepository;

        public BangKeChiPhiService(
            BangKeChiPhiRepository bangKeChiPhiRepository,
            NhatKyHoatDongRepository nhatKyHoatDongRepository
        )
        {
            _bangKeChiPhiRepository = bangKeChiPhiRepository;
            _nhatKyHoatDongRepository = nhatKyHoatDongRepository;
        }

        public void Create(CreateBangKeChiPhiDto dto)
        {
            using UnitOfWork uow = new UnitOfWork();

            var (ngayTao, maBangKe) = _bangKeChiPhiRepository.Create(uow, dto);

            string tacNhan = LoginSession.Current.MaNguoiDung == 0 ? "Hệ thống" : $"{LoginSession.Current.MaNguoiDung}";
            string tenDangNhap = tacNhan == "Hệ thống" ? "Hệ thống" : LoginSession.Current.TenDangNhap;

            _nhatKyHoatDongRepository.Create(uow, new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = ngayTao,
                HanhDong = "Lập bảng kê chi phí",
                TacNhan = tacNhan,
                DoiTuongBiTacDong = "BangKeChiPhi",
                Metadata = JsonSerializer.Serialize(new
                {
                    MoTa = $"Người dùng {tenDangNhap} đã lập 1 phiếu bảng kê chi phí vào {ngayTao}",
                    MaBangKe = maBangKe,
                    ChiTiet = dto,
                    ThoiGian = ngayTao
                }),
                DiaChiIp = NetworkHelper.GetLocalIp()
            });

            uow.Commit();
        } 

        public void AddChiTiet(AddChiTiettBangKeDto dto)
        {
            using UnitOfWork uow = new UnitOfWork();

            var (ngayThem, maChiTiet) = _bangKeChiPhiRepository.AddChiTiet(uow, dto);

            string tacNhan = LoginSession.Current.MaNguoiDung == 0 ? "Hệ thống" : $"{LoginSession.Current.MaNguoiDung}";
            string tenDangNhap = tacNhan == "Hệ thống" ? "Hệ thống" : LoginSession.Current.TenDangNhap;

            _nhatKyHoatDongRepository.Create(uow, new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = ngayThem,
                HanhDong = "Thêm chi tiết bảng kê",
                TacNhan = tacNhan,
                DoiTuongBiTacDong = "ChiTietBangKeChiPhi",
                Metadata = JsonSerializer.Serialize(new
                {
                    MoTa = $"Người dùng {tenDangNhap} đã thêm 1 chi tiết bảng kê chi phí vào {ngayThem}",
                    MaChiTiet = maChiTiet,
                    ChiTiet = dto,
                    ThoiGian = ngayThem
                }),
                DiaChiIp = NetworkHelper.GetLocalIp()
            });

            uow.Commit();
        }
    }
}
