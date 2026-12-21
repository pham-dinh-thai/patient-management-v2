using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong;
using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong.Dtos;
using QuanLyBenhNhan.src.App.Modules.PhanQuyenNguoiDung.Dtos;
using QuanLyBenhNhan.src.App.Common;
using System;
using System.Collections.Generic;
using System.Text.Json;

namespace QuanLyBenhNhan.src.App.Modules.PhanQuyenNguoiDung
{
    internal class VaiTroService
    {
        readonly VaiTroRepository _vaiTroRepository;
        private readonly NhatKyHoatDongRepository _nhatKyHoatDongRepository;

        public VaiTroService(VaiTroRepository vaiTroRepository, NhatKyHoatDongRepository nhatKyHoatDongRepository)
        {
            _vaiTroRepository = vaiTroRepository;
            _nhatKyHoatDongRepository = nhatKyHoatDongRepository;
        }

        public List<VaiTroModel> GetAll()
        {
            using UnitOfWork uow = new UnitOfWork();
            return _vaiTroRepository.GetAll(uow);
        }

        public void Create(CreateVaiTroDto dto)
        {
            using UnitOfWork uow = new UnitOfWork();

            var (maVaiTroMoi, ngayTao) = _vaiTroRepository.Create(uow, dto);

            string tenTacNhan = LoginSession.Current.MaNguoiDung == 0
                ? "Hệ thống"
                : $"{LoginSession.Current.HoTenNguoiDung} (mã: {LoginSession.Current.MaNguoiDung})";
            string maTacNhan = LoginSession.Current.MaNguoiDung != 0
                ? LoginSession.Current.MaNguoiDung.ToString()
                : "Hệ thống";

            _nhatKyHoatDongRepository.Create(uow, new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = ngayTao,
                HanhDong = "Thêm vai trò",
                TacNhan = maTacNhan,
                DoiTuongBiTacDong = "VaiTro",
                Metadata = JsonSerializer.Serialize(new
                {
                    MoTa = $"Người dùng {tenTacNhan} đã thêm vai trò (mã vai trò: {maVaiTroMoi}, tên vai trò: {dto.TenVaiTro})",
                    ChiTiet = new { MaVaiTro = maVaiTroMoi, dto.TenVaiTro }
                }),
                DiaChiIp = NetworkHelper.GetLocalIp()
            });

            uow.Commit();
        }

        public void Update(UpdateVaiTroDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.TenVaiTro))
            {
                throw new ArgumentException("Tên vai trò không được để trống");
            }

            using UnitOfWork uow = new UnitOfWork();

            DateTime ngaySua = _vaiTroRepository.Update(uow, new UpdateVaiTroDto(dto.MaVaiTro, dto.TenVaiTro.Trim()));

            string tenTacNhan = LoginSession.Current.MaNguoiDung == 0
                ? "Hệ thống"
                : $"{LoginSession.Current.HoTenNguoiDung} (mã: {LoginSession.Current.MaNguoiDung})";
            string maTacNhan = LoginSession.Current.MaNguoiDung != 0
                ? LoginSession.Current.MaNguoiDung.ToString()
                : "Hệ thống";

            _nhatKyHoatDongRepository.Create(uow, new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = ngaySua,
                HanhDong = "Sửa vai trò",
                TacNhan = maTacNhan,
                DoiTuongBiTacDong = "VaiTro",
                Metadata = JsonSerializer.Serialize(new
                {
                    MoTa = $"Người dùng {tenTacNhan} đã sửa vai trò (mã vai trò: {dto.MaVaiTro}, tên vai trò: {dto.TenVaiTro})",
                    ChiTiet = new { dto.MaVaiTro, dto.TenVaiTro }
                }),
                DiaChiIp = NetworkHelper.GetLocalIp()
            });

            uow.Commit();
        }

        public void Delete(int maVaiTro)
        {
            using UnitOfWork uow = new UnitOfWork();

            DateTime ngayXoa = _vaiTroRepository.Delete(uow, maVaiTro);

            string tenTacNhan = LoginSession.Current.MaNguoiDung == 0
                ? "Hệ thống"
                : $"{LoginSession.Current.HoTenNguoiDung} (mã: {LoginSession.Current.MaNguoiDung})";
            string maTacNhan = LoginSession.Current.MaNguoiDung != 0
                ? LoginSession.Current.MaNguoiDung.ToString()
                : "Hệ thống";

            _nhatKyHoatDongRepository.Create(uow, new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = ngayXoa,
                HanhDong = "Xóa vai trò",
                TacNhan = maTacNhan,
                DoiTuongBiTacDong = "VaiTro",
                Metadata = JsonSerializer.Serialize(new
                {
                    MoTa = $"Người dùng {tenTacNhan} đã xóa vai trò (mã vai trò: {maVaiTro})",
                    ChiTiet = new { MaVaiTro = maVaiTro }
                }),
                DiaChiIp = NetworkHelper.GetLocalIp()
            });

            uow.Commit();
        }
    }
}
