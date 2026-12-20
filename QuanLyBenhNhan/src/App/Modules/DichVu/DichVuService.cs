using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.App.Modules.DichVu.Dtos;
using QuanLyBenhNhan.App.Modules.NhatKyHoatDong;
using QuanLyBenhNhan.App.Modules.NhatKyHoatDong.Dtos;
using System;
using System.Collections.Generic;
using System.Text.Json;

namespace QuanLyBenhNhan.App.Modules.DichVu
{
    internal class DichVuService
    {
        private readonly DichVuRepository _dichVuRepository;
        private readonly NhatKyHoatDongService _nhatKyHoatDongService;

        public DichVuService(
            DichVuRepository dichVuRepository,
            NhatKyHoatDongService nhatKyHoatDongService
        )
        {
            _dichVuRepository = dichVuRepository;
            _nhatKyHoatDongService = nhatKyHoatDongService;
        }

        public List<DichVuModel> GetAll(string? tuKhoa = null)
        {
            return _dichVuRepository.GetAll(tuKhoa);
        }

        public DichVuModel GetByMaDichVu(int maDichVu)
        {
            return _dichVuRepository.GetByMaDichVu(maDichVu)
                ?? throw new ArgumentException($"Dịch vụ {maDichVu} không tồn tại");
        }

        public void Create(CreateDichVuDto dto)
        {
            var (maDichVuMoi, ngayTao) = _dichVuRepository.Create(dto);

            GhiNhatKy(
                ngayTao,
                "Thêm dịch vụ",
                $"Người dùng {TenTacNhan()} đã thêm dịch vụ (mã dịch vụ: {maDichVuMoi}, tên dịch vụ: {dto.TenDichVu})",
                new { MaDichVu = maDichVuMoi, dto.TenDichVu, dto.NhomDichVu, dto.DonViTinh, dto.DonGia, dto.TrongPhamViBHYT }
            );
        }

        public void Update(UpdateDichVuDto dto)
        {
            DateTime ngaySua = _dichVuRepository.Update(dto);

            GhiNhatKy(
                ngaySua,
                "Sửa dịch vụ",
                $"Người dùng {TenTacNhan()} đã sửa dịch vụ (mã dịch vụ: {dto.MaDichVu}, tên dịch vụ: {dto.TenDichVu})",
                new { dto.MaDichVu, dto.TenDichVu, dto.NhomDichVu, dto.DonViTinh, dto.DonGia, dto.TrongPhamViBHYT }
            );
        }

        public void Delete(int maDichVu)
        {
            DateTime ngayXoa = _dichVuRepository.Delete(maDichVu);

            GhiNhatKy(
                ngayXoa,
                "Xóa dịch vụ",
                $"Người dùng {TenTacNhan()} đã xóa dịch vụ (mã dịch vụ: {maDichVu})",
                new { MaDichVu = maDichVu }
            );
        }

        private void GhiNhatKy(DateTime thoiDiem, string hanhDong, string moTa, object? chiTiet)
        {
            _nhatKyHoatDongService.Create(new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = thoiDiem,
                HanhDong = hanhDong,
                TacNhan = MaTacNhan(),
                DoiTuongBiTacDong = "DichVu",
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
