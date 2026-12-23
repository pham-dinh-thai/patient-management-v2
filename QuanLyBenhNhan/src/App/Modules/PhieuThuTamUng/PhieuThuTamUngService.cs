using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Common;
using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong;
using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong.Dtos;
using QuanLyBenhNhan.src.App.Modules.PhieuThuTamUng.Dtos;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace QuanLyBenhNhan.src.App.Modules.PhieuThuTamUng
{
    internal class PhieuThuTamUngService
    {
        private readonly PhieuThuTamUngRepository _phieuThuTamUngRepository;
        private readonly NhatKyHoatDongRepository _nhatKyHoatDongRepository;

        public PhieuThuTamUngService(
            PhieuThuTamUngRepository phieuThuTamUngRepository,
            NhatKyHoatDongRepository nhatKyHoatDongRepository
        )
        {
            _phieuThuTamUngRepository = phieuThuTamUngRepository;
            _nhatKyHoatDongRepository = nhatKyHoatDongRepository;
        }

        public List<PhieuThuTamUngModel> GetAll(string? tuKhoa = null)
        {
            using UnitOfWork uow = new UnitOfWork();
            return _phieuThuTamUngRepository.GetAll(uow, tuKhoa);
        }

        public PhieuThuTamUngModel? GetById(int maPhieuThu)
        {
            using UnitOfWork uow = new UnitOfWork();
            return _phieuThuTamUngRepository.GetById(uow, maPhieuThu);
        }

        public decimal GetTongTamUng(int maDotDieuTri)
        {
            using UnitOfWork uow = new UnitOfWork();
            return _phieuThuTamUngRepository.GetTongTamUng(uow, maDotDieuTri);
        }

        public void Create(CreatePhieuThuTamUngDto dto)
        {
            using UnitOfWork uow = new UnitOfWork();

            var (ngayTao, maPhieuThu) = _phieuThuTamUngRepository.Create(uow, dto);

            string tacNhan = LoginSession.Current.MaNguoiDung == 0 ? "Hệ thống" : $"{LoginSession.Current.MaNguoiDung}";
            string tenDangNhap = tacNhan == "Hệ thống" ? "Hệ thống" : LoginSession.Current.TenDangNhap;

            _nhatKyHoatDongRepository.Create(uow, new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = ngayTao,
                HanhDong = "Lập phiếu thu tạm ứng",
                TacNhan = tacNhan,
                DoiTuongBiTacDong = "PhieuThuTamUng",
                Metadata = JsonSerializer.Serialize(new
                {
                    MoTa = $"Người dùng {tenDangNhap} đã lập phiếu thu tạm ứng mã {maPhieuThu}",
                    ChiTiet = new
                    {
                        MaPhieuThu = maPhieuThu,
                        dto.MaDotDieuTri,
                        dto.SoTien,
                        dto.HinhThucThanhToan,
                        dto.MaNguoiThu
                    },
                    ThoiGian = ngayTao
                }),
                DiaChiIp = NetworkHelper.GetLocalIp()
            });

            uow.Commit();
        }

        public void Delete(DeletePhieuThuTamUngDto dto)
        {
            using UnitOfWork uow = new UnitOfWork();

            var (ngayHuy, maDotDieuTri, soTien) = _phieuThuTamUngRepository.Delete(uow, dto.MaPhieuThu, dto.LyDoHuy);

            string tacNhan = LoginSession.Current.MaNguoiDung == 0 ? "Hệ thống" : $"{LoginSession.Current.MaNguoiDung}";
            string tenDangNhap = tacNhan == "Hệ thống" ? "Hệ thống" : LoginSession.Current.TenDangNhap;

            _nhatKyHoatDongRepository.Create(uow, new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = ngayHuy,
                HanhDong = "Huỷ phiếu thu tạm ứng",
                TacNhan = tacNhan,
                DoiTuongBiTacDong = "PhieuThuTamUng",
                Metadata = JsonSerializer.Serialize(new
                {
                    MoTa = $"Người dùng {tenDangNhap} đã huỷ phiếu thu tạm ứng mã {dto.MaPhieuThu}",
                    ChiTiet = new
                    {
                        MaPhieuThu = dto.MaPhieuThu,
                        MaDotDieuTri = maDotDieuTri,
                        SoTien = soTien,
                        LyDoHuy = dto.LyDoHuy
                    },
                    ThoiGian = ngayHuy
                }),
                DiaChiIp = NetworkHelper.GetLocalIp()
            });

            uow.Commit();
        }
    }
}
