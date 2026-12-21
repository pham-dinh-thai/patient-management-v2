using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Modules.DichVu.Dtos;
using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong;
using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong.Dtos;
using QuanLyBenhNhan.src.App.Common;
using System;
using System.Collections.Generic;
using System.Text.Json;

namespace QuanLyBenhNhan.src.App.Modules.DichVu
{
    internal class DichVuService
    {
        private readonly DichVuRepository _dichVuRepository;
        private readonly NhatKyHoatDongRepository _nhatKyHoatDongRepository;

        public DichVuService(DichVuRepository dichVuRepository, NhatKyHoatDongRepository nhatKyHoatDongRepository)
        {
            _dichVuRepository = dichVuRepository;
            _nhatKyHoatDongRepository = nhatKyHoatDongRepository;
        }

        public List<DichVuModel> GetAll(string? tuKhoa = null)
        {
            using UnitOfWork uow = new UnitOfWork();
            return _dichVuRepository.GetAll(uow, tuKhoa);
        }

        public void Create(CreateDichVuDto dto)
        {
            using UnitOfWork uow = new UnitOfWork();

            var (maDichVuMoi, ngayTao) = _dichVuRepository.Create(uow, dto);

            string tenTacNhan = LoginSession.Current.MaNguoiDung == 0
                ? "Hệ thống"
                : $"{LoginSession.Current.HoTenNguoiDung} (mã: {LoginSession.Current.MaNguoiDung})";
            string maTacNhan = LoginSession.Current.MaNguoiDung != 0
                ? LoginSession.Current.MaNguoiDung.ToString()
                : "Hệ thống";

            _nhatKyHoatDongRepository.Create(uow, new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = ngayTao,
                HanhDong = "Thêm dịch vụ",
                TacNhan = maTacNhan,
                DoiTuongBiTacDong = "DichVu",
                Metadata = JsonSerializer.Serialize(new
                {
                    MoTa = $"Người dùng {tenTacNhan} đã thêm dịch vụ (mã dịch vụ: {maDichVuMoi}, tên dịch vụ: {dto.TenDichVu})",
                    ChiTiet = new { MaDichVu = maDichVuMoi, dto.TenDichVu, dto.NhomDichVu, dto.DonViTinh, dto.DonGia, dto.TrongPhamViBHYT }
                }),
                DiaChiIp = NetworkHelper.GetLocalIp()
            });

            uow.Commit();
        }

        public void Update(UpdateDichVuDto dto)
        {
            using UnitOfWork uow = new UnitOfWork();

            DateTime ngaySua = _dichVuRepository.Update(uow, dto);

            string tenTacNhan = LoginSession.Current.MaNguoiDung == 0
                ? "Hệ thống"
                : $"{LoginSession.Current.HoTenNguoiDung} (mã: {LoginSession.Current.MaNguoiDung})";
            string maTacNhan = LoginSession.Current.MaNguoiDung != 0
                ? LoginSession.Current.MaNguoiDung.ToString()
                : "Hệ thống";

            _nhatKyHoatDongRepository.Create(uow, new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = ngaySua,
                HanhDong = "Sửa dịch vụ",
                TacNhan = maTacNhan,
                DoiTuongBiTacDong = "DichVu",
                Metadata = JsonSerializer.Serialize(new
                {
                    MoTa = $"Người dùng {tenTacNhan} đã sửa dịch vụ (mã dịch vụ: {dto.MaDichVu}, tên dịch vụ: {dto.TenDichVu})",
                    ChiTiet = new { dto.MaDichVu, dto.TenDichVu, dto.NhomDichVu, dto.DonViTinh, dto.DonGia, dto.TrongPhamViBHYT }
                }),
                DiaChiIp = NetworkHelper.GetLocalIp()
            });

            uow.Commit();
        }

        public void Delete(int maDichVu)
        {
            using UnitOfWork uow = new UnitOfWork();

            DateTime ngayXoa = _dichVuRepository.Delete(uow, maDichVu);

            string tenTacNhan = LoginSession.Current.MaNguoiDung == 0
                ? "Hệ thống"
                : $"{LoginSession.Current.HoTenNguoiDung} (mã: {LoginSession.Current.MaNguoiDung})";
            string maTacNhan = LoginSession.Current.MaNguoiDung != 0
                ? LoginSession.Current.MaNguoiDung.ToString()
                : "Hệ thống";

            _nhatKyHoatDongRepository.Create(uow, new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = ngayXoa,
                HanhDong = "Xóa dịch vụ",
                TacNhan = maTacNhan,
                DoiTuongBiTacDong = "DichVu",
                Metadata = JsonSerializer.Serialize(new
                {
                    MoTa = $"Người dùng {tenTacNhan} đã xóa dịch vụ (mã dịch vụ: {maDichVu})",
                    ChiTiet = new { MaDichVu = maDichVu }
                }),
                DiaChiIp = NetworkHelper.GetLocalIp()
            });

            uow.Commit();
        }
    }
}
