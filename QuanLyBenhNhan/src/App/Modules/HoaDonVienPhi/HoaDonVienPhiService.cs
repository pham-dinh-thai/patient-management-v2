using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Common;
using QuanLyBenhNhan.src.App.Modules.BangKeChiPhi;
using QuanLyBenhNhan.src.App.Modules.HoaDonVienPhi.Dtos;
using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong;
using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace QuanLyBenhNhan.src.App.Modules.HoaDonVienPhi
{
    internal class HoaDonVienPhiService
    {
        private readonly HoaDonVienPhiRepository _hoaDonVienPhiRepository;
        private readonly BangKeChiPhiRepository _bangKeChiPhiRepository;
        private readonly NhatKyHoatDongRepository _nhatKyHoatDongRepository;

        public HoaDonVienPhiService(
            HoaDonVienPhiRepository hoaDonVienPhiRepository,
            BangKeChiPhiRepository bangKeChiPhiRepository,
            NhatKyHoatDongRepository nhatKyHoatDongRepository)
        {
            _hoaDonVienPhiRepository = hoaDonVienPhiRepository;
            _bangKeChiPhiRepository = bangKeChiPhiRepository;
            _nhatKyHoatDongRepository = nhatKyHoatDongRepository;
        }

        public List<HoaDonVienPhiModel> GetAll(
            int? maDotDieuTri = null,
            DateTime? from = null,
            DateTime? to = null,
            string? trangThai = null)
        {
            if (from.HasValue && to.HasValue && from.Value.Date > to.Value.Date)
            {
                throw new ArgumentException("Từ ngày không được lớn hơn đến ngày");
            }

            using UnitOfWork uow = new UnitOfWork();
            return _hoaDonVienPhiRepository.GetAll(uow, maDotDieuTri, from, to, trangThai);
        }

        public HoaDonVienPhiModel? GetById(int maHoaDon)
        {
            using UnitOfWork uow = new UnitOfWork();
            var hoaDon = _hoaDonVienPhiRepository.GetById(uow, maHoaDon);
            if (hoaDon is null)
            {
                return null;
            }

            if (hoaDon.MaBangKe.HasValue)
            {
                hoaDon.ChiTiets = _bangKeChiPhiRepository.GetChiTietList(uow, hoaDon.MaBangKe.Value);
            }

            int maDotDieuTri = hoaDon.DotDieuTri?.MaDotDieuTri ?? 0;
            var loai = _hoaDonVienPhiRepository.GetLoaiDoiTuongThanhToanByDot(uow, maDotDieuTri);
            if (loai is not null)
            {
                hoaDon.TyLeHuong = loai.TyLeHuong;
                hoaDon.TenLoaiDoiTuongThanhToan = loai.TenLoai;
                hoaDon.LaBHYT = loai.LaBHYT;
            }

            return hoaDon;
        }

        public List<BangKeChiPhiModel> GetBangKeChoLapHoaDon()
        {
            using UnitOfWork uow = new UnitOfWork();
            return _hoaDonVienPhiRepository.GetBangKeChoLapHoaDon(uow);
        }

        public HoaDonVienPhiModel XemTruocHoaDon(int maBangKe)
        {
            using UnitOfWork uow = new UnitOfWork();
            return ChuanBiLapHoaDon(uow, maBangKe);
        }

        public void Create(CreateHoaDonVienPhiDto dto)
        {
            using UnitOfWork uow = new UnitOfWork();

            var hoaDon = ChuanBiLapHoaDon(uow, dto.MaBangKe);
            bool daThanhToan = hoaDon.ConNo == 0;
            string trangThai = daThanhToan ? "DaThanhToan" : "ChuaThanhToan";
            int maDotDieuTri = hoaDon.DotDieuTri?.MaDotDieuTri ?? 0;

            var (maHoaDon, ngayTao) = _hoaDonVienPhiRepository.Create(
                uow,
                maDotDieuTri,
                dto.MaBangKe,
                hoaDon.TongChiPhi,
                hoaDon.TienBHYTTra,
                hoaDon.BenhNhanTra,
                hoaDon.DaTamUng,
                hoaDon.ConNo,
                trangThai,
                daThanhToan
            );

            GhiNhatKy(uow, ngayTao, "Lập hóa đơn viện phí", "HoaDonVienPhi",
                $"Người dùng {LayTenDangNhap()} đã lập hóa đơn viện phí #{maHoaDon} cho đợt điều trị #{maDotDieuTri}",
                new
                {
                    MaHoaDon = maHoaDon,
                    MaDotDieuTri = maDotDieuTri,
                    dto.MaBangKe,
                    hoaDon.TongChiPhi,
                    hoaDon.TienBHYTTra,
                    hoaDon.BenhNhanTra,
                    hoaDon.DaTamUng,
                    hoaDon.ConNo,
                    hoaDon.TyLeHuong,
                    TrangThai = trangThai,
                    DaThanhToan = daThanhToan
                });

            uow.Commit();
        }

        public void ThanhToan(ThanhToanHoaDonDto dto)
        {
            using UnitOfWork uow = new UnitOfWork();

            var hoaDon = _hoaDonVienPhiRepository.GetById(uow, dto.MaHoaDon)
                ?? throw new ArgumentException($"Hóa đơn viện phí #{dto.MaHoaDon} không tồn tại");

            if (hoaDon.DaHuy)
            {
                throw new ArgumentException($"Hóa đơn viện phí #{dto.MaHoaDon} đã bị hủy");
            }
            if (hoaDon.DaThanhToan || hoaDon.ConNo <= 0)
            {
                throw new ArgumentException($"Hóa đơn viện phí #{dto.MaHoaDon} đã thanh toán đủ, không còn công nợ");
            }
            if (dto.SoTien > hoaDon.ConNo)
            {
                throw new ArgumentException(
                    $"Số tiền thanh toán ({dto.SoTien:N0} đ) không được vượt quá số còn nợ ({hoaDon.ConNo:N0} đ)");
            }

            var (conNoMoi, trangThaiMoi, daThanhToanMoi) =
                HoaDonVienPhiCalculator.TinhThanhToanMotPhan(hoaDon.ConNo, dto.SoTien);

            var (ngaySua, conNoDb, soTienDaThanhToanDb, trangThaiDb, _) = _hoaDonVienPhiRepository.ThanhToan(
                uow, dto.MaHoaDon, dto.SoTien, trangThaiMoi, daThanhToanMoi);

            int maDotDieuTri = hoaDon.DotDieuTri?.MaDotDieuTri ?? 0;
            GhiNhatKy(uow, ngaySua, "Thanh toán hóa đơn viện phí", "HoaDonVienPhi",
                $"Người dùng {LayTenDangNhap()} đã thanh toán {dto.SoTien:N0} đ cho hóa đơn viện phí #{dto.MaHoaDon}",
                new
                {
                    dto.MaHoaDon,
                    MaDotDieuTri = maDotDieuTri,
                    dto.SoTien,
                    dto.HinhThuc,
                    ConNo = conNoDb,
                    SoTienDaThanhToan = soTienDaThanhToanDb,
                    TrangThai = trangThaiDb,
                    DaThanhToan = daThanhToanMoi
                });

            uow.Commit();
        }

        public void Delete(DeleteHoaDonVienPhiDto dto)
        {
            using UnitOfWork uow = new UnitOfWork();

            var hoaDon = _hoaDonVienPhiRepository.GetById(uow, dto.MaHoaDon)
                ?? throw new ArgumentException($"Hóa đơn viện phí #{dto.MaHoaDon} không tồn tại");

            if (hoaDon.DaHuy)
            {
                throw new ArgumentException($"Hóa đơn viện phí #{dto.MaHoaDon} đã bị hủy");
            }
            if (hoaDon.SoTienDaThanhToan > 0)
            {
                throw new ArgumentException($"Không thể hủy hóa đơn viện phí #{dto.MaHoaDon} vì đã thu tiền");
            }

            var (ngayHuy, maDotDieuTri) = _hoaDonVienPhiRepository.Huy(uow, dto.MaHoaDon, dto.LyDoHuy);

            GhiNhatKy(uow, ngayHuy, "Huỷ hóa đơn viện phí", "HoaDonVienPhi",
                $"Người dùng {LayTenDangNhap()} đã huỷ hóa đơn viện phí #{dto.MaHoaDon}",
                new
                {
                    dto.MaHoaDon,
                    MaDotDieuTri = maDotDieuTri,
                    dto.LyDoHuy
                }, ngayHuy);

            uow.Commit();
        }

        private HoaDonVienPhiModel ChuanBiLapHoaDon(UnitOfWork uow, int maBangKe)
        {
            var bangKe = _bangKeChiPhiRepository.GetById(uow, maBangKe)
                ?? throw new ArgumentException($"Bảng kê chi phí #{maBangKe} không tồn tại");

            if (bangKe.DaHuy == true)
            {
                throw new ArgumentException($"Bảng kê chi phí #{maBangKe} đã bị hủy");
            }
            if (bangKe.DaChot != true)
            {
                throw new ArgumentException($"Bảng kê chi phí #{maBangKe} chưa được chốt, không thể lập hóa đơn");
            }

            int maDotDieuTri = bangKe.DotDieuTri?.MaDotDieuTri ?? 0;
            var info = _bangKeChiPhiRepository.GetDotDieuTriLapBangKeInfo(uow, maDotDieuTri);
            if (info is null || info.DotDaXoa || info.BenhNhanDaXoa)
            {
                throw new ArgumentException($"Đợt điều trị #{maDotDieuTri} không tồn tại hoặc bệnh nhân đã bị xóa");
            }
            if (info.PhieuNhapDaHuy || info.TrangThai == "Đã đóng")
            {
                throw new ArgumentException($"Đợt điều trị #{maDotDieuTri} đã bị đóng hoặc phiếu nhập viện đã bị hủy");
            }
            if (info.MaHoaDonHieuLuc.HasValue)
            {
                throw new ArgumentException($"Đợt điều trị #{maDotDieuTri} đã có hóa đơn viện phí #{info.MaHoaDonHieuLuc} chưa hủy");
            }

            var loaiDoiTuong = _hoaDonVienPhiRepository.GetLoaiDoiTuongThanhToanByDot(uow, maDotDieuTri)
                ?? throw new ArgumentException($"Không tìm thấy loại đối tượng thanh toán của đợt điều trị #{maDotDieuTri}");

            decimal tyLeHuong = Math.Clamp(loaiDoiTuong.TyLeHuong, 0m, 1m);
            var (tongChiPhi, chiPhiTrongPhamViBHYT) =
                HoaDonVienPhiCalculator.TinhTongChiPhi(bangKe.ChiTiets);
            decimal tienBHYTTra = HoaDonVienPhiCalculator.TinhTienBHYT(
                chiPhiTrongPhamViBHYT, tyLeHuong, tongChiPhi);
            decimal daTamUng = _hoaDonVienPhiRepository.GetTongTamUng(uow, maDotDieuTri);
            var (benhNhanTra, conNo, _, _) =
                HoaDonVienPhiCalculator.TinhNghiaVuThanhToan(tongChiPhi, tienBHYTTra, daTamUng);

            return new HoaDonVienPhiModel
            {
                DotDieuTri = bangKe.DotDieuTri,
                MaBangKe = maBangKe,
                BangKe = bangKe,
                ChiTiets = bangKe.ChiTiets,
                TongChiPhi = tongChiPhi,
                TienBHYTTra = tienBHYTTra,
                BenhNhanTra = benhNhanTra,
                DaTamUng = daTamUng,
                ConNo = conNo,
                TyLeHuong = tyLeHuong,
                TenLoaiDoiTuongThanhToan = loaiDoiTuong.TenLoai,
                LaBHYT = loaiDoiTuong.LaBHYT,
                TrangThai = conNo == 0 ? "DaThanhToan" : "ChuaThanhToan"
            };
        }

        private void GhiNhatKy(UnitOfWork uow, DateTime thoiDiem, string hanhDong, string doiTuong, string moTa, object chiTiet, DateTime? thoiGianCapNhat = null)
        {
            string tacNhan = LoginSession.Current.MaNguoiDung == 0 ? "Hệ thống" : $"{LoginSession.Current.MaNguoiDung}";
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
