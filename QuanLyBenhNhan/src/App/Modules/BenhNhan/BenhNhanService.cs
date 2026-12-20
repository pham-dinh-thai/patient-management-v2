using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.App.Modules.BenhNhan.Dtos;
using QuanLyBenhNhan.App.Modules.NhatKyHoatDong;
using QuanLyBenhNhan.App.Modules.NhatKyHoatDong.Dtos;
using System;
using System.Collections.Generic;
using System.Text.Json;

namespace QuanLyBenhNhan.App.Modules.BenhNhan
{
    internal class BenhNhanService
    {
        private readonly BenhNhanRepository _benhNhanRepository;
        private readonly NhatKyHoatDongService _nhatKyHoatDongService;

        public BenhNhanService(
            BenhNhanRepository benhNhanRepository,
            NhatKyHoatDongService nhatKyHoatDongService
        )
        {
            _benhNhanRepository = benhNhanRepository;
            _nhatKyHoatDongService = nhatKyHoatDongService;
        }

        public List<BenhNhanModel> GetAll(string? tuKhoa = null)
        {
            return _benhNhanRepository.GetAll(tuKhoa);
        }

        public BenhNhanModel GetByMaBenhNhan(int maBenhNhan)
        {
            return _benhNhanRepository.GetByMaBenhNhan(maBenhNhan)
                ?? throw new ArgumentException($"Bệnh nhân {maBenhNhan} không tồn tại");
        }

        public void Create(CreateBenhNhanDto dto)
        {
            var (maBenhNhanMoi, ngayTao) = _benhNhanRepository.Create(dto);

            GhiNhatKy(
                ngayTao,
                "Thêm bệnh nhân",
                $"Người dùng {TenTacNhan()} đã thêm bệnh nhân (mã: {maBenhNhanMoi}, họ tên: {dto.HoTen})",
                new { MaBenhNhan = maBenhNhanMoi, dto.HoTen, dto.NgaySinh, dto.GioiTinh, dto.SoCCCD, dto.SoBHYT }
            );
        }

        public void Update(UpdateBenhNhanDto dto)
        {
            DateTime ngaySua = _benhNhanRepository.Update(dto);

            GhiNhatKy(
                ngaySua,
                "Sửa bệnh nhân",
                $"Người dùng {TenTacNhan()} đã sửa bệnh nhân (mã: {dto.MaBenhNhan}, họ tên: {dto.HoTen})",
                new { dto.MaBenhNhan, dto.HoTen, dto.NgaySinh, dto.GioiTinh, dto.SoCCCD, dto.SoBHYT }
            );
        }

        public void Delete(int maBenhNhan)
        {
            DateTime ngayXoa = _benhNhanRepository.Delete(maBenhNhan);

            GhiNhatKy(
                ngayXoa,
                "Xóa bệnh nhân",
                $"Người dùng {TenTacNhan()} đã xóa bệnh nhân (mã: {maBenhNhan})",
                new { MaBenhNhan = maBenhNhan }
            );
        }

        private void GhiNhatKy(DateTime thoiDiem, string hanhDong, string moTa, object? chiTiet)
        {
            _nhatKyHoatDongService.Create(new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = thoiDiem,
                HanhDong = hanhDong,
                TacNhan = MaTacNhan(),
                DoiTuongBiTacDong = "BenhNhan",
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
