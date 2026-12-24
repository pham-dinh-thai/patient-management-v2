using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.src.App.Common;
using QuanLyBenhNhan.src.App.Modules.BenhNhan;
using QuanLyBenhNhan.src.App.Modules.LoaiDoiTuongThanhToan;
using QuanLyBenhNhan.src.App.Modules.NguoiDung;
using QuanLyBenhNhan.src.App.Modules.PhieuNhapVien.Dtos;
using System;
using System.Collections.Generic;

namespace QuanLyBenhNhan.src.App.Modules.PhieuNhapVien
{
    internal class PhieuNhapVienRepository
    {
        public List<PhieuNhapVienModel> GetAll(UnitOfWork uow, string? tuKhoa = null)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT PN.MaPhieuNhapVien, PN.NgayNhapVien, PN.DaHuy,
                       BN.HoTen,
                       L.TenLoai,
                       ND.HoTenNguoiDung
                FROM PhieuNhapVien PN
                INNER JOIN BenhNhan BN ON BN.MaBenhNhan = PN.MaBenhNhan
                INNER JOIN LoaiDoiTuongThanhToan L ON L.MaLoai = PN.MaLoaiDoiTuongThanhToan
                INNER JOIN NguoiDung ND ON ND.MaNguoiDung = PN.MaBacSi
                WHERE (@TuKhoa IS NULL OR @TuKhoa = N'' OR
                       CAST(PN.MaPhieuNhapVien AS NVARCHAR(20)) LIKE N'%' + @TuKhoa + N'%' OR
                       BN.HoTen LIKE N'%' + @TuKhoa + N'%' OR
                       BN.SoCCCD LIKE N'%' + @TuKhoa + N'%')
                ORDER BY PN.MaPhieuNhapVien DESC
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@TuKhoa", System.Data.SqlDbType.NVarChar).Value =
                string.IsNullOrWhiteSpace(tuKhoa) ? DBNull.Value : tuKhoa.Trim();

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            List<PhieuNhapVienModel> list = new List<PhieuNhapVienModel>();
            while (reader.Read())
            {
                list.Add(new PhieuNhapVienModel
                {
                    MaPhieuNhapVien = reader.GetInt32(reader.GetOrdinal("MaPhieuNhapVien")),
                    NgayNhapVien = reader.GetDateTime(reader.GetOrdinal("NgayNhapVien")),
                    DaHuy = reader.GetBoolean(reader.GetOrdinal("DaHuy")),
                    BenhNhan = new BenhNhanModel
                    {
                        HoTen = reader.GetString(reader.GetOrdinal("HoTen"))
                    },
                    LoaiDoiTuongThanhToan = new LoaiDoiTuongThanhToanModel
                    {
                        TenLoai = reader.GetString(reader.GetOrdinal("TenLoai"))
                    },
                    BacSi = new NguoiDungModel
                    {
                        HoTenNguoiDung = reader.GetString(reader.GetOrdinal("HoTenNguoiDung"))
                    }
                });
            }

            return list;
        }

        public (int MaPhieuNhapVien, DateTime NgayTao) Create(UnitOfWork uow, CreatePhieuNhapVienDto dto)
        {
            KiemTraDuLieuLapPhieu(uow, dto);

            using SqlCommand sqlCommand = new SqlCommand(
                """
                INSERT INTO PhieuNhapVien(MaBenhNhan, MaLoaiDoiTuongThanhToan, MaBacSi, LyDoNhapVien, ChanDoanSoBo, GhiChu)
                OUTPUT INSERTED.MaPhieuNhapVien, INSERTED.NgayTao
                VALUES(@MaBenhNhan, @MaLoaiDoiTuongThanhToan, @MaBacSi, @LyDoNhapVien, @ChanDoanSoBo, @GhiChu)
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaBenhNhan", System.Data.SqlDbType.Int).Value = dto.MaBenhNhan;
            sqlCommand.Parameters.Add("@MaLoaiDoiTuongThanhToan", System.Data.SqlDbType.Int).Value = dto.MaLoaiDoiTuongThanhToan;
            sqlCommand.Parameters.Add("@MaBacSi", System.Data.SqlDbType.Int).Value = dto.MaBacSi;
            sqlCommand.Parameters.Add("@LyDoNhapVien", System.Data.SqlDbType.NVarChar).Value = dto.LyDoNhapVien;
            sqlCommand.Parameters.Add("@ChanDoanSoBo", System.Data.SqlDbType.NVarChar).Value = dto.ChanDoanSoBo;
            sqlCommand.Parameters.Add("@GhiChu", System.Data.SqlDbType.NVarChar).Value = string.IsNullOrEmpty(dto.GhiChu)
                ? DBNull.Value
                : dto.GhiChu;

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            if (!reader.Read())
            {
                throw new ArgumentException("Không thể thêm phiếu");
            }

            return (reader.GetInt32(reader.GetOrdinal("MaPhieuNhapVien")), reader.GetDateTime(reader.GetOrdinal("NgayTao")));
        }

        public PhieuNhapVienModel? GetById(UnitOfWork uow, int maPhieuNhapVien)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT PN.MaPhieuNhapVien, PN.NgayNhapVien,
                       PN.LyDoNhapVien, PN.ChanDoanSoBo, PN.GhiChu,
                       PN.DaHuy, PN.DaHuyVaoThoiDiem, PN.LyDoHuy, PN.NgayTao, PN.NgaySua,
                       BN.MaBenhNhan, BN.HoTen, BN.NgaySinh, BN.GioiTinh, BN.SoCCCD,
                       BN.SoBHYT, BN.DiaChi, BN.SoDienThoai,
                       L.MaLoai, L.TenLoai, L.TyLeHuong, L.LaBHYT,
                       ND.MaNguoiDung, ND.HoTenNguoiDung,
                       K.TenKhoa, P.TenPhong, G.TenGiuong
                FROM PhieuNhapVien PN
                INNER JOIN BenhNhan BN ON BN.MaBenhNhan = PN.MaBenhNhan
                INNER JOIN LoaiDoiTuongThanhToan L ON L.MaLoai = PN.MaLoaiDoiTuongThanhToan
                INNER JOIN NguoiDung ND ON ND.MaNguoiDung = PN.MaBacSi
                OUTER APPLY (
                    SELECT TOP (1) PG.MaGiuong
                    FROM DotDieuTri D
                    INNER JOIN PhanGiuong PG ON PG.MaDotDieuTri = D.MaDotDieuTri AND PG.DaXoa = 0
                    WHERE D.MaPhieuNhap = PN.MaPhieuNhapVien AND D.DaXoa = 0
                    ORDER BY PG.NgayBatDau DESC, PG.MaPhanGiuong DESC
                ) PGH
                LEFT JOIN Giuong G ON G.MaGiuong = PGH.MaGiuong
                LEFT JOIN Phong P ON P.MaPhong = G.MaPhong
                LEFT JOIN Khoa K ON K.MaKhoa = P.MaKhoa
                WHERE PN.MaPhieuNhapVien = @MaPhieuNhapVien
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaPhieuNhapVien", System.Data.SqlDbType.Int).Value = maPhieuNhapVien;

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            if (!reader.Read())
            {
                return null;
            }

            return new PhieuNhapVienModel
            {
                MaPhieuNhapVien = reader.GetInt32(reader.GetOrdinal("MaPhieuNhapVien")),
                NgayNhapVien = reader.GetDateTime(reader.GetOrdinal("NgayNhapVien")),
                BenhNhan = new BenhNhanModel
                {
                    MaBenhNhan = reader.GetInt32(reader.GetOrdinal("MaBenhNhan")),
                    HoTen = reader.GetString(reader.GetOrdinal("HoTen")),
                    NgaySinh = reader.IsDBNull(reader.GetOrdinal("NgaySinh"))
                        ? null : reader.GetDateTime(reader.GetOrdinal("NgaySinh")),
                    GioiTinh = reader.IsDBNull(reader.GetOrdinal("GioiTinh"))
                        ? null : reader.GetString(reader.GetOrdinal("GioiTinh")),
                    SoCCCD = reader.GetString(reader.GetOrdinal("SoCCCD")),
                    SoBHYT = reader.IsDBNull(reader.GetOrdinal("SoBHYT"))
                        ? null : reader.GetString(reader.GetOrdinal("SoBHYT")),
                    DiaChi = reader.IsDBNull(reader.GetOrdinal("DiaChi"))
                        ? null : reader.GetString(reader.GetOrdinal("DiaChi")),
                    SoDienThoai = reader.IsDBNull(reader.GetOrdinal("SoDienThoai"))
                        ? null : reader.GetString(reader.GetOrdinal("SoDienThoai"))
                },
                LoaiDoiTuongThanhToan = new LoaiDoiTuongThanhToanModel
                {
                    MaLoai = reader.GetInt32(reader.GetOrdinal("MaLoai")),
                    TenLoai = reader.GetString(reader.GetOrdinal("TenLoai")),
                    TyLeHuong = reader.GetDecimal(reader.GetOrdinal("TyLeHuong")),
                    LaBHYT = reader.GetBoolean(reader.GetOrdinal("LaBHYT"))
                },
                BacSi = new NguoiDungModel
                {
                    MaNguoiDung = reader.GetInt32(reader.GetOrdinal("MaNguoiDung")),
                    HoTenNguoiDung = reader.GetString(reader.GetOrdinal("HoTenNguoiDung"))
                },
                LyDoNhapVien = reader.GetString(reader.GetOrdinal("LyDoNhapVien")),
                ChanDoanSoBo = reader.GetString(reader.GetOrdinal("ChanDoanSoBo")),
                GhiChu = reader.IsDBNull(reader.GetOrdinal("GhiChu"))
                    ? null : reader.GetString(reader.GetOrdinal("GhiChu")),
                DaHuy = reader.GetBoolean(reader.GetOrdinal("DaHuy")),
                DaHuyVaoThoiDiem = reader.IsDBNull(reader.GetOrdinal("DaHuyVaoThoiDiem"))
                    ? null : reader.GetDateTime(reader.GetOrdinal("DaHuyVaoThoiDiem")),
                LyDoHuy = reader.IsDBNull(reader.GetOrdinal("LyDoHuy"))
                    ? null : reader.GetString(reader.GetOrdinal("LyDoHuy")),
                NgayTao = reader.GetDateTime(reader.GetOrdinal("NgayTao")),
                NgaySua = reader.IsDBNull(reader.GetOrdinal("NgaySua"))
                    ? null : reader.GetDateTime(reader.GetOrdinal("NgaySua")),
                TenKhoa = reader.IsDBNull(reader.GetOrdinal("TenKhoa"))
                    ? null : reader.GetString(reader.GetOrdinal("TenKhoa")),
                TenPhong = reader.IsDBNull(reader.GetOrdinal("TenPhong"))
                    ? null : reader.GetString(reader.GetOrdinal("TenPhong")),
                TenGiuong = reader.IsDBNull(reader.GetOrdinal("TenGiuong"))
                    ? null : reader.GetString(reader.GetOrdinal("TenGiuong"))
            };
        }

        public (DateTime ngayHuy, int maDotDieuTri) Delete(UnitOfWork uow, int maPhieuNhapVien, string lyDoHuy)
        {
            object? maDot = LayGiaTri(uow,
                """
                SELECT TOP (1) MaDotDieuTri FROM DotDieuTri
                WHERE MaPhieuNhap = @Ma AND DaXoa = 0
                """, maPhieuNhapVien);

            if (maDot is not null)
            {
                KiemTraChuaPhatSinhChungTu(uow, Convert.ToInt32(maDot));
            }

            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE PhieuNhapVien
                SET DaHuy = 1,
                    DaHuyVaoThoiDiem = SYSDATETIME(),
                    LyDoHuy = @LyDoHuy,
                    NgaySua = SYSDATETIME()
                OUTPUT INSERTED.DaHuyVaoThoiDiem
                WHERE MaPhieuNhapVien = @MaPhieuNhapVien AND DaHuy = 0
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaPhieuNhapVien", System.Data.SqlDbType.Int).Value = maPhieuNhapVien;
            sqlCommand.Parameters.Add("@LyDoHuy", System.Data.SqlDbType.NVarChar).Value = lyDoHuy;

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            if (!reader.Read())
            {
                throw new ArgumentException($"Phiếu {maPhieuNhapVien} không tồn tại hoặc đã bị huỷ");
            }

            return (reader.GetDateTime(reader.GetOrdinal("DaHuyVaoThoiDiem")),
                    maDot is null ? 0 : Convert.ToInt32(maDot));
        }

        private static void KiemTraChuaPhatSinhChungTu(UnitOfWork uow, int maDotDieuTri)
        {
            object? maPhieuXuat = LayGiaTri(uow,
                """
                SELECT TOP (1) MaPhieuXuatVien FROM PhieuXuatVien
                WHERE MaDotDieuTri = @Ma AND DaHuy = 0
                """, maDotDieuTri);
            if (maPhieuXuat is not null)
            {
                throw new ArgumentException($"Không thể huỷ phiếu nhập viện vì đợt điều trị đã có phiếu xuất viện #{maPhieuXuat} còn hiệu lực");
            }

            object? maPhieuThu = LayGiaTri(uow,
                """
                SELECT TOP (1) MaPhieuThu FROM PhieuThuTamUng
                WHERE MaDotDieuTri = @Ma AND DaHuy = 0
                """, maDotDieuTri);
            if (maPhieuThu is not null)
            {
                throw new ArgumentException($"Không thể huỷ phiếu nhập viện vì đã phát sinh phiếu thu tạm ứng #{maPhieuThu}");
            }

            object? maBangKe = LayGiaTri(uow,
                """
                SELECT TOP (1) MaBangKe FROM BangKeChiPhi
                WHERE MaDotDieuTri = @Ma AND DaHuy = 0
                """, maDotDieuTri);
            if (maBangKe is not null)
            {
                throw new ArgumentException($"Không thể huỷ phiếu nhập viện vì đã lập bảng kê chi phí #{maBangKe}");
            }

            object? maHoaDon = LayGiaTri(uow,
                """
                SELECT TOP (1) MaHoaDon FROM HoaDonVienPhi
                WHERE MaDotDieuTri = @Ma AND DaHuy = 0
                """, maDotDieuTri);
            if (maHoaDon is not null)
            {
                throw new ArgumentException($"Không thể huỷ phiếu nhập viện vì đã lập hoá đơn viện phí #{maHoaDon}");
            }
        }

        private static void KiemTraDuLieuLapPhieu(UnitOfWork uow, CreatePhieuNhapVienDto dto)
        {
            if (Dem(uow,
                """
                SELECT COUNT(1) FROM BenhNhan
                WHERE MaBenhNhan = @Ma AND DaXoa = 0
                """, dto.MaBenhNhan) == 0)
            {
                throw new ArgumentException($"Bệnh nhân mã {dto.MaBenhNhan} không tồn tại hoặc đã bị xoá");
            }

            if (Dem(uow,
                """
                SELECT COUNT(1) FROM LoaiDoiTuongThanhToan
                WHERE MaLoai = @Ma AND DaXoa = 0
                """, dto.MaLoaiDoiTuongThanhToan) == 0)
            {
                throw new ArgumentException("Loại đối tượng thanh toán không tồn tại hoặc đã bị xoá");
            }

            if (Dem(uow,
                """
                SELECT COUNT(1)
                FROM NguoiDung ND
                INNER JOIN VaiTro VT ON VT.MaVaiTro = ND.MaVaiTro
                WHERE ND.MaNguoiDung = @Ma AND ND.MaVaiTro = @MaVaiTroBacSi
                  AND ND.DaXoa = 0 AND VT.DaXoa = 0
                """, dto.MaBacSi, (int)Role.BacSi) == 0)
            {
                throw new ArgumentException("Bác sĩ phụ trách không hợp lệ (phải là tài khoản có vai trò Bác sĩ còn hoạt động)");
            }

            object? maPhieuBenhNhan = LayGiaTri(uow,
                """
                SELECT TOP (1) MaPhieuNhapVien FROM PhieuNhapVien
                WHERE MaBenhNhan = @Ma AND DaHuy = 0
                """, dto.MaBenhNhan);

            if (maPhieuBenhNhan is not null)
            {
                throw new ArgumentException($"Bệnh nhân mã {dto.MaBenhNhan} đã có phiếu nhập viện #{maPhieuBenhNhan} còn hiệu lực, vui lòng huỷ phiếu cũ trước khi lập phiếu mới");
            }
        }

        private static int Dem(UnitOfWork uow, string sql, int ma, int? maThem = null)
        {
            return Convert.ToInt32(LayGiaTri(uow, sql, ma, maThem));
        }

        private static object? LayGiaTri(UnitOfWork uow, string sql, int ma, int? maThem = null)
        {
            using SqlCommand sqlCommand = new SqlCommand(sql, uow.Connection, uow.Transaction);
            sqlCommand.Parameters.Add("@Ma", System.Data.SqlDbType.Int).Value = ma;

            if (maThem.HasValue)
            {
                sqlCommand.Parameters.Add("@MaVaiTroBacSi", System.Data.SqlDbType.Int).Value = maThem.Value;
            }

            return sqlCommand.ExecuteScalar();
        }
    }
}
