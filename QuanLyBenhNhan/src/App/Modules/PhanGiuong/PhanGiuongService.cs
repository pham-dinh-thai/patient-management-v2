using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Common;
using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong;
using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong.Dtos;
using QuanLyBenhNhan.src.App.Modules.PhanGiuong.Dtos;
using System.Collections.Generic;
using System.Text.Json;

namespace QuanLyBenhNhan.src.App.Modules.PhanGiuong
{
    internal class PhanGiuongService
    {
        private readonly PhanGiuongRepository _phanGiuongRepository;
        private readonly NhatKyHoatDongRepository _nhatKyHoatDongRepository;

        public PhanGiuongService(
            PhanGiuongRepository phanGiuongRepository,
            NhatKyHoatDongRepository nhatKyHoatDongRepository
        )
        {
            _phanGiuongRepository = phanGiuongRepository;
            _nhatKyHoatDongRepository = nhatKyHoatDongRepository;
        }

        public List<PhanGiuongModel> GetAll(string? tuKhoa = null)
        {
            using UnitOfWork uow = new UnitOfWork();
            return _phanGiuongRepository.GetAll(uow, tuKhoa);
        }

        public void ChonHoacChuyenGiuong(PhanGiuongDto dto)
        {
            using UnitOfWork uow = new UnitOfWork();

            var (maPhanGiuongMoi, maGiuongCu, thoiDiem) = _phanGiuongRepository.ChonHoacChuyenGiuong(uow, dto);

            bool laChuyenGiuong = maGiuongCu.HasValue;
            string tacNhan = LoginSession.Current.MaNguoiDung == 0 ? "Hệ thống" : $"{LoginSession.Current.MaNguoiDung}";
            string tenDangNhap = tacNhan == "Hệ thống" ? "Hệ thống" : LoginSession.Current.TenDangNhap;

            _nhatKyHoatDongRepository.Create(uow, new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = thoiDiem,
                HanhDong = laChuyenGiuong ? "Chuyển giường" : "Phân giường",
                TacNhan = tacNhan,
                DoiTuongBiTacDong = "PhanGiuong",
                Metadata = JsonSerializer.Serialize(new
                {
                    MoTa = laChuyenGiuong
                        ? $"Người dùng {tenDangNhap} đã chuyển giường cho đợt điều trị #{dto.MaDotDieuTri}"
                        : $"Người dùng {tenDangNhap} đã phân giường cho đợt điều trị #{dto.MaDotDieuTri}",
                    ChiTiet = new
                    {
                        MaPhanGiuongMoi = maPhanGiuongMoi,
                        dto.MaDotDieuTri,
                        MaGiuongCu = maGiuongCu,
                        MaGiuongMoi = dto.MaGiuong,
                        dto.GhiChu
                    },
                    ThoiGian = thoiDiem
                }),
                DiaChiIp = NetworkHelper.GetLocalIp()
            });

            uow.Commit();
        }
    }
}
