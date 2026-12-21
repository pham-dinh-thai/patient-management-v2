using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.src.App.Modules.Khoa;
using QuanLyBenhNhan.src.App.Modules.Phong.Dtos;
using QuanLyBenhNhan.src.App.Common;
using System;
using System.Collections.Generic;

namespace QuanLyBenhNhan.src.App.Modules.Phong
{
    internal class PhongRepository
    {
        public List<PhongModel> GetAll(UnitOfWork uow, string? tuKhoa = null)
        {
            bool coTuKhoa = !string.IsNullOrWhiteSpace(tuKhoa);

            using SqlCommand sqlCommand = new SqlCommand(
                $"""
                SELECT P.MaPhong, P.MaKhoa, K.TenKhoa, P.TenPhong, P.LoaiPhong, P.SucChua,
                       P.DaXoa, P.DaXoaVaoThoiDiem, P.NgayTao, P.NgaySua
                FROM Phong P
                INNER JOIN Khoa K ON K.MaKhoa = P.MaKhoa
                WHERE P.DaXoa = 0 AND K.DaXoa = 0
                {(coTuKhoa ? "AND (CAST(P.MaPhong AS NVARCHAR(20)) LIKE @TuKhoa OR P.TenPhong LIKE @TuKhoa OR K.TenKhoa LIKE @TuKhoa)" : "")}
                ORDER BY P.MaPhong DESC
                """,
                uow.Connection,
                uow.Transaction
            );

            if (coTuKhoa)
            {
                sqlCommand.Parameters.Add("@TuKhoa", System.Data.SqlDbType.NVarChar).Value = $"%{tuKhoa!.Trim()}%";
            }

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            List<PhongModel> list = new List<PhongModel>();
            while (reader.Read())
            {
                list.Add(new PhongModel
                {
                    MaPhong = reader.GetInt32(reader.GetOrdinal("MaPhong")),
                    Khoa = new KhoaModel
                    {
                        MaKhoa = reader.GetInt32(reader.GetOrdinal("MaKhoa")),
                        TenKhoa = reader.GetString(reader.GetOrdinal("TenKhoa"))
                    },
                    TenPhong = reader.GetString(reader.GetOrdinal("TenPhong")),
                    LoaiPhong = reader.IsDBNull(reader.GetOrdinal("LoaiPhong")) ? null : reader.GetString(reader.GetOrdinal("LoaiPhong")),
                    SucChua = reader.GetInt32(reader.GetOrdinal("SucChua")),
                    DaXoa = reader.GetBoolean(reader.GetOrdinal("DaXoa")),
                    DaXoaVaoThoiDiem = reader.IsDBNull(reader.GetOrdinal("DaXoaVaoThoiDiem"))
                        ? null
                        : reader.GetDateTime(reader.GetOrdinal("DaXoaVaoThoiDiem")),
                    NgayTao = reader.GetDateTime(reader.GetOrdinal("NgayTao")),
                    NgaySua = reader.IsDBNull(reader.GetOrdinal("NgaySua")) ? null : reader.GetDateTime(reader.GetOrdinal("NgaySua"))
                });
            }

            return list;
        }

        public (int MaPhong, DateTime NgayTao) Create(UnitOfWork uow, CreatePhongDto dto)
        {
            DateTime now = DateTime.UtcNow;

            using SqlCommand sqlCommand = new SqlCommand(
                """
                INSERT INTO Phong(MaKhoa, TenPhong, LoaiPhong, SucChua, NgayTao)
                OUTPUT INSERTED.MaPhong
                VALUES (@MaKhoa, @TenPhong, @LoaiPhong, @SucChua, @NgayTao)
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaKhoa", System.Data.SqlDbType.Int).Value = dto.MaKhoa;
            sqlCommand.Parameters.Add("@TenPhong", System.Data.SqlDbType.NVarChar).Value = dto.TenPhong;
            sqlCommand.Parameters.Add("@LoaiPhong", System.Data.SqlDbType.NVarChar).Value = string.IsNullOrWhiteSpace(dto.LoaiPhong)
                ? DBNull.Value
                : dto.LoaiPhong;
            sqlCommand.Parameters.Add("@SucChua", System.Data.SqlDbType.Int).Value = dto.SucChua;
            sqlCommand.Parameters.Add("@NgayTao", System.Data.SqlDbType.DateTime2).Value = now;

            int maPhong = (int)sqlCommand.ExecuteScalar()!;

            return (maPhong, now);
        }

        public DateTime Update(UnitOfWork uow, UpdatePhongDto dto)
        {
            DateTime now = DateTime.UtcNow;

            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE Phong
                SET MaKhoa = @MaKhoa,
                    TenPhong = @TenPhong,
                    LoaiPhong = @LoaiPhong,
                    SucChua = @SucChua,
                    NgaySua = @NgaySua
                WHERE MaPhong = @MaPhong AND DaXoa = 0
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaPhong", System.Data.SqlDbType.Int).Value = dto.MaPhong;
            sqlCommand.Parameters.Add("@MaKhoa", System.Data.SqlDbType.Int).Value = dto.MaKhoa;
            sqlCommand.Parameters.Add("@TenPhong", System.Data.SqlDbType.NVarChar).Value = dto.TenPhong;
            sqlCommand.Parameters.Add("@LoaiPhong", System.Data.SqlDbType.NVarChar).Value = string.IsNullOrWhiteSpace(dto.LoaiPhong)
                ? DBNull.Value
                : dto.LoaiPhong;
            sqlCommand.Parameters.Add("@SucChua", System.Data.SqlDbType.Int).Value = dto.SucChua;
            sqlCommand.Parameters.Add("@NgaySua", System.Data.SqlDbType.DateTime2).Value = now;

            if (sqlCommand.ExecuteNonQuery() == 0)
            {
                throw new ArgumentException($"Phòng {dto.MaPhong} không tồn tại");
            }

            return now;
        }

        public DateTime Delete(UnitOfWork uow, int maPhong)
        {
            DateTime now = DateTime.UtcNow;

            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE Phong
                SET DaXoa = 1,
                    DaXoaVaoThoiDiem = @DaXoaVaoThoiDiem,
                    NgaySua = @NgaySua
                WHERE MaPhong = @MaPhong AND DaXoa = 0
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaPhong", System.Data.SqlDbType.Int).Value = maPhong;
            sqlCommand.Parameters.Add("@DaXoaVaoThoiDiem", System.Data.SqlDbType.DateTime2).Value = now;
            sqlCommand.Parameters.Add("@NgaySua", System.Data.SqlDbType.DateTime2).Value = now;

            if (sqlCommand.ExecuteNonQuery() == 0)
            {
                throw new ArgumentException($"Phòng {maPhong} không tồn tại");
            }

            return now;
        }
    }
}
