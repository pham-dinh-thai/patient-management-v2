using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.App.Modules.NhatKyHoatDong;
using QuanLyBenhNhan.App.Modules.NhatKyHoatDong.Dtos;
using QuanLyBenhNhan.App.Modules.Phong.Dtos;
using System;
using System.Collections.Generic;
using System.Text.Json;

namespace QuanLyBenhNhan.App.Modules.Phong
{
    internal class PhongService
    {
        private readonly PhongRepository _phongRepository;
        private readonly NhatKyHoatDongService _nhatKyHoatDongService;

        public PhongService(
            PhongRepository phongRepository,
            NhatKyHoatDongService nhatKyHoatDongService
        )
        {
            _phongRepository = phongRepository;
            _nhatKyHoatDongService = nhatKyHoatDongService;
        }

        public List<PhongModel> GetAll(string? tuKhoa = null)
        {
            return _phongRepository.GetAll(tuKhoa);
        }

        public PhongModel GetByMaPhong(int maPhong)
        {
            return _phongRepository.GetByMaPhong(maPhong)
                ?? throw new ArgumentException($"Phòng {maPhong} không tồn tại");
        }

        public void Create(CreatePhongDto dto)
        {
            var (maPhongMoi, ngayTao) = _phongRepository.Create(dto);

            GhiNhatKy(
                ngayTao,
                "Thêm phòng",
                $"Người dùng {TenTacNhan()} đã thêm phòng (mã phòng: {maPhongMoi}, tên phòng: {dto.TenPhong})",
                new { MaPhong = maPhongMoi, dto.MaKhoa, dto.TenPhong, dto.LoaiPhong, dto.SucChua }
            );
        }

        public void Update(UpdatePhongDto dto)
        {
            DateTime ngaySua = _phongRepository.Update(dto);

            GhiNhatKy(
                ngaySua,
                "Sửa phòng",
                $"Người dùng {TenTacNhan()} đã sửa phòng (mã phòng: {dto.MaPhong}, tên phòng: {dto.TenPhong})",
                new { dto.MaPhong, dto.MaKhoa, dto.TenPhong, dto.LoaiPhong, dto.SucChua }
            );
        }

        public void Delete(int maPhong)
        {
            DateTime ngayXoa = _phongRepository.Delete(maPhong);

            GhiNhatKy(
                ngayXoa,
                "Xóa phòng",
                $"Người dùng {TenTacNhan()} đã xóa phòng (mã phòng: {maPhong})",
                new { MaPhong = maPhong }
            );
        }

        private void GhiNhatKy(DateTime thoiDiem, string hanhDong, string moTa, object? chiTiet)
        {
            _nhatKyHoatDongService.Create(new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = thoiDiem,
                HanhDong = hanhDong,
                TacNhan = MaTacNhan(),
                DoiTuongBiTacDong = "Phong",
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
