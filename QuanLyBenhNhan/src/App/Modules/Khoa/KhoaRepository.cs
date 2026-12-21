using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.App.Modules.Khoa.Dtos;
using QuanLyBenhNhan.src.App.Common;
using System;
using System.Collections.Generic;

namespace QuanLyBenhNhan.App.Modules.Khoa
{
    internal class KhoaRepository
    {
        public List<KhoaModel> GetAll(UnitOfWork uow, string? tuKhoa = null)
        {
            bool coTuKhoa = !string.IsNullOrWhiteSpace(tuKhoa);

            using SqlCommand sqlCommand = new SqlCommand(
                $"""
                SELECT MaKhoa, TenKhoa, MoTa, DaXoa, DaXoaVaoThoiDiem, NgayTao, NgaySua
                FROM Khoa
                WHERE DaXoa = 0
                {(coTuKhoa ? "AND (CAST(MaKhoa AS NVARCHAR(20)) LIKE @TuKhoa OR TenKhoa LIKE @TuKhoa)" : "")}
                ORDER BY MaKhoa DESC
                """,
                uow.Connection,
                uow.Transaction
            );

            if (coTuKhoa)
            {
                sqlCommand.Parameters.Add("@TuKhoa", System.Data.SqlDbType.NVarChar).Value = $"%{tuKhoa!.Trim()}%";
            }

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            List<KhoaModel> list = new List<KhoaModel>();
            while (reader.Read())
            {
                list.Add(Map(reader));
            }

            return list;
        }

        public KhoaModel? GetByMaKhoa(UnitOfWork uow, int maKhoa)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT MaKhoa, TenKhoa, MoTa, DaXoa, DaXoaVaoThoiDiem, NgayTao, NgaySua
                FROM Khoa
                WHERE MaKhoa = @MaKhoa AND DaXoa = 0
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaKhoa", System.Data.SqlDbType.Int).Value = maKhoa;

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            if (!reader.Read())
            {
                return null;
            }

            return Map(reader);
        }

        public (int MaKhoa, DateTime NgayTao) Create(UnitOfWork uow, CreateKhoaDto dto)
        {
            DateTime now = DateTime.UtcNow;

            using SqlCommand sqlCommand = new SqlCommand(
                """
                INSERT INTO Khoa(TenKhoa, MoTa, NgayTao)
                OUTPUT INSERTED.MaKhoa
                VALUES (@TenKhoa, @MoTa, @NgayTao)
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@TenKhoa", System.Data.SqlDbType.NVarChar).Value = dto.TenKhoa;
            sqlCommand.Parameters.Add("@MoTa", System.Data.SqlDbType.NVarChar).Value = string.IsNullOrWhiteSpace(dto.MoTa)
                ? DBNull.Value
                : dto.MoTa;
            sqlCommand.Parameters.Add("@NgayTao", System.Data.SqlDbType.DateTime2).Value = now;

            int maKhoa = (int)sqlCommand.ExecuteScalar()!;

            return (maKhoa, now);
        }

        public DateTime Update(UnitOfWork uow, UpdateKhoaDto dto)
        {
            DateTime now = DateTime.UtcNow;

            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE Khoa
                SET TenKhoa = @TenKhoa,
                    MoTa = @MoTa,
                    NgaySua = @NgaySua
                WHERE MaKhoa = @MaKhoa AND DaXoa = 0
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaKhoa", System.Data.SqlDbType.Int).Value = dto.MaKhoa;
            sqlCommand.Parameters.Add("@TenKhoa", System.Data.SqlDbType.NVarChar).Value = dto.TenKhoa;
            sqlCommand.Parameters.Add("@MoTa", System.Data.SqlDbType.NVarChar).Value = string.IsNullOrWhiteSpace(dto.MoTa)
                ? DBNull.Value
                : dto.MoTa;
            sqlCommand.Parameters.Add("@NgaySua", System.Data.SqlDbType.DateTime2).Value = now;

            if (sqlCommand.ExecuteNonQuery() == 0)
            {
                throw new ArgumentException($"Khoa {dto.MaKhoa} không tồn tại hoặc đã bị xoá");
            }

            return now;
        }

        public DateTime Delete(UnitOfWork uow, int maKhoa)
        {
            DateTime now = DateTime.UtcNow;

            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE Khoa
                SET DaXoa = 1,
                    DaXoaVaoThoiDiem = @DaXoaVaoThoiDiem,
                    NgaySua = @NgaySua
                WHERE MaKhoa = @MaKhoa AND DaXoa = 0
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaKhoa", System.Data.SqlDbType.Int).Value = maKhoa;
            sqlCommand.Parameters.Add("@DaXoaVaoThoiDiem", System.Data.SqlDbType.DateTime2).Value = now;
            sqlCommand.Parameters.Add("@NgaySua", System.Data.SqlDbType.DateTime2).Value = now;

            if (sqlCommand.ExecuteNonQuery() == 0)
            {
                throw new ArgumentException($"Khoa {maKhoa} không tồn tại hoặc đã bị xoá");
            }

            return now;
        }

        private static KhoaModel Map(SqlDataReader reader)
        {
            return new KhoaModel
            {
                MaKhoa = reader.GetInt32(reader.GetOrdinal("MaKhoa")),
                TenKhoa = reader.GetString(reader.GetOrdinal("TenKhoa")),
                MoTa = reader.IsDBNull(reader.GetOrdinal("MoTa")) ? null : reader.GetString(reader.GetOrdinal("MoTa")),
                DaXoa = reader.GetBoolean(reader.GetOrdinal("DaXoa")),
                DaXoaVaoThoiDiem = reader.IsDBNull(reader.GetOrdinal("DaXoaVaoThoiDiem"))
                    ? null
                    : reader.GetDateTime(reader.GetOrdinal("DaXoaVaoThoiDiem")),
                NgayTao = reader.GetDateTime(reader.GetOrdinal("NgayTao")),
                NgaySua = reader.IsDBNull(reader.GetOrdinal("NgaySua")) ? null : reader.GetDateTime(reader.GetOrdinal("NgaySua"))
            };
        }
    }
}
