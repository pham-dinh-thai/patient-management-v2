using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Modules.Khoa.Dtos;
using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong;
using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong.Dtos;
using QuanLyBenhNhan.src.App.Common;
using System;
using System.Collections.Generic;
using System.Text.Json;

namespace QuanLyBenhNhan.src.App.Modules.Khoa
{
    internal class KhoaService
    {
        private readonly KhoaRepository _khoaRepository;
        private readonly NhatKyHoatDongRepository _nhatKyHoatDongRepository;

        public KhoaService(KhoaRepository khoaRepository, NhatKyHoatDongRepository nhatKyHoatDongRepository)
        {
            _khoaRepository = khoaRepository;
            _nhatKyHoatDongRepository = nhatKyHoatDongRepository;
        }

        public List<KhoaModel> GetAll(string? tuKhoa = null)
        {
            using UnitOfWork uow = new UnitOfWork();
            return _khoaRepository.GetAll(uow, tuKhoa);
        }

        public void Create(CreateKhoaDto dto)
        {
            using UnitOfWork uow = new UnitOfWork();

            var (maKhoaMoi, ngayTao) = _khoaRepository.Create(uow, dto);

            string tenTacNhan = LoginSession.Current.MaNguoiDung == 0
                ? "Hệ thống"
                : $"{LoginSession.Current.HoTenNguoiDung} (mã: {LoginSession.Current.MaNguoiDung})";
            string maTacNhan = LoginSession.Current.MaNguoiDung != 0
                ? LoginSession.Current.MaNguoiDung.ToString()
                : "Hệ thống";

            _nhatKyHoatDongRepository.Create(uow, new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = ngayTao,
                HanhDong = "Thêm khoa",
                TacNhan = maTacNhan,
                DoiTuongBiTacDong = "Khoa",
                Metadata = JsonSerializer.Serialize(new
                {
                    MoTa = $"Người dùng {tenTacNhan} đã thêm khoa (mã khoa: {maKhoaMoi}, tên khoa: {dto.TenKhoa})",
                    ChiTiet = new { MaKhoa = maKhoaMoi, dto.TenKhoa, dto.MoTa }
                }),
                DiaChiIp = NetworkHelper.GetLocalIp()
            });

            uow.Commit();
        }

        public void Update(UpdateKhoaDto dto)
        {
            using UnitOfWork uow = new UnitOfWork();

            DateTime ngaySua = _khoaRepository.Update(uow, dto);

            string tenTacNhan = LoginSession.Current.MaNguoiDung == 0
                ? "Hệ thống"
                : $"{LoginSession.Current.HoTenNguoiDung} (mã: {LoginSession.Current.MaNguoiDung})";
            string maTacNhan = LoginSession.Current.MaNguoiDung != 0
                ? LoginSession.Current.MaNguoiDung.ToString()
                : "Hệ thống";

            _nhatKyHoatDongRepository.Create(uow, new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = ngaySua,
                HanhDong = "Sửa khoa",
                TacNhan = maTacNhan,
                DoiTuongBiTacDong = "Khoa",
                Metadata = JsonSerializer.Serialize(new
                {
                    MoTa = $"Người dùng {tenTacNhan} đã sửa khoa (mã khoa: {dto.MaKhoa}, tên khoa: {dto.TenKhoa})",
                    ChiTiet = new { dto.MaKhoa, dto.TenKhoa, dto.MoTa }
                }),
                DiaChiIp = NetworkHelper.GetLocalIp()
            });

            uow.Commit();
        }

        public void Delete(int maKhoa)
        {
            using UnitOfWork uow = new UnitOfWork();

            DateTime ngayXoa = _khoaRepository.Delete(uow, maKhoa);

            string tenTacNhan = LoginSession.Current.MaNguoiDung == 0
                ? "Hệ thống"
                : $"{LoginSession.Current.HoTenNguoiDung} (mã: {LoginSession.Current.MaNguoiDung})";
            string maTacNhan = LoginSession.Current.MaNguoiDung != 0
                ? LoginSession.Current.MaNguoiDung.ToString()
                : "Hệ thống";

            _nhatKyHoatDongRepository.Create(uow, new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = ngayXoa,
                HanhDong = "Xóa khoa",
                TacNhan = maTacNhan,
                DoiTuongBiTacDong = "Khoa",
                Metadata = JsonSerializer.Serialize(new
                {
                    MoTa = $"Người dùng {tenTacNhan} đã xóa khoa (mã khoa: {maKhoa})",
                    ChiTiet = new { MaKhoa = maKhoa }
                }),
                DiaChiIp = NetworkHelper.GetLocalIp()
            });

            uow.Commit();
        }
    }
}
