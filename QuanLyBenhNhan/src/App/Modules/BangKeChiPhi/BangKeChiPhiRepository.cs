using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.src.App.Common;
using QuanLyBenhNhan.src.App.Modules.BangKeChiPhi.Dtos;
using QuanLyBenhNhan.src.App.Modules.BenhNhan;
using QuanLyBenhNhan.src.App.Modules.DichVu;
using QuanLyBenhNhan.src.App.Modules.DotDieuTri;
using System;
using System.Collections.Generic;
using System.Data;

namespace QuanLyBenhNhan.src.App.Modules.BangKeChiPhi
{
    internal class BangKeChiPhiRepository
    {
        private const string SqlHeaderColumns = """
            B.MaBangKe, B.MaDotDieuTri, B.NgayLap, B.TongTien, B.DaChot, B.DaChotVaoThoiDiem,
            B.DaHuy, B.DaHuyVaoThoiDiem, B.LyDoHuy, B.NgayTao, B.NgaySua,
            D.MaPhieuNhap, D.NgayVao, D.NgayRa, D.TrangThai,
            BN.MaBenhNhan, BN.HoTen, BN.SoCCCD
            """;

        public List<BangKeChiPhiModel> GetAll(UnitOfWork uow, int? maDotDieuTri = null)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                $"""
                SELECT {SqlHeaderColumns}
                FROM BangKeChiPhi B
                INNER JOIN DotDieuTri D ON D.MaDotDieuTri = B.MaDotDieuTri
                INNER JOIN BenhNhan BN ON BN.MaBenhNhan = D.MaBenhNhan
                WHERE (@MaDotDieuTri IS NULL OR B.MaDotDieuTri = @MaDotDieuTri)
                ORDER BY B.MaBangKe DESC
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaDotDieuTri", SqlDbType.Int).Value =
                maDotDieuTri.HasValue && maDotDieuTri.Value > 0 ? maDotDieuTri.Value : DBNull.Value;

            using SqlDataReader reader = sqlCommand.ExecuteReader();
            List<BangKeChiPhiModel> list = new List<BangKeChiPhiModel>();
            while (reader.Read())
            {
                list.Add(MapHeader(reader));
            }
            return list;
        }

        public BangKeChiPhiModel? GetById(UnitOfWork uow, int maBangKe)
        {
            BangKeChiPhiModel? model = null;

            using (SqlCommand sqlCommand = new SqlCommand(
                $"""
                SELECT {SqlHeaderColumns}
                FROM BangKeChiPhi B
                INNER JOIN DotDieuTri D ON D.MaDotDieuTri = B.MaDotDieuTri
                INNER JOIN BenhNhan BN ON BN.MaBenhNhan = D.MaBenhNhan
                WHERE B.MaBangKe = @MaBangKe
                """,
                uow.Connection,
                uow.Transaction))
            {
                sqlCommand.Parameters.Add("@MaBangKe", SqlDbType.Int).Value = maBangKe;

                using SqlDataReader reader = sqlCommand.ExecuteReader();
                if (reader.Read())
                {
                    model = MapHeader(reader);
                }
            }

            if (model is not null)
            {
                model.ChiTiets = GetChiTietList(uow, maBangKe);
            }

            return model;
        }

        public BangKeChiPhiModel? GetTrangThaiBangKe(UnitOfWork uow, int maBangKe)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT MaBangKe, MaDotDieuTri, TongTien, DaChot, DaHuy
                FROM BangKeChiPhi
                WHERE MaBangKe = @MaBangKe
                """,
                uow.Connection,
                uow.Transaction
            );
            sqlCommand.Parameters.Add("@MaBangKe", SqlDbType.Int).Value = maBangKe;

            using SqlDataReader reader = sqlCommand.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }

            return new BangKeChiPhiModel
            {
                MaBangKe = reader.GetInt32(reader.GetOrdinal("MaBangKe")),
                DotDieuTri = new DotDieuTriModel
                {
                    MaDotDieuTri = reader.GetInt32(reader.GetOrdinal("MaDotDieuTri"))
                },
                TongTien = reader.GetDecimal(reader.GetOrdinal("TongTien")),
                DaChot = reader.GetBoolean(reader.GetOrdinal("DaChot")),
                DaHuy = reader.GetBoolean(reader.GetOrdinal("DaHuy"))
            };
        }

        public List<ChiTietBangKeModel> GetChiTietList(UnitOfWork uow, int maBangKe)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT CT.MaChiTiet, CT.MaBangKe, CT.MaDichVu, CT.TenKhoanMuc, CT.DonViTinh,
                       CT.SoLuong, CT.DonGia, CT.ThanhTien, CT.TrongPhamViBHYT,
                       CT.GiaTranBHYT, CT.DaXoa, CT.DaXoaVaoThoiDiem, CT.NgayTao, CT.NgaySua
                FROM ChiTietBangKe CT
                WHERE CT.MaBangKe = @MaBangKe AND CT.DaXoa = 0
                ORDER BY CT.MaChiTiet ASC
                """,
                uow.Connection,
                uow.Transaction
            );
            sqlCommand.Parameters.Add("@MaBangKe", SqlDbType.Int).Value = maBangKe;

            using SqlDataReader reader = sqlCommand.ExecuteReader();
            List<ChiTietBangKeModel> list = new List<ChiTietBangKeModel>();
            while (reader.Read())
            {
                list.Add(new ChiTietBangKeModel
                {
                    MaChiTiet = reader.GetInt32(reader.GetOrdinal("MaChiTiet")),
                    MaBangKe = reader.GetInt32(reader.GetOrdinal("MaBangKe")),
                    MaDichVu = reader.IsDBNull(reader.GetOrdinal("MaDichVu"))
                        ? null : reader.GetInt32(reader.GetOrdinal("MaDichVu")),
                    TenKhoanMuc = reader.GetString(reader.GetOrdinal("TenKhoanMuc")),
                    DonViTinh = reader.IsDBNull(reader.GetOrdinal("DonViTinh"))
                        ? null : reader.GetString(reader.GetOrdinal("DonViTinh")),
                    SoLuong = reader.GetInt32(reader.GetOrdinal("SoLuong")),
                    DonGia = reader.GetDecimal(reader.GetOrdinal("DonGia")),
                    ThanhTien = reader.GetDecimal(reader.GetOrdinal("ThanhTien")),
                    TrongPhamViBHYT = reader.GetBoolean(reader.GetOrdinal("TrongPhamViBHYT")),
                    GiaTranBHYT = reader.IsDBNull(reader.GetOrdinal("GiaTranBHYT"))
                        ? null : reader.GetDecimal(reader.GetOrdinal("GiaTranBHYT")),
                    DaXoa = reader.GetBoolean(reader.GetOrdinal("DaXoa")),
                    DaXoaVaoThoiDiem = reader.IsDBNull(reader.GetOrdinal("DaXoaVaoThoiDiem"))
                        ? null : reader.GetDateTime(reader.GetOrdinal("DaXoaVaoThoiDiem")),
                    NgayTao = reader.GetDateTime(reader.GetOrdinal("NgayTao")),
                    NgaySua = reader.IsDBNull(reader.GetOrdinal("NgaySua"))
                        ? null : reader.GetDateTime(reader.GetOrdinal("NgaySua"))
                });
            }
            return list;
        }

        public DotDieuTriLapBangKeInfo? GetDotDieuTriLapBangKeInfo(UnitOfWork uow, int maDotDieuTri)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT D.MaDotDieuTri, D.MaPhieuNhap, D.TrangThai, D.NgayRa, D.DaXoa,
                       BN.DaXoa AS BenhNhanDaXoa,
                       PN.DaHuy AS PhieuNhapDaHuy,
                       (SELECT TOP (1) B.MaBangKe FROM BangKeChiPhi B
                        WHERE B.MaDotDieuTri = D.MaDotDieuTri AND B.DaHuy = 0
                        ORDER BY B.MaBangKe DESC) AS MaBangKeHieuLuc,
                       (SELECT TOP (1) HD.MaHoaDon FROM HoaDonVienPhi HD
                        WHERE HD.MaDotDieuTri = D.MaDotDieuTri AND HD.DaHuy = 0
                        ORDER BY HD.MaHoaDon DESC) AS MaHoaDonHieuLuc
                FROM DotDieuTri D
                INNER JOIN PhieuNhapVien PN ON PN.MaPhieuNhapVien = D.MaPhieuNhap
                INNER JOIN BenhNhan BN ON BN.MaBenhNhan = D.MaBenhNhan
                WHERE D.MaDotDieuTri = @MaDotDieuTri
                """,
                uow.Connection,
                uow.Transaction
            );
            sqlCommand.Parameters.Add("@MaDotDieuTri", SqlDbType.Int).Value = maDotDieuTri;

            using SqlDataReader reader = sqlCommand.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }

            return new DotDieuTriLapBangKeInfo
            {
                MaDotDieuTri = reader.GetInt32(reader.GetOrdinal("MaDotDieuTri")),
                MaPhieuNhap = reader.GetInt32(reader.GetOrdinal("MaPhieuNhap")),
                TrangThai = reader.GetString(reader.GetOrdinal("TrangThai")),
                NgayRa = reader.IsDBNull(reader.GetOrdinal("NgayRa"))
                    ? null : reader.GetDateTime(reader.GetOrdinal("NgayRa")),
                DotDaXoa = reader.GetBoolean(reader.GetOrdinal("DaXoa")),
                BenhNhanDaXoa = reader.GetBoolean(reader.GetOrdinal("BenhNhanDaXoa")),
                PhieuNhapDaHuy = reader.GetBoolean(reader.GetOrdinal("PhieuNhapDaHuy")),
                MaBangKeHieuLuc = reader.IsDBNull(reader.GetOrdinal("MaBangKeHieuLuc"))
                    ? null : reader.GetInt32(reader.GetOrdinal("MaBangKeHieuLuc")),
                MaHoaDonHieuLuc = reader.IsDBNull(reader.GetOrdinal("MaHoaDonHieuLuc"))
                    ? null : reader.GetInt32(reader.GetOrdinal("MaHoaDonHieuLuc"))
            };
        }

        public List<DotDieuTriModel> GetDanhSachDotCoTheLapBangKe(UnitOfWork uow)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT D.MaDotDieuTri, D.MaPhieuNhap, D.NgayVao, D.NgayRa, D.TrangThai,
                       BN.MaBenhNhan, BN.HoTen, BN.SoCCCD
                FROM DotDieuTri D
                INNER JOIN PhieuNhapVien PN ON PN.MaPhieuNhapVien = D.MaPhieuNhap
                INNER JOIN BenhNhan BN ON BN.MaBenhNhan = D.MaBenhNhan
                WHERE D.DaXoa = 0 AND BN.DaXoa = 0 AND PN.DaHuy = 0
                  AND D.TrangThai IN (N'Đang điều trị', N'Đã ra viện')
                  AND (D.TrangThai = N'Đang điều trị'
                       OR CAST(D.NgayRa AS DATE) = CAST(SYSDATETIME() AS DATE))
                  AND NOT EXISTS (
                      SELECT 1 FROM BangKeChiPhi B
                      WHERE B.MaDotDieuTri = D.MaDotDieuTri AND B.DaHuy = 0
                  )
                ORDER BY D.MaDotDieuTri DESC
                """,
                uow.Connection,
                uow.Transaction
            );

            using SqlDataReader reader = sqlCommand.ExecuteReader();
            List<DotDieuTriModel> list = new List<DotDieuTriModel>();
            while (reader.Read())
            {
                list.Add(new DotDieuTriModel
                {
                    MaDotDieuTri = reader.GetInt32(reader.GetOrdinal("MaDotDieuTri")),
                    MaPhieuNhap = reader.GetInt32(reader.GetOrdinal("MaPhieuNhap")),
                    NgayVao = reader.GetDateTime(reader.GetOrdinal("NgayVao")),
                    NgayRa = reader.IsDBNull(reader.GetOrdinal("NgayRa"))
                        ? null : reader.GetDateTime(reader.GetOrdinal("NgayRa")),
                    TrangThai = reader.GetString(reader.GetOrdinal("TrangThai")),
                    BenhNhan = new BenhNhanModel
                    {
                        MaBenhNhan = reader.GetInt32(reader.GetOrdinal("MaBenhNhan")),
                        HoTen = reader.GetString(reader.GetOrdinal("HoTen")),
                        SoCCCD = reader.GetString(reader.GetOrdinal("SoCCCD"))
                    }
                });
            }
            return list;
        }

        public List<PhanGiuongTinhTien> GetPhanGiuongTinhTien(UnitOfWork uow, int maDotDieuTri)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT PG.MaPhanGiuong, PG.MaGiuong,
                       G.TenGiuong, P.TenPhong, K.TenKhoa, G.GiaGiuong,
                       PG.NgayBatDau, PG.NgayKetThuc, D.NgayRa, D.TrangThai
                FROM PhanGiuong PG
                INNER JOIN DotDieuTri D ON D.MaDotDieuTri = PG.MaDotDieuTri
                INNER JOIN Giuong G ON G.MaGiuong = PG.MaGiuong
                INNER JOIN Phong P ON P.MaPhong = G.MaPhong
                INNER JOIN Khoa K ON K.MaKhoa = P.MaKhoa
                WHERE PG.MaDotDieuTri = @MaDotDieuTri AND PG.DaXoa = 0
                ORDER BY PG.NgayBatDau ASC, PG.MaPhanGiuong ASC
                """,
                uow.Connection,
                uow.Transaction
            );
            sqlCommand.Parameters.Add("@MaDotDieuTri", SqlDbType.Int).Value = maDotDieuTri;

            using SqlDataReader reader = sqlCommand.ExecuteReader();
            List<PhanGiuongTinhTien> list = new List<PhanGiuongTinhTien>();
            while (reader.Read())
            {
                list.Add(new PhanGiuongTinhTien
                {
                    MaPhanGiuong = reader.GetInt32(reader.GetOrdinal("MaPhanGiuong")),
                    MaGiuong = reader.GetInt32(reader.GetOrdinal("MaGiuong")),
                    TenGiuong = reader.IsDBNull(reader.GetOrdinal("TenGiuong"))
                        ? "" : reader.GetString(reader.GetOrdinal("TenGiuong")),
                    TenPhong = reader.IsDBNull(reader.GetOrdinal("TenPhong"))
                        ? "" : reader.GetString(reader.GetOrdinal("TenPhong")),
                    TenKhoa = reader.IsDBNull(reader.GetOrdinal("TenKhoa"))
                        ? "" : reader.GetString(reader.GetOrdinal("TenKhoa")),
                    GiaGiuong = reader.GetDecimal(reader.GetOrdinal("GiaGiuong")),
                    NgayBatDau = reader.GetDateTime(reader.GetOrdinal("NgayBatDau")),
                    NgayKetThuc = reader.IsDBNull(reader.GetOrdinal("NgayKetThuc"))
                        ? null : reader.GetDateTime(reader.GetOrdinal("NgayKetThuc")),
                    NgayRa = reader.IsDBNull(reader.GetOrdinal("NgayRa"))
                        ? null : reader.GetDateTime(reader.GetOrdinal("NgayRa")),
                    TrangThaiDot = reader.GetString(reader.GetOrdinal("TrangThai"))
                });
            }
            return list;
        }

        public DichVuModel? GetDichVu(UnitOfWork uow, int maDichVu)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT MaDichVu, TenDichVu, NhomDichVu, DonViTinh, DonGia,
                       TrongPhamViBHYT, DaXoa
                FROM DichVu
                WHERE MaDichVu = @MaDichVu AND DaXoa = 0
                """,
                uow.Connection,
                uow.Transaction
            );
            sqlCommand.Parameters.Add("@MaDichVu", SqlDbType.Int).Value = maDichVu;

            using SqlDataReader reader = sqlCommand.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }

            return new DichVuModel
            {
                MaDichVu = reader.GetInt32(reader.GetOrdinal("MaDichVu")),
                TenDichVu = reader.GetString(reader.GetOrdinal("TenDichVu")),
                NhomDichVu = reader.IsDBNull(reader.GetOrdinal("NhomDichVu"))
                    ? null : reader.GetString(reader.GetOrdinal("NhomDichVu")),
                DonViTinh = reader.IsDBNull(reader.GetOrdinal("DonViTinh"))
                    ? null : reader.GetString(reader.GetOrdinal("DonViTinh")),
                DonGia = reader.GetDecimal(reader.GetOrdinal("DonGia")),
                TrongPhamViBHYT = reader.GetBoolean(reader.GetOrdinal("TrongPhamViBHYT")),
                DaXoa = reader.GetBoolean(reader.GetOrdinal("DaXoa"))
            };
        }

        public int? GetHoaDonHieuLuc(UnitOfWork uow, int maDotDieuTri)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT TOP (1) MaHoaDon
                FROM HoaDonVienPhi
                WHERE MaDotDieuTri = @MaDotDieuTri AND DaHuy = 0
                ORDER BY MaHoaDon DESC
                """,
                uow.Connection,
                uow.Transaction
            );
            sqlCommand.Parameters.Add("@MaDotDieuTri", SqlDbType.Int).Value = maDotDieuTri;
            object? value = sqlCommand.ExecuteScalar();
            return value is null || value == DBNull.Value ? null : Convert.ToInt32(value);
        }

        public (DateTime ngayTao, int maBangKe) Create(UnitOfWork uow, int maDotDieuTri)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                INSERT INTO BangKeChiPhi(MaDotDieuTri)
                OUTPUT INSERTED.NgayTao, INSERTED.MaBangKe
                VALUES (@MaDotDieuTri)
                """,
                uow.Connection,
                uow.Transaction
            );
            sqlCommand.Parameters.Add("@MaDotDieuTri", SqlDbType.Int).Value = maDotDieuTri;

            using SqlDataReader reader = sqlCommand.ExecuteReader();
            if (!reader.Read())
            {
                throw new ArgumentException("Không thể thêm bảng kê chi phí");
            }

            return (reader.GetDateTime(reader.GetOrdinal("NgayTao")),
                    reader.GetInt32(reader.GetOrdinal("MaBangKe")));
        }

        public (DateTime ngayThem, int maChiTiet) AddChiTiet(UnitOfWork uow, AddChiTiettBangKeDto dto)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                INSERT INTO ChiTietBangKe(MaBangKe, MaDichVu, TenKhoanMuc, DonViTinh, SoLuong, DonGia, TrongPhamViBHYT, GiaTranBHYT)
                OUTPUT INSERTED.NgayTao, INSERTED.MaChiTiet
                VALUES (@MaBangKe, @MaDichVu, @TenKhoanMuc, @DonViTinh, @SoLuong, @DonGia, @TrongPhamViBHYT, @GiaTranBHYT)
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaBangKe", SqlDbType.Int).Value = dto.MaBangKe;
            sqlCommand.Parameters.Add("@MaDichVu", SqlDbType.Int).Value = (object?)dto.MaDichVu ?? DBNull.Value;
            sqlCommand.Parameters.Add("@TenKhoanMuc", SqlDbType.NVarChar).Value = dto.TenKhoanMuc;
            sqlCommand.Parameters.Add("@DonViTinh", SqlDbType.NVarChar).Value = (object?)dto.DonViTinh ?? DBNull.Value;
            sqlCommand.Parameters.Add("@SoLuong", SqlDbType.Int).Value = dto.SoLuong;
            sqlCommand.Parameters.Add("@TrongPhamViBHYT", SqlDbType.Bit).Value = dto.TrongPhamViBHYT;

            AddDecimal(sqlCommand, "@DonGia", dto.DonGia);
            AddDecimal(sqlCommand, "@GiaTranBHYT", dto.GiaTranBHYT);

            using SqlDataReader reader = sqlCommand.ExecuteReader();
            if (!reader.Read())
            {
                throw new InvalidOperationException("Không thêm được chi tiết bảng kê");
            }

            return (reader.GetDateTime(reader.GetOrdinal("NgayTao")),
                    reader.GetInt32(reader.GetOrdinal("MaChiTiet")));
        }

        public (DateTime ngaySua, string tenKhoanMuc, decimal thanhTien) UpdateChiTiet(
            UnitOfWork uow, int maBangKe, UpdateChiTietBangKeDto dto)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE ChiTietBangKe
                SET TenKhoanMuc = @TenKhoanMuc,
                    DonViTinh = @DonViTinh,
                    SoLuong = @SoLuong,
                    DonGia = @DonGia,
                    TrongPhamViBHYT = @TrongPhamViBHYT,
                    GiaTranBHYT = @GiaTranBHYT,
                    NgaySua = SYSDATETIME()
                OUTPUT INSERTED.NgaySua, INSERTED.TenKhoanMuc, INSERTED.ThanhTien
                WHERE MaChiTiet = @MaChiTiet AND MaBangKe = @MaBangKe AND DaXoa = 0
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaChiTiet", SqlDbType.Int).Value = dto.MaChiTiet;
            sqlCommand.Parameters.Add("@MaBangKe", SqlDbType.Int).Value = maBangKe;
            sqlCommand.Parameters.Add("@TenKhoanMuc", SqlDbType.NVarChar).Value = dto.TenKhoanMuc;
            sqlCommand.Parameters.Add("@DonViTinh", SqlDbType.NVarChar).Value = (object?)dto.DonViTinh ?? DBNull.Value;
            sqlCommand.Parameters.Add("@SoLuong", SqlDbType.Int).Value = dto.SoLuong;
            sqlCommand.Parameters.Add("@TrongPhamViBHYT", SqlDbType.Bit).Value = dto.TrongPhamViBHYT;
            AddDecimal(sqlCommand, "@DonGia", dto.DonGia);
            AddDecimal(sqlCommand, "@GiaTranBHYT", dto.GiaTranBHYT);

            using SqlDataReader reader = sqlCommand.ExecuteReader();
            if (!reader.Read())
            {
                throw new ArgumentException($"Chi tiết bảng kê #{dto.MaChiTiet} không tồn tại hoặc đã bị xóa");
            }

            return (reader.GetDateTime(reader.GetOrdinal("NgaySua")),
                    reader.GetString(reader.GetOrdinal("TenKhoanMuc")),
                    reader.GetDecimal(reader.GetOrdinal("ThanhTien")));
        }

        public (DateTime ngayXoa, string tenKhoanMuc, decimal thanhTien) DeleteChiTiet(
            UnitOfWork uow, int maBangKe, int maChiTiet)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE ChiTietBangKe
                SET DaXoa = 1,
                    DaXoaVaoThoiDiem = SYSDATETIME(),
                    NgaySua = SYSDATETIME()
                OUTPUT INSERTED.DaXoaVaoThoiDiem, INSERTED.TenKhoanMuc, INSERTED.ThanhTien
                WHERE MaChiTiet = @MaChiTiet AND MaBangKe = @MaBangKe AND DaXoa = 0
                """,
                uow.Connection,
                uow.Transaction
            );
            sqlCommand.Parameters.Add("@MaChiTiet", SqlDbType.Int).Value = maChiTiet;
            sqlCommand.Parameters.Add("@MaBangKe", SqlDbType.Int).Value = maBangKe;

            using SqlDataReader reader = sqlCommand.ExecuteReader();
            if (!reader.Read())
            {
                throw new ArgumentException($"Chi tiết bảng kê #{maChiTiet} không tồn tại hoặc đã bị xóa");
            }

            return (reader.GetDateTime(reader.GetOrdinal("DaXoaVaoThoiDiem")),
                    reader.GetString(reader.GetOrdinal("TenKhoanMuc")),
                    reader.GetDecimal(reader.GetOrdinal("ThanhTien")));
        }

        public (DateTime ngaySua, decimal tongTien) CapNhatTongTien(UnitOfWork uow, int maBangKe)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE BangKeChiPhi
                SET TongTien = ISNULL((
                        SELECT SUM(CT.ThanhTien)
                        FROM ChiTietBangKe CT
                        WHERE CT.MaBangKe = @MaBangKe AND CT.DaXoa = 0
                    ), 0),
                    NgaySua = SYSDATETIME()
                OUTPUT INSERTED.NgaySua, INSERTED.TongTien
                WHERE MaBangKe = @MaBangKe
                """,
                uow.Connection,
                uow.Transaction
            );
            sqlCommand.Parameters.Add("@MaBangKe", SqlDbType.Int).Value = maBangKe;

            using SqlDataReader reader = sqlCommand.ExecuteReader();
            if (!reader.Read())
            {
                throw new ArgumentException($"Bảng kê chi phí #{maBangKe} không tồn tại");
            }

            return (reader.GetDateTime(reader.GetOrdinal("NgaySua")),
                    reader.GetDecimal(reader.GetOrdinal("TongTien")));
        }

        public (DateTime ngayChot, decimal tongTien) Chot(UnitOfWork uow, int maBangKe)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE BangKeChiPhi
                SET DaChot = 1,
                    DaChotVaoThoiDiem = SYSDATETIME(),
                    NgaySua = SYSDATETIME(),
                    TongTien = ISNULL((
                        SELECT SUM(CT.ThanhTien)
                        FROM ChiTietBangKe CT
                        WHERE CT.MaBangKe = @MaBangKe AND CT.DaXoa = 0
                    ), 0)
                OUTPUT INSERTED.DaChotVaoThoiDiem, INSERTED.TongTien
                WHERE MaBangKe = @MaBangKe AND DaHuy = 0 AND DaChot = 0
                """,
                uow.Connection,
                uow.Transaction
            );
            sqlCommand.Parameters.Add("@MaBangKe", SqlDbType.Int).Value = maBangKe;

            using SqlDataReader reader = sqlCommand.ExecuteReader();
            if (!reader.Read())
            {
                throw new ArgumentException($"Bảng kê chi phí #{maBangKe} không tồn tại hoặc đã bị chốt/hủy");
            }

            return (reader.GetDateTime(reader.GetOrdinal("DaChotVaoThoiDiem")),
                    reader.GetDecimal(reader.GetOrdinal("TongTien")));
        }

        public (DateTime ngayHuy, int maDotDieuTri, decimal tongTien) Huy(
            UnitOfWork uow, int maBangKe, string lyDoHuy)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE BangKeChiPhi
                SET DaHuy = 1,
                    DaHuyVaoThoiDiem = SYSDATETIME(),
                    LyDoHuy = @LyDoHuy,
                    NgaySua = SYSDATETIME()
                OUTPUT INSERTED.DaHuyVaoThoiDiem, INSERTED.MaDotDieuTri, INSERTED.TongTien
                WHERE MaBangKe = @MaBangKe AND DaHuy = 0
                """,
                uow.Connection,
                uow.Transaction
            );
            sqlCommand.Parameters.Add("@MaBangKe", SqlDbType.Int).Value = maBangKe;
            sqlCommand.Parameters.Add("@LyDoHuy", SqlDbType.NVarChar).Value = lyDoHuy;

            using SqlDataReader reader = sqlCommand.ExecuteReader();
            if (!reader.Read())
            {
                throw new ArgumentException($"Bảng kê chi phí #{maBangKe} không tồn tại hoặc đã bị hủy");
            }

            return (reader.GetDateTime(reader.GetOrdinal("DaHuyVaoThoiDiem")),
                    reader.GetInt32(reader.GetOrdinal("MaDotDieuTri")),
                    reader.GetDecimal(reader.GetOrdinal("TongTien")));
        }

        private static void AddDecimal(SqlCommand sqlCommand, string tenThamSo, decimal? giaTri)
        {
            SqlParameter parameter = sqlCommand.Parameters.Add(tenThamSo, SqlDbType.Decimal);
            parameter.Precision = 18;
            parameter.Scale = 2;
            parameter.Value = giaTri.HasValue ? giaTri.Value : DBNull.Value;
        }

        private static BangKeChiPhiModel MapHeader(SqlDataReader reader)
        {
            return new BangKeChiPhiModel
            {
                MaBangKe = reader.GetInt32(reader.GetOrdinal("MaBangKe")),
                DotDieuTri = new DotDieuTriModel
                {
                    MaDotDieuTri = reader.GetInt32(reader.GetOrdinal("MaDotDieuTri")),
                    MaPhieuNhap = reader.GetInt32(reader.GetOrdinal("MaPhieuNhap")),
                    NgayVao = reader.GetDateTime(reader.GetOrdinal("NgayVao")),
                    NgayRa = reader.IsDBNull(reader.GetOrdinal("NgayRa"))
                        ? null : reader.GetDateTime(reader.GetOrdinal("NgayRa")),
                    TrangThai = reader.GetString(reader.GetOrdinal("TrangThai")),
                    BenhNhan = new BenhNhanModel
                    {
                        MaBenhNhan = reader.GetInt32(reader.GetOrdinal("MaBenhNhan")),
                        HoTen = reader.GetString(reader.GetOrdinal("HoTen")),
                        SoCCCD = reader.GetString(reader.GetOrdinal("SoCCCD"))
                    }
                },
                NgayLap = reader.GetDateTime(reader.GetOrdinal("NgayLap")),
                TongTien = reader.GetDecimal(reader.GetOrdinal("TongTien")),
                DaChot = reader.GetBoolean(reader.GetOrdinal("DaChot")),
                DaChotVaoThoiDiem = reader.IsDBNull(reader.GetOrdinal("DaChotVaoThoiDiem"))
                    ? null : reader.GetDateTime(reader.GetOrdinal("DaChotVaoThoiDiem")),
                DaHuy = reader.GetBoolean(reader.GetOrdinal("DaHuy")),
                DaHuyVaoThoiDiem = reader.IsDBNull(reader.GetOrdinal("DaHuyVaoThoiDiem"))
                    ? null : reader.GetDateTime(reader.GetOrdinal("DaHuyVaoThoiDiem")),
                LyDoHuy = reader.IsDBNull(reader.GetOrdinal("LyDoHuy"))
                    ? null : reader.GetString(reader.GetOrdinal("LyDoHuy")),
                NgayTao = reader.GetDateTime(reader.GetOrdinal("NgayTao")),
                NgaySua = reader.IsDBNull(reader.GetOrdinal("NgaySua"))
                    ? null : reader.GetDateTime(reader.GetOrdinal("NgaySua"))
            };
        }
    }
}
