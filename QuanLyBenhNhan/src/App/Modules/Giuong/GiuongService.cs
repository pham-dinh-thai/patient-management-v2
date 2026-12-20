using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.App.Modules.Giuong.Dtos;
using QuanLyBenhNhan.App.Modules.NhatKyHoatDong;
using QuanLyBenhNhan.App.Modules.NhatKyHoatDong.Dtos;
using System;
using System.Collections.Generic;
using System.Text.Json;

namespace QuanLyBenhNhan.App.Modules.Giuong
{
    internal class GiuongService
    {
        private readonly GiuongRepository _giuongRepository;
        private readonly NhatKyHoatDongService _nhatKyHoatDongService;

        public GiuongService(
            GiuongRepository giuongRepository,
            NhatKyHoatDongService nhatKyHoatDongService
        )
        {
            _giuongRepository = giuongRepository;
            _nhatKyHoatDongService = nhatKyHoatDongService;
        }

        public List<GiuongModel> GetAll(string? tuKhoa = null)
        {
            return _giuongRepository.GetAll(tuKhoa);
        }

        public GiuongModel GetByMaGiuong(int maGiuong)
        {
            return _giuongRepository.GetByMaGiuong(maGiuong)
                ?? throw new ArgumentException($"Giường {maGiuong} không tồn tại");
        }

        public void Create(CreateGiuongDto dto)
        {
            var (maGiuongMoi, ngayTao) = _giuongRepository.Create(dto);

            GhiNhatKy(
                ngayTao,
                "Thêm giường",
                $"Người dùng {TenTacNhan()} đã thêm giường (mã giường: {maGiuongMoi}, tên giường: {dto.TenGiuong})",
                new { MaGiuong = maGiuongMoi, dto.MaPhong, dto.TenGiuong, dto.LoaiGiuong, dto.GiaGiuong, dto.TrangThai }
            );
        }

        public void Update(UpdateGiuongDto dto)
        {
            DateTime ngaySua = _giuongRepository.Update(dto);

            GhiNhatKy(
                ngaySua,
                "Sửa giường",
                $"Người dùng {TenTacNhan()} đã sửa giường (mã giường: {dto.MaGiuong}, tên giường: {dto.TenGiuong})",
                new { dto.MaGiuong, dto.MaPhong, dto.TenGiuong, dto.LoaiGiuong, dto.GiaGiuong, dto.TrangThai }
            );
        }

        public void Delete(int maGiuong)
        {
            DateTime ngayXoa = _giuongRepository.Delete(maGiuong);

            GhiNhatKy(
                ngayXoa,
                "Xóa giường",
                $"Người dùng {TenTacNhan()} đã xóa giường (mã giường: {maGiuong})",
                new { MaGiuong = maGiuong }
            );
        }

        private void GhiNhatKy(DateTime thoiDiem, string hanhDong, string moTa, object? chiTiet)
        {
            _nhatKyHoatDongService.Create(new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = thoiDiem,
                HanhDong = hanhDong,
                TacNhan = MaTacNhan(),
                DoiTuongBiTacDong = "Giuong",
                Metadata = JsonSerializer.Serialize(new { MoTa = moTa, ChiTiet = chiTiet }),
                DiaChiIp = NetworkHelper.GetLocalIp()
            });
        }

        private static string TenTacNhan()
        {
            if (LoginSession.Current.MaNguoiDung == 0)
            {
                return "Hệ thống";
            }

            return $"{LoginSession.Current.HoTenNguoiDung} (mã: {LoginSession.Current.MaNguoiDung})";
        }

        private static string MaTacNhan()
        {
            return LoginSession.Current.MaNguoiDung != 0
                ? LoginSession.Current.MaNguoiDung.ToString()
                : "Hệ thống";
        }
    }
}
