using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.App.Modules.LoaiDoiTuongThanhToan.Dtos;
using QuanLyBenhNhan.App.Modules.NhatKyHoatDong;
using QuanLyBenhNhan.App.Modules.NhatKyHoatDong.Dtos;
using System;
using System.Collections.Generic;
using System.Text.Json;

namespace QuanLyBenhNhan.App.Modules.LoaiDoiTuongThanhToan
{
    internal class LoaiDoiTuongThanhToanService
    {
        private readonly LoaiDoiTuongThanhToanRepository _loaiRepository;
        private readonly NhatKyHoatDongService _nhatKyHoatDongService;

        public LoaiDoiTuongThanhToanService(
            LoaiDoiTuongThanhToanRepository loaiRepository,
            NhatKyHoatDongService nhatKyHoatDongService
        )
        {
            _loaiRepository = loaiRepository;
            _nhatKyHoatDongService = nhatKyHoatDongService;
        }

        public List<LoaiDoiTuongThanhToanModel> GetAll(string? tuKhoa = null)
        {
            return _loaiRepository.GetAll(tuKhoa);
        }

        public LoaiDoiTuongThanhToanModel GetByMaLoai(int maLoai)
        {
            return _loaiRepository.GetByMaLoai(maLoai)
                ?? throw new ArgumentException($"Loại đối tượng thanh toán {maLoai} không tồn tại");
        }

        public void Create(CreateLoaiDoiTuongThanhToanDto dto)
        {
            var (maLoaiMoi, ngayTao) = _loaiRepository.Create(dto);

            GhiNhatKy(
                ngayTao,
                "Thêm loại đối tượng thanh toán",
                $"Người dùng {TenTacNhan()} đã thêm loại đối tượng thanh toán (mã: {maLoaiMoi}, tên: {dto.TenLoai})",
                new { MaLoai = maLoaiMoi, dto.TenLoai, dto.TyLeHuong, dto.LaBHYT, dto.MoTa }
            );
        }

        public void Update(UpdateLoaiDoiTuongThanhToanDto dto)
        {
            DateTime ngaySua = _loaiRepository.Update(dto);

            GhiNhatKy(
                ngaySua,
                "Sửa loại đối tượng thanh toán",
                $"Người dùng {TenTacNhan()} đã sửa loại đối tượng thanh toán (mã: {dto.MaLoai}, tên: {dto.TenLoai})",
                new { dto.MaLoai, dto.TenLoai, dto.TyLeHuong, dto.LaBHYT, dto.MoTa }
            );
        }

        public void Delete(int maLoai)
        {
            DateTime ngayXoa = _loaiRepository.Delete(maLoai);

            GhiNhatKy(
                ngayXoa,
                "Xóa loại đối tượng thanh toán",
                $"Người dùng {TenTacNhan()} đã xóa loại đối tượng thanh toán (mã: {maLoai})",
                new { MaLoai = maLoai }
            );
        }

        private void GhiNhatKy(DateTime thoiDiem, string hanhDong, string moTa, object? chiTiet)
        {
            _nhatKyHoatDongService.Create(new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = thoiDiem,
                HanhDong = hanhDong,
                TacNhan = MaTacNhan(),
                DoiTuongBiTacDong = "LoaiDoiTuongThanhToan",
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
