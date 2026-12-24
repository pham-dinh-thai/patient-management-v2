using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Common;
using QuanLyBenhNhan.src.App.Modules.BangKeChiPhi.Dtos;
using QuanLyBenhNhan.src.App.Modules.DotDieuTri;
using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong;
using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong.Dtos;
using System;
using System.Collections.Generic;
using System.Text.Json;

namespace QuanLyBenhNhan.src.App.Modules.BangKeChiPhi
{
    internal class BangKeChiPhiService
    {
        private readonly BangKeChiPhiRepository _bangKeChiPhiRepository;
        private readonly NhatKyHoatDongRepository _nhatKyHoatDongRepository;

        public BangKeChiPhiService(
            BangKeChiPhiRepository bangKeChiPhiRepository,
            NhatKyHoatDongRepository nhatKyHoatDongRepository
        )
        {
            _bangKeChiPhiRepository = bangKeChiPhiRepository;
            _nhatKyHoatDongRepository = nhatKyHoatDongRepository;
        }

        public List<BangKeChiPhiModel> GetAll(int? maDotDieuTri = null)
        {
            using UnitOfWork uow = new UnitOfWork();
            return _bangKeChiPhiRepository.GetAll(uow, maDotDieuTri);
        }

        public BangKeChiPhiModel? GetById(int maBangKe)
        {
            using UnitOfWork uow = new UnitOfWork();
            return _bangKeChiPhiRepository.GetById(uow, maBangKe);
        }

        public List<DotDieuTriModel> GetDanhSachDotCoTheLapBangKe()
        {
            using UnitOfWork uow = new UnitOfWork();
            return _bangKeChiPhiRepository.GetDanhSachDotCoTheLapBangKe(uow);
        }

        public void Create(CreateBangKeChiPhiDto dto)
        {
            if (dto is null || dto.MaDotDieuTri <= 0)
            {
                throw new ArgumentException("Vui lòng chọn đợt điều trị để lập bảng kê");
            }

            using UnitOfWork uow = new UnitOfWork();

            var info = _bangKeChiPhiRepository.GetDotDieuTriLapBangKeInfo(uow, dto.MaDotDieuTri);
            KiemTraDotCoTheLapSua(uow, dto.MaDotDieuTri, info);

            if (info!.MaBangKeHieuLuc.HasValue)
            {
                throw new ArgumentException($"Đợt điều trị #{dto.MaDotDieuTri} đã có bảng kê chi phí #{info.MaBangKeHieuLuc} chưa hủy");
            }
            if (info.MaHoaDonHieuLuc.HasValue)
            {
                throw new ArgumentException($"Đợt điều trị #{dto.MaDotDieuTri} đã lập hóa đơn viện phí #{info.MaHoaDonHieuLuc}");
            }

            var (ngayTao, maBangKe) = _bangKeChiPhiRepository.Create(uow, dto.MaDotDieuTri);

            var phanGiuongs = _bangKeChiPhiRepository.GetPhanGiuongTinhTien(uow, dto.MaDotDieuTri);
            int soDongGiuong = 0;
            var chiTietGiuong = new List<object>();

            foreach (var phanGiuong in phanGiuongs)
            {
                DateTime ngayBatDau = phanGiuong.NgayBatDau.Date;
                DateTime ngayKetThuc = (phanGiuong.NgayKetThuc ?? phanGiuong.NgayRa ?? ngayTao).Date;
                int soNgay = BangKeChiPhiCalculator.TinhSoNgayGiuong(
                    ngayBatDau, phanGiuong.NgayKetThuc, phanGiuong.NgayRa, ngayTao);

                string tenKhoanMuc = $"Tiền giường {phanGiuong.TenGiuong} - {phanGiuong.TenPhong} ({phanGiuong.TenKhoa})";
                var chiTietDto = new AddChiTiettBangKeDto(
                    maBangKe,
                    tenKhoanMuc,
                    soNgay,
                    phanGiuong.GiaGiuong,
                    true,
                    maDichVu: null,
                    donViTinh: "ngày",
                    giaTranBHYT: null
                );

                _bangKeChiPhiRepository.AddChiTiet(uow, chiTietDto);
                soDongGiuong++;
                chiTietGiuong.Add(new
                {
                    phanGiuong.MaPhanGiuong,
                    phanGiuong.MaGiuong,
                    phanGiuong.TenGiuong,
                    phanGiuong.TenPhong,
                    phanGiuong.TenKhoa,
                    phanGiuong.GiaGiuong,
                    NgayBatDau = ngayBatDau,
                    NgayKetThuc = ngayKetThuc,
                    SoNgay = soNgay
                });
            }

            var (ngayCapNhat, tongTien) = _bangKeChiPhiRepository.CapNhatTongTien(uow, maBangKe);

            GhiNhatKy(uow, ngayTao, "Lập bảng kê chi phí", "BangKeChiPhi",
                $"Người dùng {LayTenDangNhap()} đã lập bảng kê chi phí #{maBangKe} cho đợt điều trị #{dto.MaDotDieuTri}",
                new
                {
                    MaBangKe = maBangKe,
                    dto.MaDotDieuTri,
                    SoDongGiuong = soDongGiuong,
                    TongTien = tongTien,
                    ChiTietGiuong = chiTietGiuong
                }, ngayCapNhat);

            uow.Commit();
        }

        public void AddChiTiet(AddChiTiettBangKeDto dto)
        {
            using UnitOfWork uow = new UnitOfWork();
            var bangKe = KiemTraBangKeChoPhepSuaChiTiet(uow, dto.MaBangKe);

            var dtoSuDung = dto;
            if (dto.MaDichVu.HasValue)
            {
                var dichVu = _bangKeChiPhiRepository.GetDichVu(uow, dto.MaDichVu.Value)
                    ?? throw new ArgumentException($"Dịch vụ #{dto.MaDichVu} không tồn tại hoặc đã bị xóa");

                dtoSuDung = new AddChiTiettBangKeDto(
                    dto.MaBangKe,
                    dichVu.TenDichVu ?? throw new ArgumentException("Tên dịch vụ không hợp lệ"),
                    dto.SoLuong,
                    dichVu.DonGia ?? 0,
                    dichVu.TrongPhamViBHYT ?? false,
                    dichVu.MaDichVu,
                    dichVu.DonViTinh,
                    dto.GiaTranBHYT
                );
            }

            var (ngayThem, maChiTiet) = _bangKeChiPhiRepository.AddChiTiet(uow, dtoSuDung);
            var (ngayCapNhat, tongTien) = _bangKeChiPhiRepository.CapNhatTongTien(uow, dto.MaBangKe);

            GhiNhatKy(uow, ngayThem, "Thêm chi tiết bảng kê", "ChiTietBangKeChiPhi",
                $"Người dùng {LayTenDangNhap()} đã thêm chi tiết bảng kê #{maChiTiet} vào bảng kê #{dto.MaBangKe}",
                new
                {
                    MaBangKe = dto.MaBangKe,
                    MaChiTiet = maChiTiet,
                    dtoSuDung.MaDichVu,
                    dtoSuDung.TenKhoanMuc,
                    dtoSuDung.SoLuong,
                    dtoSuDung.DonGia,
                    dtoSuDung.TrongPhamViBHYT,
                    dtoSuDung.GiaTranBHYT,
                    TongTien = tongTien,
                    MaDotDieuTri = bangKe.DotDieuTri?.MaDotDieuTri
                }, ngayCapNhat);

            uow.Commit();
        }

        public void UpdateChiTiet(int maBangKe, UpdateChiTietBangKeDto dto)
        {
            using UnitOfWork uow = new UnitOfWork();
            var bangKe = KiemTraBangKeChoPhepSuaChiTiet(uow, maBangKe);

            var (ngaySua, tenKhoanMuc, thanhTien) = _bangKeChiPhiRepository.UpdateChiTiet(uow, maBangKe, dto);
            var (ngayCapNhat, tongTien) = _bangKeChiPhiRepository.CapNhatTongTien(uow, maBangKe);

            GhiNhatKy(uow, ngaySua, "Sửa chi tiết bảng kê", "ChiTietBangKeChiPhi",
                $"Người dùng {LayTenDangNhap()} đã sửa chi tiết bảng kê #{dto.MaChiTiet} của bảng kê #{maBangKe}",
                new
                {
                    MaBangKe = maBangKe,
                    dto.MaChiTiet,
                    tenKhoanMuc,
                    dto.SoLuong,
                    dto.DonGia,
                    dto.TrongPhamViBHYT,
                    dto.GiaTranBHYT,
                    ThanhTien = thanhTien,
                    TongTien = tongTien,
                    MaDotDieuTri = bangKe.DotDieuTri?.MaDotDieuTri
                }, ngayCapNhat);

            uow.Commit();
        }

        public void DeleteChiTiet(DeleteChiTietBangKeDto dto)
        {
            using UnitOfWork uow = new UnitOfWork();
            var bangKe = KiemTraBangKeChoPhepSuaChiTiet(uow, dto.MaBangKe);

            var (ngayXoa, tenKhoanMuc, thanhTien) = _bangKeChiPhiRepository.DeleteChiTiet(uow, dto.MaBangKe, dto.MaChiTiet);
            var (ngayCapNhat, tongTien) = _bangKeChiPhiRepository.CapNhatTongTien(uow, dto.MaBangKe);

            GhiNhatKy(uow, ngayXoa, "Xóa chi tiết bảng kê", "ChiTietBangKeChiPhi",
                $"Người dùng {LayTenDangNhap()} đã xóa chi tiết bảng kê #{dto.MaChiTiet} của bảng kê #{dto.MaBangKe}",
                new
                {
                    dto.MaBangKe,
                    dto.MaChiTiet,
                    tenKhoanMuc,
                    ThanhTien = thanhTien,
                    TongTien = tongTien,
                    MaDotDieuTri = bangKe.DotDieuTri?.MaDotDieuTri
                }, ngayCapNhat);

            uow.Commit();
        }

        public void Chot(int maBangKe)
        {
            using UnitOfWork uow = new UnitOfWork();
            var bangKe = _bangKeChiPhiRepository.GetTrangThaiBangKe(uow, maBangKe)
                ?? throw new ArgumentException($"Bảng kê chi phí #{maBangKe} không tồn tại");

            if (bangKe.DaHuy == true)
            {
                throw new ArgumentException($"Bảng kê chi phí #{maBangKe} đã bị hủy");
            }
            if (bangKe.DaChot == true)
            {
                throw new ArgumentException($"Bảng kê chi phí #{maBangKe} đã được chốt");
            }

            int maDotDieuTri = bangKe.DotDieuTri?.MaDotDieuTri ?? 0;
            var info = _bangKeChiPhiRepository.GetDotDieuTriLapBangKeInfo(uow, maDotDieuTri);
            KiemTraDotKhongBiHuy(info, maDotDieuTri);

            var (ngayChot, tongTien) = _bangKeChiPhiRepository.Chot(uow, maBangKe);

            GhiNhatKy(uow, ngayChot, "Chốt bảng kê chi phí", "BangKeChiPhi",
                $"Người dùng {LayTenDangNhap()} đã chốt bảng kê chi phí #{maBangKe} với tổng tiền {tongTien:N0} đ",
                new
                {
                    MaBangKe = maBangKe,
                    MaDotDieuTri = maDotDieuTri,
                    TongTien = tongTien
                }, ngayChot);

            uow.Commit();
        }

        public void Delete(DeleteBangKeChiPhiDto dto)
        {
            using UnitOfWork uow = new UnitOfWork();
            var bangKe = _bangKeChiPhiRepository.GetTrangThaiBangKe(uow, dto.MaBangKe)
                ?? throw new ArgumentException($"Bảng kê chi phí #{dto.MaBangKe} không tồn tại");

            if (bangKe.DaHuy == true)
            {
                throw new ArgumentException($"Bảng kê chi phí #{dto.MaBangKe} đã bị hủy");
            }

            int maDotDieuTri = bangKe.DotDieuTri?.MaDotDieuTri ?? 0;
            int? maHoaDon = _bangKeChiPhiRepository.GetHoaDonHieuLuc(uow, maDotDieuTri);
            if (maHoaDon.HasValue)
            {
                throw new ArgumentException($"Không thể hủy bảng kê chi phí vì đã lập hóa đơn viện phí #{maHoaDon}");
            }

            var (ngayHuy, maDot, tongTien) = _bangKeChiPhiRepository.Huy(uow, dto.MaBangKe, dto.LyDoHuy);

            GhiNhatKy(uow, ngayHuy, "Huỷ bảng kê chi phí", "BangKeChiPhi",
                $"Người dùng {LayTenDangNhap()} đã huỷ bảng kê chi phí #{dto.MaBangKe}",
                new
                {
                    dto.MaBangKe,
                    MaDotDieuTri = maDot,
                    TongTien = tongTien,
                    dto.LyDoHuy
                }, ngayHuy);

            uow.Commit();
        }

        private BangKeChiPhiModel KiemTraBangKeChoPhepSuaChiTiet(UnitOfWork uow, int maBangKe)
        {
            var bangKe = _bangKeChiPhiRepository.GetTrangThaiBangKe(uow, maBangKe)
                ?? throw new ArgumentException($"Bảng kê chi phí #{maBangKe} không tồn tại");

            if (bangKe.DaHuy == true)
            {
                throw new ArgumentException($"Bảng kê chi phí #{maBangKe} đã bị hủy");
            }
            if (bangKe.DaChot == true)
            {
                throw new ArgumentException($"Bảng kê chi phí #{maBangKe} đã được chốt, không thể thêm/sửa/xóa chi tiết");
            }

            int maDotDieuTri = bangKe.DotDieuTri?.MaDotDieuTri ?? 0;
            var info = _bangKeChiPhiRepository.GetDotDieuTriLapBangKeInfo(uow, maDotDieuTri);
            KiemTraDotCoTheLapSua(uow, maDotDieuTri, info);

            return bangKe;
        }

        private void KiemTraDotCoTheLapSua(UnitOfWork uow, int maDotDieuTri, DotDieuTriLapBangKeInfo? info)
        {
            if (info is null || info.DotDaXoa || info.BenhNhanDaXoa)
            {
                throw new ArgumentException($"Đợt điều trị #{maDotDieuTri} không tồn tại hoặc bệnh nhân đã bị xóa");
            }
            if (info.PhieuNhapDaHuy)
            {
                throw new ArgumentException($"Đợt điều trị #{maDotDieuTri} đã bị đóng do phiếu nhập viện bị hủy");
            }

            if (info.TrangThai == "Đang điều trị")
            {
                return;
            }

            if (info.TrangThai == "Đã ra viện" && info.NgayRa.HasValue && info.NgayRa.Value.Date == DateTime.Today)
            {
                return;
            }

            throw new ArgumentException(
                $"Chỉ được lập/sửa bảng kê cho đợt đang điều trị hoặc đợt vừa ra viện trong ngày (đợt #{maDotDieuTri}: {info.TrangThai})");
        }

        private static void KiemTraDotKhongBiHuy(DotDieuTriLapBangKeInfo? info, int maDotDieuTri)
        {
            if (info is null || info.DotDaXoa || info.BenhNhanDaXoa)
            {
                throw new ArgumentException($"Đợt điều trị #{maDotDieuTri} không tồn tại hoặc bệnh nhân đã bị xóa");
            }
            if (info.PhieuNhapDaHuy)
            {
                throw new ArgumentException($"Đợt điều trị #{maDotDieuTri} đã bị đóng do phiếu nhập viện bị hủy");
            }
            if (info.TrangThai == "Đã đóng")
            {
                throw new ArgumentException($"Đợt điều trị #{maDotDieuTri} đã đóng");
            }
        }

        private void GhiNhatKy(UnitOfWork uow, DateTime thoiDiem, string hanhDong, string doiTuong, string moTa, object chiTiet, DateTime? thoiGianCapNhat = null)
        {
            string tacNhan = LoginSession.Current.MaNguoiDung == 0 ? "Hệ thống" : $"{LoginSession.Current.MaNguoiDung}";
            string tenDangNhap = LoginSession.Current.MaNguoiDung == 0 ? "Hệ thống" : LoginSession.Current.TenDangNhap;

            _nhatKyHoatDongRepository.Create(uow, new CreateNhatKyHoatDongDto
            {
                ThoiDiemXayRa = thoiDiem,
                HanhDong = hanhDong,
                TacNhan = tacNhan,
                DoiTuongBiTacDong = doiTuong,
                Metadata = JsonSerializer.Serialize(new
                {
                    MoTa = moTa,
                    ChiTiet = chiTiet,
                    ThoiGian = thoiGianCapNhat ?? thoiDiem
                }),
                DiaChiIp = NetworkHelper.GetLocalIp()
            });
        }

        private static string LayTenDangNhap()
        {
            return LoginSession.Current.MaNguoiDung == 0 ? "Hệ thống" : LoginSession.Current.TenDangNhap;
        }
    }
}
