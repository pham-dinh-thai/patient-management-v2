using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Common;
using QuanLyBenhNhan.src.App.Modules.DotDieuTri;
using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong;
using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong.Dtos;
using QuanLyBenhNhan.src.App.Modules.PhieuXuatVien.Dtos;
using System.Collections.Generic;
using System.Text.Json;

namespace QuanLyBenhNhan.src.App.Modules.PhieuXuatVien
{
    internal class PhieuXuatVienService
    {
        private readonly PhieuXuatVienRepository _phieuXuatVienRepository;
        private readonly DotDieuTriRepository _dotDieuTriRepository;
        private readonly NhatKyHoatDongRepository _nhatKyHoatDongRepository;

        public PhieuXuatVienService(
            PhieuXuatVienRepository phieuXuatVienRepository,
            DotDieuTriRepository dotDieuTriRepository,
            NhatKyHoatDongRepository nhatKyHoatDongRepository
        )
        {
            _phieuXuatVienRepository = phieuXuatVienRepository;
            _dotDieuTriRepository = dotDieuTriRepository;
            _nhatKyHoatDongRepository = nhatKyHoatDongRepository;
        }

        public List<PhieuXuatVienModel> GetAll(string? tuKhoa = null)
        {
            using UnitOfWork uow = new UnitOfWork();
            return _phieuXuatVienRepository.GetAll(uow, tuKhoa);
        }

        public PhieuXuatVienModel? GetById(int maPhieuXuatVien)
        {
            using UnitOfWork uow = new UnitOfWork();
            return _phieuXuatVienRepository.GetById(uow, maPhieuXuatVien);
        }

        public void Create(CreatePhieuXuatVienDto dto)
        {
            using UnitOfWork uow = new UnitOfWork();

            var (maPhieuXuatVien, maDotDieuTri, ngayTao, ngayXuatVien) = _phieuXuatVienRepository.Create(uow, dto);
            _dotDieuTriRepository.GanPhieuXuat(uow, maDotDieuTri, maPhieuXuatVien, ngayTao);

            string tacNhan = LoginSession.Current.MaNguoiDung == 0 ? "Hệ thống" : $"{LoginSession.Current.MaNguoiDung}";
            string tenDangNhap = tacNhan == "Hệ thống" ? "Hệ thống" : LoginSession.Current.TenDangNhap;

            _nhatKyHoatDongRepository.Create(uow, new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = ngayTao,
                HanhDong = "Lập phiếu xuất viện",
                TacNhan = tacNhan,
                DoiTuongBiTacDong = "PhieuXuatVien",
                Metadata = JsonSerializer.Serialize(new
                {
                    MoTa = $"Người dùng {tenDangNhap} đã lập 1 phiếu xuất viện mới vào {ngayTao}",
                    ChiTiet = new
                    {
                        MaPhieuXuatVien = maPhieuXuatVien,
                        MaDotDieuTri = maDotDieuTri,
                        NgayXuatVien = ngayXuatVien,
                        dto.MaBacSi,
                        dto.HinhThucRaVien
                    },
                    ThoiGian = ngayTao
                }),
                DiaChiIp = NetworkHelper.GetLocalIp()
            });

            uow.Commit();
        }

        public void Delete(DeletePhieuXuatVienDto dto)
        {
            using UnitOfWork uow = new UnitOfWork();

            var (ngayHuy, maDotDieuTri, maPhieuXuatVien) = _phieuXuatVienRepository.Delete(uow, dto.MaPhieuXuatVien, dto.LyDoHuy);
            _dotDieuTriRepository.BoGanPhieuXuat(uow, maDotDieuTri, maPhieuXuatVien, ngayHuy);

            string tacNhan = LoginSession.Current.MaNguoiDung == 0 ? "Hệ thống" : $"{LoginSession.Current.MaNguoiDung}";
            string tenDangNhap = tacNhan == "Hệ thống" ? "Hệ thống" : LoginSession.Current.TenDangNhap;

            _nhatKyHoatDongRepository.Create(uow, new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = ngayHuy,
                HanhDong = "Huỷ phiếu xuất viện",
                TacNhan = tacNhan,
                DoiTuongBiTacDong = "PhieuXuatVien",
                Metadata = JsonSerializer.Serialize(new
                {
                    MoTa = $"Người dùng {tenDangNhap} đã huỷ phiếu xuất viện mã {dto.MaPhieuXuatVien}",
                    ChiTiet = new
                    {
                        MaPhieuXuatVien = dto.MaPhieuXuatVien,
                        MaDotDieuTri = maDotDieuTri,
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
