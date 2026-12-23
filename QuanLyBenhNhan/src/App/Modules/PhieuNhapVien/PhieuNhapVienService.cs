using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Common;
using QuanLyBenhNhan.src.App.Modules.DotDieuTri;
using QuanLyBenhNhan.src.App.Modules.Giuong;
using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong;
using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong.Dtos;
using QuanLyBenhNhan.src.App.Modules.PhieuNhapVien.Dtos;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace QuanLyBenhNhan.src.App.Modules.PhieuNhapVien
{
    internal class PhieuNhapVienService
    {
        private readonly PhieuNhapVienRepository _phieuNhapVienRepository;
        private readonly NhatKyHoatDongRepository _nhatKyHoatDongRepository;
        private readonly GiuongRepository _giuongRepository;
        private readonly DotDieuTriRepository _dotDieuTriRepository;
        private readonly PhanGiuong.PhanGiuongRepository _phanGiuongRepository;

        public PhieuNhapVienService(
            PhieuNhapVienRepository phieuNhapVienRepository,
            NhatKyHoatDongRepository nhatKyHoatDongRepository,
            GiuongRepository giuongRepository,
            DotDieuTriRepository dotDieuTriRepository,
            PhanGiuong.PhanGiuongRepository phanGiuongRepository
        )
        {
            _phieuNhapVienRepository = phieuNhapVienRepository;
            _nhatKyHoatDongRepository = nhatKyHoatDongRepository;
            _giuongRepository = giuongRepository;
            _dotDieuTriRepository = dotDieuTriRepository;
            _phanGiuongRepository = phanGiuongRepository;
        }

        public List<PhieuNhapVienModel> GetAll(string? tuKhoa = null)
        {
            using UnitOfWork uow = new UnitOfWork();
            return _phieuNhapVienRepository.GetAll(uow, tuKhoa);
        }

        public void Create(CreatePhieuNhapVienDto dto)
        {
            using UnitOfWork uow = new UnitOfWork();

            var (maPhieuNhapVien, ngayTao) = _phieuNhapVienRepository.Create(uow, dto);
            _giuongRepository.UpdateTrangThai(uow, new Giuong.Dtos.UpdateTrangThaiGiuongDto(dto.MaGiuong, "Đang dùng"));

            var (maDotDieuTri, ngayVao) = _dotDieuTriRepository.Create(uow, maPhieuNhapVien, ngayTao);
            _phanGiuongRepository.Create(uow, maDotDieuTri, dto.MaGiuong, ngayVao);

            string tacNhan = LoginSession.Current.MaNguoiDung == 0 ? "Hệ thống" : $"{LoginSession.Current.MaNguoiDung}";
            string tenDangNhap = tacNhan == "Hệ thống" ? "Hệ thống" : LoginSession.Current.TenDangNhap;

            _nhatKyHoatDongRepository.Create(uow, new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = ngayTao,
                HanhDong = "Lập phiếu nhập viện",
                TacNhan = tacNhan,
                DoiTuongBiTacDong = "PhieuNhapVien",
                Metadata = JsonSerializer.Serialize(new
                {
                    MoTa = $"Người dùng {tenDangNhap} đã lập 1 phiếu nhập viện mới vào {ngayTao}",
                    ChiTiet = new
                    {
                        MaPhieuNhapVien = maPhieuNhapVien,
                        MaDotDieuTri = maDotDieuTri,
                        dto.MaBenhNhan,
                        dto.MaLoaiDoiTuongThanhToan,
                        dto.MaGiuong,
                        dto.MaBacSi
                    },
                    ThoiGian = ngayTao
                }),
                DiaChiIp = NetworkHelper.GetLocalIp()
            });

            uow.Commit();
        }

        public PhieuNhapVienModel? GetById(int maPhieuNhapVien)
        {
            using UnitOfWork uow = new UnitOfWork();
            return _phieuNhapVienRepository.GetById(uow, maPhieuNhapVien);
        }

        public void Delete(DeletePhieuNhapVienDto dto)
        {
            using UnitOfWork uow = new UnitOfWork();

            var (ngayHuy, maGiuong, maDotDieuTri) = _phieuNhapVienRepository.Delete(uow, dto.MaPhieuNhapVien, dto.LyDoHuy);

            _giuongRepository.UpdateTrangThai(uow, new Giuong.Dtos.UpdateTrangThaiGiuongDto(maGiuong, "Trống"));

            if (maDotDieuTri > 0)
            {
                _phanGiuongRepository.KetThucDangMo(uow, maDotDieuTri, ngayHuy);
                _dotDieuTriRepository.DongKhiHuyPhieuNhap(uow, dto.MaPhieuNhapVien, ngayHuy);
            }

            string tacNhan = LoginSession.Current.MaNguoiDung == 0 ? "Hệ thống" : $"{LoginSession.Current.MaNguoiDung}";
            string tenDangNhap = tacNhan == "Hệ thống" ? "Hệ thống" : LoginSession.Current.TenDangNhap;

            _nhatKyHoatDongRepository.Create(uow, new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = ngayHuy,
                HanhDong = "Huỷ phiếu nhập viện",
                TacNhan = tacNhan,
                DoiTuongBiTacDong = "PhieuNhapVien",
                Metadata = JsonSerializer.Serialize(new
                {
                    MoTa = $"Người dùng {tenDangNhap} đã huỷ phiếu nhập viện mã {dto.MaPhieuNhapVien}",
                    ChiTiet = new
                    {
                        MaPhieuNhapVien = dto.MaPhieuNhapVien,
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
