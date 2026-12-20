using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.App.Modules.Khoa.Dtos;
using QuanLyBenhNhan.App.Modules.NhatKyHoatDong;
using QuanLyBenhNhan.App.Modules.NhatKyHoatDong.Dtos;
using System;
using System.Collections.Generic;
using System.Text.Json;

namespace QuanLyBenhNhan.App.Modules.Khoa
{
    internal class KhoaService
    {
        private readonly KhoaRepository _khoaRepository;
        private readonly NhatKyHoatDongService _nhatKyHoatDongService;

        public KhoaService(
            KhoaRepository khoaRepository,
            NhatKyHoatDongService nhatKyHoatDongService
        )
        {
            _khoaRepository = khoaRepository;
            _nhatKyHoatDongService = nhatKyHoatDongService;
        }

        public List<KhoaModel> GetAll(string? tuKhoa = null)
        {
            return _khoaRepository.GetAll(tuKhoa);
        }

        public KhoaModel GetByMaKhoa(int maKhoa)
        {
            return _khoaRepository.GetByMaKhoa(maKhoa)
                ?? throw new ArgumentException($"Khoa {maKhoa} không tồn tại");
        }

        public void Create(CreateKhoaDto dto)
        {
            var (maKhoaMoi, ngayTao) = _khoaRepository.Create(dto);

            GhiNhatKy(
                ngayTao,
                "Thêm khoa",
                $"Người dùng {TenTacNhan()} đã thêm khoa (mã khoa: {maKhoaMoi}, tên khoa: {dto.TenKhoa})",
                new { MaKhoa = maKhoaMoi, dto.TenKhoa, dto.MoTa }
            );
        }

        public void Update(UpdateKhoaDto dto)
        {
            DateTime ngaySua = _khoaRepository.Update(dto);

            GhiNhatKy(
                ngaySua,
                "Sửa khoa",
                $"Người dùng {TenTacNhan()} đã sửa khoa (mã khoa: {dto.MaKhoa}, tên khoa: {dto.TenKhoa})",
                new { dto.MaKhoa, dto.TenKhoa, dto.MoTa }
            );
        }

        public void Delete(int maKhoa)
        {
            DateTime ngayXoa = _khoaRepository.Delete(maKhoa);

            GhiNhatKy(
                ngayXoa,
                "Xóa khoa",
                $"Người dùng {TenTacNhan()} đã xóa khoa (mã khoa: {maKhoa})",
                new { MaKhoa = maKhoa }
            );
        }

        private void GhiNhatKy(DateTime thoiDiem, string hanhDong, string moTa, object? chiTiet)
        {
            _nhatKyHoatDongService.Create(new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = thoiDiem,
                HanhDong = hanhDong,
                TacNhan = MaTacNhan(),
                DoiTuongBiTacDong = "Khoa",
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
