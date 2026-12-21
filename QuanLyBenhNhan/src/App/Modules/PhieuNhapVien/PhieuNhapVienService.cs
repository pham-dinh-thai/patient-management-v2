using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Common;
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

        public PhieuNhapVienService(
            PhieuNhapVienRepository phieuNhapVienRepository,
            NhatKyHoatDongRepository nhatKyHoatDongRepository
        )
        {
            _phieuNhapVienRepository = phieuNhapVienRepository;
            _nhatKyHoatDongRepository = nhatKyHoatDongRepository;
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

        public void Update(UpdatePhieuNhapVienDto dto)
        {
            using UnitOfWork uow = new UnitOfWork();

            DateTime ngaySua = _phieuNhapVienRepository.Update(uow, dto);

            string tacNhan = LoginSession.Current.MaNguoiDung == 0 ? "Hệ thống" : $"{LoginSession.Current.MaNguoiDung}";
            string tenDangNhap = tacNhan == "Hệ thống" ? "Hệ thống" : LoginSession.Current.TenDangNhap;

            _nhatKyHoatDongRepository.Create(uow, new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = ngaySua,
                HanhDong = "Sửa phiếu nhập viện",
                TacNhan = tacNhan,
                DoiTuongBiTacDong = "PhieuNhapVien",
                Metadata = JsonSerializer.Serialize(new
                {
                    MoTa = $"Người dùng {tenDangNhap} đã sửa phiếu nhập viện mã {dto.MaPhieuNhapVien}",
                    ChiTiet = new
                    {
                        dto.MaPhieuNhapVien,
                        dto.MaBenhNhan,
                        dto.MaLoaiDoiTuongThanhToan,
                        dto.MaGiuong,
                        dto.MaBacSi
                    },
                    ThoiGian = ngaySua
                }),
                DiaChiIp = NetworkHelper.GetLocalIp()
            });

            uow.Commit();
        }

        public void Huy(int maPhieuNhapVien, string lyDoHuy)
        {
            if (string.IsNullOrWhiteSpace(lyDoHuy))
            {
                throw new ArgumentException("Lý do huỷ không được để trống");
            }

            lyDoHuy = lyDoHuy.Trim();

            if (lyDoHuy.Length > 255)
            {
                throw new ArgumentException("Lý do huỷ tối đa 255 ký tự");
            }

            using UnitOfWork uow = new UnitOfWork();

            DateTime ngayHuy = _phieuNhapVienRepository.Huy(uow, maPhieuNhapVien, lyDoHuy);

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
                    MoTa = $"Người dùng {tenDangNhap} đã huỷ phiếu nhập viện mã {maPhieuNhapVien}",
                    ChiTiet = new
                    {
                        MaPhieuNhapVien = maPhieuNhapVien,
                        LyDoHuy = lyDoHuy
                    },
                    ThoiGian = ngayHuy
                }),
                DiaChiIp = NetworkHelper.GetLocalIp()
            });

            uow.Commit();
        }
    }
}
