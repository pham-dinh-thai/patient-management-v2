using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Modules.BangKeChiPhi;
using QuanLyBenhNhan.src.App.Modules.BaoCaoThongKe;
using QuanLyBenhNhan.src.App.Modules.HoaDonVienPhi;
using QuanLyBenhNhan.src.App.Modules.PhieuNhapVien;
using QuanLyBenhNhan.src.App.Modules.PhieuThuTamUng;
using QuanLyBenhNhan.src.App.Modules.PhieuXuatVien;
using System;
using System.Collections.Generic;
using System.Linq;

namespace QuanLyBenhNhan.Winforms.Reports
{
    internal static class ReportDataBuilder
    {
        public static ReportData Build(ReportRequest request, ReportDefinition definition)
        {
            if (request is null)
            {
                throw new ArgumentException("Thông tin báo cáo không hợp lệ");
            }

            ReportData data = new ReportData
            {
                MaBaoCao = definition.MaBaoCao,
                TieuDe = definition.TenBaoCao.ToUpperInvariant(),
                NgayIn = DateTime.Now,
                NguoiLap = LoginSession.Current.HoTenNguoiDung ?? ""
            };

            switch (definition.MaBaoCao)
            {
                case ReportCatalog.PhieuNhapVien:
                    BuildPhieuNhapVien(data, request);
                    break;
                case ReportCatalog.PhieuXuatVien:
                    BuildPhieuXuatVien(data, request);
                    break;
                case ReportCatalog.PhieuThuTamUng:
                    BuildPhieuThuTamUng(data, request);
                    break;
                case ReportCatalog.BangKeChiPhi:
                    BuildBangKeChiPhi(data, request);
                    break;
                case ReportCatalog.HoaDonVienPhi:
                    BuildHoaDonVienPhi(data, request);
                    break;
                case ReportCatalog.BaoCaoNhapVien:
                    BuildBaoCaoNhapVien(data, request);
                    break;
                case ReportCatalog.BaoCaoXuatVien:
                    BuildBaoCaoXuatVien(data, request);
                    break;
                case ReportCatalog.BaoCaoThuVienPhi:
                    BuildBaoCaoThuVienPhi(data, request);
                    break;
                case ReportCatalog.BaoCaoCongSuatGiuong:
                    BuildBaoCaoCongSuatGiuong(data, request);
                    break;
                default:
                    throw new ArgumentException($"Mẫu báo cáo '{definition.MaBaoCao}' không được hỗ trợ");
            }

            return data;
        }

        private static void BuildPhieuNhapVien(ReportData data, ReportRequest request)
        {
            int maChungTu = RequireMaChungTu(request, "phiếu nhập viện");
            var model = PhieuNhapVienFactory.CreateController().GetById(maChungTu)
                ?? throw new ArgumentException($"Không tìm thấy phiếu nhập viện #{maChungTu}");

            var bn = model.BenhNhan;
            var loai = model.LoaiDoiTuongThanhToan;

            data.ThongTinLoc = $"Mã phiếu nhập viện: #{model.MaPhieuNhapVien}";
            data.TieuDe = "PHIẾU NHẬP VIỆN";
            AddInfo(data, "Mã phiếu nhập viện", $"#{model.MaPhieuNhapVien}");
            AddInfo(data, "Bệnh nhân", bn?.HoTen ?? "");
            AddInfo(data, "Ngày sinh", ReportFormat.Ngay(bn?.NgaySinh));
            AddInfo(data, "Giới tính", bn?.GioiTinh ?? "");
            AddInfo(data, "CCCD", bn?.SoCCCD ?? "");
            AddInfo(data, "BHYT", bn?.SoBHYT ?? "");
            AddInfo(data, "Địa chỉ", bn?.DiaChi ?? "");
            AddInfo(data, "Điện thoại", bn?.SoDienThoai ?? "");
            AddInfo(data, "Đối tượng thanh toán",
                loai is null
                    ? ""
                    : $"{loai.TenLoai} (tỷ lệ hưởng {loai.TyLeHuong:0.##}%)");
            AddInfo(data, "Bác sĩ", model.BacSi?.HoTenNguoiDung ?? "");
            AddInfo(data, "Ngày nhập viện", ReportFormat.NgayGio(model.NgayNhapVien));
            string diaDiem = string.Join(" - ", new[] { model.TenKhoa, model.TenPhong, model.TenGiuong }
                .Where(x => !string.IsNullOrWhiteSpace(x)));
            if (!string.IsNullOrWhiteSpace(diaDiem))
            {
                AddInfo(data, "Khoa / Phòng / Giường", diaDiem);
            }
            AddInfo(data, "Lý do nhập viện", model.LyDoNhapVien ?? "");
            AddInfo(data, "Chẩn đoán sơ bộ", model.ChanDoanSoBo ?? "");
            AddInfo(data, "Ghi chú", string.IsNullOrWhiteSpace(model.GhiChu) ? "(không có)" : model.GhiChu);
            AddInfo(data, "Trạng thái", model.DaHuy == true
                ? $"Đã hủy lúc {ReportFormat.NgayGio(model.DaHuyVaoThoiDiem)} - Lý do: {model.LyDoHuy}"
                : "Còn hiệu lực");
            data.GhiChu.Add("Phiếu nhập viện được in từ hệ thống quản lý bệnh nhân.");
        }

        private static void BuildPhieuXuatVien(ReportData data, ReportRequest request)
        {
            int maChungTu = RequireMaChungTu(request, "phiếu xuất viện");
            var model = PhieuXuatVienFactory.CreateController().GetById(maChungTu)
                ?? throw new ArgumentException($"Không tìm thấy phiếu xuất viện #{maChungTu}");

            var bn = model.DotDieuTri?.BenhNhan;
            data.ThongTinLoc = $"Mã phiếu xuất viện: #{model.MaPhieuXuatVien}";
            data.TieuDe = "PHIẾU XUẤT VIỆN";
            AddInfo(data, "Mã phiếu xuất viện", $"#{model.MaPhieuXuatVien}");
            AddInfo(data, "Mã đợt điều trị", $"#{model.DotDieuTri?.MaDotDieuTri}");
            AddInfo(data, "Mã phiếu nhập viện", $"#{model.DotDieuTri?.MaPhieuNhap}");
            AddInfo(data, "Bệnh nhân", bn?.HoTen ?? "");
            AddInfo(data, "CCCD", bn?.SoCCCD ?? "");
            AddInfo(data, "Ngày vào viện", ReportFormat.NgayGio(model.DotDieuTri?.NgayVao));
            AddInfo(data, "Bác sĩ", model.BacSi?.HoTenNguoiDung ?? "");
            AddInfo(data, "Ngày xuất viện", ReportFormat.NgayGio(model.NgayXuatVien));
            AddInfo(data, "Chẩn đoán ra viện", model.ChanDoanRaVien ?? "");
            AddInfo(data, "Tình trạng ra viện", model.TinhTrangRaVien ?? "");
            AddInfo(data, "Hình thức ra viện", model.HinhThucRaVien ?? "");
            AddInfo(data, "Lời dặn", string.IsNullOrWhiteSpace(model.LoiDan) ? "(không có)" : model.LoiDan);
            AddInfo(data, "Trạng thái", model.DaHuy == true
                ? $"Đã hủy lúc {ReportFormat.NgayGio(model.DaHuyVaoThoiDiem)} - Lý do: {model.LyDoHuy}"
                : "Còn hiệu lực");
            data.GhiChu.Add("Phiếu xuất viện được in từ hệ thống quản lý bệnh nhân.");
        }

        private static void BuildPhieuThuTamUng(ReportData data, ReportRequest request)
        {
            int maChungTu = RequireMaChungTu(request, "phiếu thu tạm ứng");
            var model = PhieuThuTamUngFactory.CreateController().GetById(maChungTu)
                ?? throw new ArgumentException($"Không tìm thấy phiếu thu tạm ứng #{maChungTu}");

            var bn = model.DotDieuTri?.BenhNhan;
            data.ThongTinLoc = $"Mã phiếu thu: #{model.MaPhieuThu}";
            data.TieuDe = "PHIẾU THU TẠM ỨNG";
            AddInfo(data, "Mã phiếu thu", $"#{model.MaPhieuThu}");
            AddInfo(data, "Mã đợt điều trị", $"#{model.DotDieuTri?.MaDotDieuTri}");
            AddInfo(data, "Mã phiếu nhập viện", $"#{model.DotDieuTri?.MaPhieuNhap}");
            AddInfo(data, "Bệnh nhân", bn?.HoTen ?? "");
            AddInfo(data, "CCCD", bn?.SoCCCD ?? "");
            AddInfo(data, "Ngày vào viện", ReportFormat.NgayGio(model.DotDieuTri?.NgayVao));
            AddInfo(data, "Số tiền tạm ứng", ReportFormat.Tien(model.SoTien));
            AddInfo(data, "Số tiền bằng chữ", ReportFormat.TienBangChu(model.SoTien ?? 0));
            AddInfo(data, "Hình thức thanh toán", model.HinhThucThanhToan ?? "");
            AddInfo(data, "Ngày thu", ReportFormat.NgayGio(model.NgayThu));
            AddInfo(data, "Người thu", model.NguoiThu?.HoTenNguoiDung ?? "");
            AddInfo(data, "Ghi chú", string.IsNullOrWhiteSpace(model.GhiChu) ? "(không có)" : model.GhiChu);
            AddInfo(data, "Trạng thái", model.DaHuy
                ? $"Đã hủy lúc {ReportFormat.NgayGio(model.DaHuyVaoThoiDiem)} - Lý do: {model.LyDoHuy}"
                : "Còn hiệu lực");
            data.GhiChu.Add("Phiếu thu tạm ứng được lập thành 02 liên: 01 liên lưu, 01 liên giao bệnh nhân.");
            data.GhiChu.Add("Số tiền tạm ứng được trừ vào chi phí điều trị khi thanh toán hóa đơn viện phí.");
        }

        private static void BuildBangKeChiPhi(ReportData data, ReportRequest request)
        {
            int maChungTu = RequireMaChungTu(request, "bảng kê chi phí");
            var model = BangKeChiPhiFactory.CreateController().GetById(maChungTu)
                ?? throw new ArgumentException($"Không tìm thấy bảng kê chi phí #{maChungTu}");

            var dot = model.DotDieuTri;
            var bn = dot?.BenhNhan;
            data.ThongTinLoc = $"Mã bảng kê: #{model.MaBangKe}";
            data.TieuDe = "BẢNG KÊ CHI PHÍ ĐIỀU TRỊ";
            AddInfo(data, "Mã bảng kê", $"#{model.MaBangKe}");
            AddInfo(data, "Mã đợt điều trị", $"#{dot?.MaDotDieuTri}");
            AddInfo(data, "Mã phiếu nhập viện", $"#{dot?.MaPhieuNhap}");
            AddInfo(data, "Bệnh nhân", bn?.HoTen ?? "");
            AddInfo(data, "CCCD", bn?.SoCCCD ?? "");
            AddInfo(data, "Ngày vào viện", ReportFormat.NgayGio(dot?.NgayVao));
            AddInfo(data, "Ngày ra viện", ReportFormat.NgayGio(dot?.NgayRa));
            AddInfo(data, "Trạng thái đợt điều trị", dot?.TrangThai ?? "");
            AddInfo(data, "Ngày lập", ReportFormat.NgayGio(model.NgayLap));
            AddInfo(data, "Trạng thái bảng kê", model.DaHuy == true
                ? $"Đã hủy lúc {ReportFormat.NgayGio(model.DaHuyVaoThoiDiem)} - Lý do: {model.LyDoHuy}"
                : (model.DaChot == true
                    ? $"Đã chốt lúc {ReportFormat.NgayGio(model.DaChotVaoThoiDiem)}"
                    : "Chưa chốt"));

            ReportTable table = new ReportTable
            {
                Cot = { "STT", "Khoản mục", "ĐVT", "SL", "Đơn giá", "Thành tiền", "BHYT" },
                CanPhai = new[] { false, false, false, true, true, true, false },
                DoRong = new[] { 0.6f, 3.2f, 0.9f, 0.7f, 1.2f, 1.4f, 0.8f }
            };

            decimal tongTheoChiTiet = 0;
            int stt = 0;
            foreach (var ct in model.ChiTiets)
            {
                stt++;
                decimal thanhTien = ct.ThanhTien ?? ((ct.SoLuong ?? 0) * (ct.DonGia ?? 0));
                tongTheoChiTiet += thanhTien;
                table.Dong.Add(new[]
                {
                    stt.ToString(),
                    ct.TenKhoanMuc ?? "",
                    ct.DonViTinh ?? "",
                    ReportFormat.So(ct.SoLuong),
                    ReportFormat.So(ct.DonGia),
                    ReportFormat.So(thanhTien),
                    ct.TrongPhamViBHYT == true ? "Có" : "Không"
                });
            }

            decimal tongTien = model.TongTien ?? tongTheoChiTiet;
            table.DongTong = new[]
            {
                "", "TỔNG CỘNG", "", "", "", ReportFormat.So(tongTien), ""
            };
            data.Bang.Add(table);
            data.GhiChu.Add($"Số tiền bằng chữ: {ReportFormat.TienBangChu(tongTien)}.");
            data.GhiChu.Add("Cột BHYT cho biết khoản mục có thuộc phạm vi thanh toán của BHYT hay không.");
        }

        private static void BuildHoaDonVienPhi(ReportData data, ReportRequest request)
        {
            int maChungTu = RequireMaChungTu(request, "hóa đơn viện phí");
            var model = HoaDonVienPhiFactory.CreateController().GetById(maChungTu)
                ?? throw new ArgumentException($"Không tìm thấy hóa đơn viện phí #{maChungTu}");

            var dot = model.DotDieuTri;
            var bn = dot?.BenhNhan;
            data.ThongTinLoc = $"Mã hóa đơn: #{model.MaHoaDon}";
            data.TieuDe = "HÓA ĐƠN VIỆN PHÍ";
            AddInfo(data, "Mã hóa đơn", $"#{model.MaHoaDon}");
            AddInfo(data, "Mã bảng kê", $"#{model.MaBangKe}");
            AddInfo(data, "Mã đợt điều trị", $"#{dot?.MaDotDieuTri}");
            AddInfo(data, "Bệnh nhân", bn?.HoTen ?? "");
            AddInfo(data, "CCCD", bn?.SoCCCD ?? "");
            string doiTuong = string.IsNullOrWhiteSpace(model.TenLoaiDoiTuongThanhToan)
                ? ""
                : $"{model.TenLoaiDoiTuongThanhToan} (tỷ lệ hưởng {model.TyLeHuong ?? 0:0.##}%)";
            AddInfo(data, "Đối tượng thanh toán", doiTuong);
            AddInfo(data, "Ngày lập", ReportFormat.NgayGio(model.NgayTao));
            string trangThai = model.DaHuy
                ? $"Đã hủy lúc {ReportFormat.NgayGio(model.DaHuyVaoThoiDiem)} - Lý do: {model.LyDoHuy}"
                : model.TrangThaiHienThi;
            AddInfo(data, "Trạng thái", trangThai);

            ReportTable chiTiet = new ReportTable
            {
                TieuDe = "Chi tiết chi phí",
                Cot = { "STT", "Khoản mục", "ĐVT", "SL", "Đơn giá", "Thành tiền" },
                CanPhai = new[] { false, false, false, true, true, true },
                DoRong = new[] { 0.6f, 3.4f, 0.9f, 0.7f, 1.2f, 1.4f }
            };

            decimal tongTheoChiTiet = 0;
            int stt = 0;
            foreach (var ct in model.ChiTiets)
            {
                stt++;
                decimal thanhTien = ct.ThanhTien ?? ((ct.SoLuong ?? 0) * (ct.DonGia ?? 0));
                tongTheoChiTiet += thanhTien;
                chiTiet.Dong.Add(new[]
                {
                    stt.ToString(),
                    ct.TenKhoanMuc ?? "",
                    ct.DonViTinh ?? "",
                    ReportFormat.So(ct.SoLuong),
                    ReportFormat.So(ct.DonGia),
                    ReportFormat.So(thanhTien)
                });
            }
            chiTiet.DongTong = new[]
            {
                "", "TỔNG CHI PHÍ", "", "", "", ReportFormat.So(model.TongChiPhi)
            };
            data.Bang.Add(chiTiet);

            ReportTable tongHop = new ReportTable
            {
                TieuDe = "Tổng hợp thanh toán",
                Cot = { "Nội dung", "Số tiền" },
                CanPhai = new[] { false, true },
                DoRong = new[] { 3f, 1.4f }
            };
            tongHop.Dong.Add(new[] { "Tổng chi phí", ReportFormat.Tien(model.TongChiPhi) });
            tongHop.Dong.Add(new[] { "BHYT thanh toán", ReportFormat.Tien(model.TienBHYTTra) });
            tongHop.Dong.Add(new[] { "Bệnh nhân phải trả", ReportFormat.Tien(model.BenhNhanTra) });
            tongHop.Dong.Add(new[] { "Đã tạm ứng", ReportFormat.Tien(model.DaTamUng) });
            tongHop.Dong.Add(new[] { "Còn nợ", ReportFormat.Tien(model.ConNo) });
            tongHop.Dong.Add(new[] { "Đã thanh toán", ReportFormat.Tien(model.SoTienDaThanhToan) });
            if (model.NgayThanhToan.HasValue)
            {
                tongHop.Dong.Add(new[] { "Ngày thanh toán", ReportFormat.NgayGio(model.NgayThanhToan) });
            }
            data.Bang.Add(tongHop);

            if (Math.Abs(tongTheoChiTiet - model.TongChiPhi) > 0.01m)
            {
                data.GhiChu.Add($"Ghi chú: tổng chi tiết ({ReportFormat.Tien(tongTheoChiTiet)}) lệch so với tổng hóa đơn ({ReportFormat.Tien(model.TongChiPhi)}).");
            }
            data.GhiChu.Add($"Số tiền bệnh nhân phải trả bằng chữ: {ReportFormat.TienBangChu(model.BenhNhanTra)}.");
            data.GhiChu.Add($"Số tiền còn nợ bằng chữ: {ReportFormat.TienBangChu(model.ConNo)}.");
        }

        private static void BuildBaoCaoNhapVien(ReportData data, ReportRequest request)
        {
            var (from, to) = ResolveDateRange(request);
            int? maKhoa = request.MaKhoa is > 0 ? request.MaKhoa : null;
            var filter = new BaoCaoKhoaFilterDto(from, to, maKhoa);
            var items = BaoCaoThongKeFactory.CreateController().GetBaoCaoNhapVien(filter);

            data.TieuDe = "BÁO CÁO THỐNG KÊ NHẬP VIỆN";
            AddDateFilterInfo(data, request, from, to, maKhoa);

            ReportTable table = new ReportTable
            {
                Cot = { "STT", "Khoa", "Số lượt nhập viện", "Số bệnh nhân" },
                CanPhai = new[] { false, false, true, true },
                DoRong = new[] { 0.6f, 3f, 1.5f, 1.5f }
            };

            int stt = 0;
            int tongLuot = 0;
            int tongBenhNhan = 0;
            foreach (var item in items)
            {
                stt++;
                tongLuot += item.SoLuotNhapVien;
                tongBenhNhan += item.SoBenhNhan;
                table.Dong.Add(new[]
                {
                    stt.ToString(),
                    item.TenKhoa,
                    ReportFormat.So(item.SoLuotNhapVien),
                    ReportFormat.So(item.SoBenhNhan)
                });
            }
            table.DongTong = new[] { "", "TỔNG CỘNG", ReportFormat.So(tongLuot), ReportFormat.So(tongBenhNhan) };
            data.Bang.Add(table);
            data.GhiChu.Add("Số liệu chỉ tính các phiếu nhập viện chưa hủy, đợt điều trị và bệnh nhân chưa xóa.");
        }

        private static void BuildBaoCaoXuatVien(ReportData data, ReportRequest request)
        {
            var (from, to) = ResolveDateRange(request);
            int? maKhoa = request.MaKhoa is > 0 ? request.MaKhoa : null;
            var filter = new BaoCaoKhoaFilterDto(from, to, maKhoa);
            var items = BaoCaoThongKeFactory.CreateController().GetBaoCaoXuatVien(filter);

            data.TieuDe = "BÁO CÁO THỐNG KÊ XUẤT VIỆN";
            AddDateFilterInfo(data, request, from, to, maKhoa);

            ReportTable table = new ReportTable
            {
                Cot = { "STT", "Khoa", "Tháng/Năm", "Số lượt xuất viện" },
                CanPhai = new[] { false, false, false, true },
                DoRong = new[] { 0.6f, 3f, 1.2f, 1.6f }
            };

            int stt = 0;
            int tongLuot = 0;
            foreach (var item in items)
            {
                stt++;
                tongLuot += item.SoLuotXuatVien;
                table.Dong.Add(new[]
                {
                    stt.ToString(),
                    item.TenKhoa,
                    item.ThoiGian,
                    ReportFormat.So(item.SoLuotXuatVien)
                });
            }
            table.DongTong = new[] { "", "TỔNG CỘNG", "", ReportFormat.So(tongLuot) };
            data.Bang.Add(table);
            data.GhiChu.Add("Số liệu chỉ tính các phiếu xuất viện chưa hủy, đợt điều trị và bệnh nhân chưa xóa.");
        }

        private static void BuildBaoCaoThuVienPhi(ReportData data, ReportRequest request)
        {
            var (from, to) = ResolveDateRange(request);
            var filter = new BaoCaoThoiGianFilterDto(from, to);
            var items = BaoCaoThongKeFactory.CreateController().GetBaoCaoThuVienPhi(filter);

            data.TieuDe = "BÁO CÁO THỐNG KÊ THU VIỆN PHÍ";
            AddDateFilterInfo(data, request, from, to, null);

            ReportTable table = new ReportTable
            {
                Cot =
                {
                    "STT", "Tháng/Năm", "Số hóa đơn", "Tổng chi phí", "BHYT trả",
                    "Bệnh nhân trả", "Đã tạm ứng", "Đã thanh toán", "Còn nợ"
                },
                CanPhai = new[] { false, false, true, true, true, true, true, true, true },
                DoRong = new[] { 0.5f, 1f, 0.8f, 1.15f, 1.15f, 1.15f, 1.15f, 1.15f, 1.15f }
            };

            int stt = 0;
            int tongHoaDon = 0;
            decimal tongChiPhi = 0, tongBHYT = 0, tongBenhNhan = 0, tongTamUng = 0, tongDaThanhToan = 0, tongConNo = 0;
            foreach (var item in items)
            {
                stt++;
                tongHoaDon += item.SoHoaDon;
                tongChiPhi += item.TongChiPhi;
                tongBHYT += item.TienBHYTTra;
                tongBenhNhan += item.BenhNhanTra;
                tongTamUng += item.DaTamUng;
                tongDaThanhToan += item.SoTienDaThanhToan;
                tongConNo += item.ConNo;
                table.Dong.Add(new[]
                {
                    stt.ToString(),
                    item.ThoiGian,
                    ReportFormat.So(item.SoHoaDon),
                    ReportFormat.So(item.TongChiPhi),
                    ReportFormat.So(item.TienBHYTTra),
                    ReportFormat.So(item.BenhNhanTra),
                    ReportFormat.So(item.DaTamUng),
                    ReportFormat.So(item.SoTienDaThanhToan),
                    ReportFormat.So(item.ConNo)
                });
            }
            table.DongTong = new[]
            {
                "", "TỔNG CỘNG",
                ReportFormat.So(tongHoaDon),
                ReportFormat.So(tongChiPhi),
                ReportFormat.So(tongBHYT),
                ReportFormat.So(tongBenhNhan),
                ReportFormat.So(tongTamUng),
                ReportFormat.So(tongDaThanhToan),
                ReportFormat.So(tongConNo)
            };
            data.Bang.Add(table);
            data.GhiChu.Add("Số liệu chỉ tính các hóa đơn viện phí chưa hủy theo ngày lập hóa đơn.");
        }

        private static void BuildBaoCaoCongSuatGiuong(ReportData data, ReportRequest request)
        {
            var (from, to) = ResolveDateRange(request);
            int? maKhoa = request.MaKhoa is > 0 ? request.MaKhoa : null;
            var filter = new BaoCaoKhoaFilterDto(from, to, maKhoa);
            var items = BaoCaoThongKeFactory.CreateController().GetBaoCaoCongSuatGiuong(filter);

            data.TieuDe = "BÁO CÁO CÔNG SUẤT SỬ DỤNG GIƯỜNG";
            AddDateFilterInfo(data, request, from, to, maKhoa);

            ReportTable table = new ReportTable
            {
                Cot =
                {
                    "STT", "Khoa", "Số giường hoạt động", "Số ngày",
                    "Tổng ngày-giường", "Ngày-giường sử dụng", "Tỷ lệ sử dụng"
                },
                CanPhai = new[] { false, false, true, true, true, true, true },
                DoRong = new[] { 0.5f, 2f, 1.1f, 0.8f, 1.2f, 1.4f, 1f }
            };

            int stt = 0;
            int tongGiuong = 0, tongNgay = 0, tongNgayGiuong = 0, tongSuDung = 0;
            decimal tongNangLuc = 0;
            foreach (var item in items)
            {
                stt++;
                tongGiuong += item.SoGiuongHoatDong;
                tongNgay = Math.Max(tongNgay, item.SoNgay);
                tongNgayGiuong += item.TongNgayGiuong;
                tongSuDung += item.NgayGiuongSuDung;
                tongNangLuc += (decimal)item.SoGiuongHoatDong * item.SoNgay;
                table.Dong.Add(new[]
                {
                    stt.ToString(),
                    item.TenKhoa,
                    ReportFormat.So(item.SoGiuongHoatDong),
                    ReportFormat.So(item.SoNgay),
                    ReportFormat.So(item.TongNgayGiuong),
                    ReportFormat.So(item.NgayGiuongSuDung),
                    ReportFormat.TyLePhanTram(item.TyLeSuDung)
                });
            }
            decimal tyLeTong = tongNangLuc > 0
                ? Math.Round(tongSuDung / tongNangLuc * 100m, 2, MidpointRounding.AwayFromZero)
                : 0m;
            table.DongTong = new[]
            {
                "", "TỔNG CỘNG",
                ReportFormat.So(tongGiuong),
                ReportFormat.So(tongNgay),
                ReportFormat.So(tongNgayGiuong),
                ReportFormat.So(tongSuDung),
                ReportFormat.TyLePhanTram(tyLeTong)
            };
            data.Bang.Add(table);
            data.GhiChu.Add("Tỷ lệ sử dụng = ngày-giường sử dụng / (số giường hoạt động × số ngày trong kỳ).");
            data.GhiChu.Add("Số liệu chỉ tính các đợt điều trị, phân giường và phiếu nhập viện chưa hủy/chưa xóa.");
        }

        private static void AddDateFilterInfo(ReportData data, ReportRequest request, DateTime from, DateTime to, int? maKhoa)
        {
            data.ThongTinLoc = $"Từ ngày {ReportFormat.Ngay(from)} đến ngày {ReportFormat.Ngay(to)}"
                + (string.IsNullOrWhiteSpace(request.TenKhoa) ? "" : $" - Khoa: {request.TenKhoa}");
            AddInfo(data, "Từ ngày", ReportFormat.Ngay(from));
            AddInfo(data, "Đến ngày", ReportFormat.Ngay(to));
            AddInfo(data, "Khoa", string.IsNullOrWhiteSpace(request.TenKhoa) ? "Tất cả" : request.TenKhoa!);
        }

        private static (DateTime from, DateTime to) ResolveDateRange(ReportRequest request)
        {
            DateTime from = request.From?.Date ?? new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            DateTime to = request.To?.Date ?? DateTime.Today;
            if (from > to)
            {
                throw new ArgumentException("Từ ngày không được lớn hơn đến ngày");
            }
            return (from, to);
        }

        private static int RequireMaChungTu(ReportRequest request, string tenChungTu)
        {
            if (!request.MaChungTu.HasValue || request.MaChungTu.Value <= 0)
            {
                throw new ArgumentException($"Vui lòng chọn {tenChungTu} cần in");
            }
            return request.MaChungTu.Value;
        }

        private static void AddInfo(ReportData data, string nhan, string giaTri)
        {
            data.ThongTin.Add(new ReportThongTin
            {
                Nhan = nhan,
                GiaTri = string.IsNullOrWhiteSpace(giaTri) ? "(không có)" : giaTri
            });
        }
    }
}
