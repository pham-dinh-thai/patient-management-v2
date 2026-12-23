using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.src.App.Common;
using QuanLyBenhNhan.src.App.Modules.BenhNhan;
using QuanLyBenhNhan.src.App.Modules.Giuong;
using QuanLyBenhNhan.src.App.Modules.Khoa;
using QuanLyBenhNhan.src.App.Modules.Phong;
using System;
using System.Collections.Generic;

namespace QuanLyBenhNhan.src.App.Modules.DotDieuTri
{
    internal class DotDieuTriRepository
    {
        public List<DotDieuTriModel> GetAll(UnitOfWork uow, string? tuKhoa = null)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT D.MaDotDieuTri, D.MaPhieuNhap, D.MaPhieuXuat, D.NgayVao, D.NgayRa, D.TrangThai,
                       PX.NgayXuatVien,
                       BN.MaBenhNhan, BN.HoTen, BN.SoCCCD,
                       G.MaGiuong, G.TenGiuong, G.LoaiGiuong, G.GiaGiuong, G.TrangThai AS TrangThaiGiuong,
                       P.MaPhong, P.TenPhong, P.LoaiPhong, P.SucChua,
                       K.MaKhoa, K.TenKhoa
                FROM DotDieuTri D
                INNER JOIN BenhNhan BN ON BN.MaBenhNhan = D.MaBenhNhan
                LEFT JOIN PhieuXuatVien PX ON PX.MaPhieuXuatVien = D.MaPhieuXuat AND PX.DaHuy = 0
                OUTER APPLY (
                    SELECT TOP (1) PG.MaGiuong
                    FROM PhanGiuong PG
                    WHERE PG.MaDotDieuTri = D.MaDotDieuTri AND PG.NgayKetThuc IS NULL AND PG.DaXoa = 0
                    ORDER BY PG.MaPhanGiuong DESC
                ) PG
                LEFT JOIN Giuong G ON G.MaGiuong = PG.MaGiuong
                LEFT JOIN Phong P ON P.MaPhong = G.MaPhong
                LEFT JOIN Khoa K ON K.MaKhoa = P.MaKhoa
                WHERE D.DaXoa = 0 AND BN.DaXoa = 0
                  AND (@TuKhoa IS NULL OR @TuKhoa = N'' OR
                       CAST(D.MaDotDieuTri AS NVARCHAR(20)) LIKE N'%' + @TuKhoa + N'%' OR
                       CAST(D.MaPhieuNhap AS NVARCHAR(20)) LIKE N'%' + @TuKhoa + N'%' OR
                       BN.HoTen LIKE N'%' + @TuKhoa + N'%' OR
                       BN.SoCCCD LIKE N'%' + @TuKhoa + N'%' OR
                       G.TenGiuong LIKE N'%' + @TuKhoa + N'%' OR
                       P.TenPhong LIKE N'%' + @TuKhoa + N'%' OR
                       K.TenKhoa LIKE N'%' + @TuKhoa + N'%')
                ORDER BY D.MaDotDieuTri DESC
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@TuKhoa", System.Data.SqlDbType.NVarChar).Value =
                string.IsNullOrWhiteSpace(tuKhoa) ? DBNull.Value : tuKhoa.Trim();

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            List<DotDieuTriModel> list = new List<DotDieuTriModel>();
            while (reader.Read())
            {
                bool coGiuong = !reader.IsDBNull(reader.GetOrdinal("MaGiuong"));

                list.Add(new DotDieuTriModel
                {
                    MaDotDieuTri = reader.GetInt32(reader.GetOrdinal("MaDotDieuTri")),
                    MaPhieuNhap = reader.GetInt32(reader.GetOrdinal("MaPhieuNhap")),
                    MaPhieuXuat = reader.IsDBNull(reader.GetOrdinal("MaPhieuXuat"))
                        ? null : reader.GetInt32(reader.GetOrdinal("MaPhieuXuat")),
                    NgayVao = reader.GetDateTime(reader.GetOrdinal("NgayVao")),
                    NgayRa = reader.IsDBNull(reader.GetOrdinal("NgayRa"))
                        ? null : reader.GetDateTime(reader.GetOrdinal("NgayRa")),
                    NgayXuatVien = reader.IsDBNull(reader.GetOrdinal("NgayXuatVien"))
                        ? null : reader.GetDateTime(reader.GetOrdinal("NgayXuatVien")),
                    TrangThai = reader.GetString(reader.GetOrdinal("TrangThai")),
                    BenhNhan = new BenhNhanModel
                    {
                        MaBenhNhan = reader.GetInt32(reader.GetOrdinal("MaBenhNhan")),
                        HoTen = reader.GetString(reader.GetOrdinal("HoTen")),
                        SoCCCD = reader.GetString(reader.GetOrdinal("SoCCCD"))
                    },
                    GiuongHienTai = !coGiuong ? null : new GiuongModel
                    {
                        MaGiuong = reader.GetInt32(reader.GetOrdinal("MaGiuong")),
                        TenGiuong = reader.IsDBNull(reader.GetOrdinal("TenGiuong"))
                            ? null : reader.GetString(reader.GetOrdinal("TenGiuong")),
                        LoaiGiuong = reader.IsDBNull(reader.GetOrdinal("LoaiGiuong"))
                            ? null : reader.GetString(reader.GetOrdinal("LoaiGiuong")),
                        GiaGiuong = reader.IsDBNull(reader.GetOrdinal("GiaGiuong"))
                            ? null : reader.GetDecimal(reader.GetOrdinal("GiaGiuong")),
                        TrangThai = reader.IsDBNull(reader.GetOrdinal("TrangThaiGiuong"))
                            ? null : reader.GetString(reader.GetOrdinal("TrangThaiGiuong")),
                        Phong = reader.IsDBNull(reader.GetOrdinal("MaPhong")) ? null : new PhongModel
                        {
                            MaPhong = reader.GetInt32(reader.GetOrdinal("MaPhong")),
                            TenPhong = reader.IsDBNull(reader.GetOrdinal("TenPhong"))
                                ? null : reader.GetString(reader.GetOrdinal("TenPhong")),
                            LoaiPhong = reader.IsDBNull(reader.GetOrdinal("LoaiPhong"))
                                ? null : reader.GetString(reader.GetOrdinal("LoaiPhong")),
                            SucChua = reader.IsDBNull(reader.GetOrdinal("SucChua"))
                                ? null : reader.GetInt32(reader.GetOrdinal("SucChua")),
                            Khoa = reader.IsDBNull(reader.GetOrdinal("MaKhoa")) ? null : new KhoaModel
                            {
                                MaKhoa = reader.GetInt32(reader.GetOrdinal("MaKhoa")),
                                TenKhoa = reader.IsDBNull(reader.GetOrdinal("TenKhoa"))
                                    ? null : reader.GetString(reader.GetOrdinal("TenKhoa"))
                            }
                        }
                    }
                });
            }

            return list;
        }

        public List<DotDieuTriModel> GetDangDieuTri(UnitOfWork uow, string? tuKhoa = null)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT D.MaDotDieuTri, D.MaPhieuNhap, D.NgayVao, D.TrangThai,
                       BN.MaBenhNhan, BN.HoTen, BN.SoCCCD
                FROM DotDieuTri D
                INNER JOIN PhieuNhapVien PN ON PN.MaPhieuNhapVien = D.MaPhieuNhap
                INNER JOIN BenhNhan BN ON BN.MaBenhNhan = D.MaBenhNhan
                WHERE D.DaXoa = 0 AND PN.DaHuy = 0 AND BN.DaXoa = 0
                  AND D.TrangThai = N'Đang điều trị'
                  AND NOT EXISTS (SELECT 1 FROM HoaDonVienPhi HD
                                  WHERE HD.MaDotDieuTri = D.MaDotDieuTri AND HD.DaHuy = 0)
                  AND (@TuKhoa IS NULL OR @TuKhoa = N'' OR
                       CAST(D.MaDotDieuTri AS NVARCHAR(20)) LIKE N'%' + @TuKhoa + N'%' OR
                       CAST(D.MaPhieuNhap AS NVARCHAR(20)) LIKE N'%' + @TuKhoa + N'%' OR
                       BN.HoTen LIKE N'%' + @TuKhoa + N'%' OR
                       BN.SoCCCD LIKE N'%' + @TuKhoa + N'%')
                ORDER BY D.MaDotDieuTri DESC
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@TuKhoa", System.Data.SqlDbType.NVarChar).Value =
                string.IsNullOrWhiteSpace(tuKhoa) ? DBNull.Value : tuKhoa.Trim();

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            List<DotDieuTriModel> list = new List<DotDieuTriModel>();
            while (reader.Read())
            {
                list.Add(new DotDieuTriModel
                {
                    MaDotDieuTri = reader.GetInt32(reader.GetOrdinal("MaDotDieuTri")),
                    MaPhieuNhap = reader.GetInt32(reader.GetOrdinal("MaPhieuNhap")),
                    NgayVao = reader.GetDateTime(reader.GetOrdinal("NgayVao")),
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

        public List<DotDieuTriModel> GetDangDieuTriChuaXuat(UnitOfWork uow, string? tuKhoa = null)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT D.MaDotDieuTri, D.MaPhieuNhap, D.NgayVao, D.TrangThai,
                       BN.MaBenhNhan, BN.HoTen, BN.SoCCCD,
                       G.MaGiuong, G.TenGiuong, G.LoaiGiuong, G.GiaGiuong, G.TrangThai AS TrangThaiGiuong,
                       P.MaPhong, P.TenPhong, P.LoaiPhong, P.SucChua,
                       K.MaKhoa, K.TenKhoa
                FROM DotDieuTri D
                INNER JOIN BenhNhan BN ON BN.MaBenhNhan = D.MaBenhNhan
                OUTER APPLY (
                    SELECT TOP (1) PG.MaGiuong
                    FROM PhanGiuong PG
                    WHERE PG.MaDotDieuTri = D.MaDotDieuTri AND PG.NgayKetThuc IS NULL AND PG.DaXoa = 0
                    ORDER BY PG.MaPhanGiuong DESC
                ) PG
                LEFT JOIN Giuong G ON G.MaGiuong = PG.MaGiuong
                LEFT JOIN Phong P ON P.MaPhong = G.MaPhong
                LEFT JOIN Khoa K ON K.MaKhoa = P.MaKhoa
                WHERE D.DaXoa = 0 AND BN.DaXoa = 0
                  AND D.TrangThai = N'Đang điều trị'
                  AND NOT EXISTS (SELECT 1 FROM PhieuXuatVien PX
                                  WHERE PX.MaDotDieuTri = D.MaDotDieuTri AND PX.DaHuy = 0)
                  AND (@TuKhoa IS NULL OR @TuKhoa = N'' OR
                       CAST(D.MaDotDieuTri AS NVARCHAR(20)) LIKE N'%' + @TuKhoa + N'%' OR
                       CAST(D.MaPhieuNhap AS NVARCHAR(20)) LIKE N'%' + @TuKhoa + N'%' OR
                       BN.HoTen LIKE N'%' + @TuKhoa + N'%' OR
                       BN.SoCCCD LIKE N'%' + @TuKhoa + N'%')
                ORDER BY D.MaDotDieuTri DESC
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@TuKhoa", System.Data.SqlDbType.NVarChar).Value =
                string.IsNullOrWhiteSpace(tuKhoa) ? DBNull.Value : tuKhoa.Trim();

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            List<DotDieuTriModel> list = new List<DotDieuTriModel>();
            while (reader.Read())
            {
                string? maGiuong = reader.IsDBNull(reader.GetOrdinal("MaGiuong"))
                    ? null
                    : reader.GetInt32(reader.GetOrdinal("MaGiuong")).ToString();

                list.Add(new DotDieuTriModel
                {
                    MaDotDieuTri = reader.GetInt32(reader.GetOrdinal("MaDotDieuTri")),
                    MaPhieuNhap = reader.GetInt32(reader.GetOrdinal("MaPhieuNhap")),
                    NgayVao = reader.GetDateTime(reader.GetOrdinal("NgayVao")),
                    TrangThai = reader.GetString(reader.GetOrdinal("TrangThai")),
                    BenhNhan = new BenhNhanModel
                    {
                        MaBenhNhan = reader.GetInt32(reader.GetOrdinal("MaBenhNhan")),
                        HoTen = reader.GetString(reader.GetOrdinal("HoTen")),
                        SoCCCD = reader.GetString(reader.GetOrdinal("SoCCCD"))
                    },
                    GiuongHienTai = maGiuong is null ? null : new GiuongModel
                    {
                        MaGiuong = reader.GetInt32(reader.GetOrdinal("MaGiuong")),
                        TenGiuong = reader.IsDBNull(reader.GetOrdinal("TenGiuong"))
                            ? null : reader.GetString(reader.GetOrdinal("TenGiuong")),
                        LoaiGiuong = reader.IsDBNull(reader.GetOrdinal("LoaiGiuong"))
                            ? null : reader.GetString(reader.GetOrdinal("LoaiGiuong")),
                        GiaGiuong = reader.IsDBNull(reader.GetOrdinal("GiaGiuong"))
                            ? null : reader.GetDecimal(reader.GetOrdinal("GiaGiuong")),
                        TrangThai = reader.IsDBNull(reader.GetOrdinal("TrangThaiGiuong"))
                            ? null : reader.GetString(reader.GetOrdinal("TrangThaiGiuong")),
                        Phong = new PhongModel
                        {
                            MaPhong = reader.IsDBNull(reader.GetOrdinal("MaPhong"))
                                ? null : reader.GetInt32(reader.GetOrdinal("MaPhong")),
                            TenPhong = reader.IsDBNull(reader.GetOrdinal("TenPhong"))
                                ? null : reader.GetString(reader.GetOrdinal("TenPhong")),
                            LoaiPhong = reader.IsDBNull(reader.GetOrdinal("LoaiPhong"))
                                ? null : reader.GetString(reader.GetOrdinal("LoaiPhong")),
                            SucChua = reader.IsDBNull(reader.GetOrdinal("SucChua"))
                                ? null : reader.GetInt32(reader.GetOrdinal("SucChua")),
                            Khoa = new KhoaModel
                            {
                                MaKhoa = reader.IsDBNull(reader.GetOrdinal("MaKhoa"))
                                    ? null : reader.GetInt32(reader.GetOrdinal("MaKhoa")),
                                TenKhoa = reader.IsDBNull(reader.GetOrdinal("TenKhoa"))
                                    ? null : reader.GetString(reader.GetOrdinal("TenKhoa"))
                            }
                        }
                    }
                });
            }

            return list;
        }

        public (int MaDotDieuTri, DateTime NgayVao) Create(UnitOfWork uow, int maPhieuNhap, DateTime ngayVao)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                INSERT INTO DotDieuTri(MaBenhNhan, MaPhieuNhap, NgayVao, TrangThai)
                OUTPUT INSERTED.MaDotDieuTri, INSERTED.NgayVao
                SELECT MaBenhNhan, @MaPhieuNhap, @NgayVao, N'Đang điều trị'
                FROM PhieuNhapVien
                WHERE MaPhieuNhapVien = @MaPhieuNhap AND DaHuy = 0
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaPhieuNhap", System.Data.SqlDbType.Int).Value = maPhieuNhap;
            sqlCommand.Parameters.Add("@NgayVao", System.Data.SqlDbType.DateTime2).Value = ngayVao;

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            if (!reader.Read())
            {
                throw new ArgumentException($"Không thể tạo đợt điều trị cho phiếu nhập viện #{maPhieuNhap}");
            }

            return (reader.GetInt32(reader.GetOrdinal("MaDotDieuTri")),
                    reader.GetDateTime(reader.GetOrdinal("NgayVao")));
        }

        public void DongKhiHuyPhieuNhap(UnitOfWork uow, int maPhieuNhap, DateTime thoiDiem)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE DotDieuTri
                SET TrangThai = N'Đã đóng',
                    NgayRa = @ThoiDiem,
                    NgaySua = @ThoiDiem
                WHERE MaPhieuNhap = @MaPhieuNhap AND DaXoa = 0 AND TrangThai = N'Đang điều trị'
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaPhieuNhap", System.Data.SqlDbType.Int).Value = maPhieuNhap;
            sqlCommand.Parameters.Add("@ThoiDiem", System.Data.SqlDbType.DateTime2).Value = thoiDiem;
            sqlCommand.ExecuteNonQuery();
        }

        public void GanPhieuXuat(UnitOfWork uow, int maDotDieuTri, int maPhieuXuat, DateTime thoiDiem)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE DotDieuTri
                SET MaPhieuXuat = @MaPhieuXuat,
                    NgaySua = @ThoiDiem
                WHERE MaDotDieuTri = @MaDotDieuTri AND DaXoa = 0 AND TrangThai = N'Đang điều trị'
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaDotDieuTri", System.Data.SqlDbType.Int).Value = maDotDieuTri;
            sqlCommand.Parameters.Add("@MaPhieuXuat", System.Data.SqlDbType.Int).Value = maPhieuXuat;
            sqlCommand.Parameters.Add("@ThoiDiem", System.Data.SqlDbType.DateTime2).Value = thoiDiem;

            if (sqlCommand.ExecuteNonQuery() == 0)
            {
                throw new ArgumentException($"Không thể gắn phiếu xuất viện vào đợt điều trị #{maDotDieuTri}");
            }
        }

        public void BoGanPhieuXuat(UnitOfWork uow, int maDotDieuTri, int maPhieuXuat, DateTime thoiDiem)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE DotDieuTri
                SET MaPhieuXuat = NULL,
                    NgaySua = @ThoiDiem
                WHERE MaDotDieuTri = @MaDotDieuTri AND DaXoa = 0 AND MaPhieuXuat = @MaPhieuXuat
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaDotDieuTri", System.Data.SqlDbType.Int).Value = maDotDieuTri;
            sqlCommand.Parameters.Add("@MaPhieuXuat", System.Data.SqlDbType.Int).Value = maPhieuXuat;
            sqlCommand.Parameters.Add("@ThoiDiem", System.Data.SqlDbType.DateTime2).Value = thoiDiem;
            sqlCommand.ExecuteNonQuery();
        }
    }
}
