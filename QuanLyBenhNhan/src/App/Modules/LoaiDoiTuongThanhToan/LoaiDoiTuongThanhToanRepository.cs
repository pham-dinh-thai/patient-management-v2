using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.App.Modules.LoaiDoiTuongThanhToan.Dtos;
using QuanLyBenhNhan.src.App.Common;
using System;
using System.Collections.Generic;

namespace QuanLyBenhNhan.App.Modules.LoaiDoiTuongThanhToan
{
    internal class LoaiDoiTuongThanhToanRepository
    {
        public List<LoaiDoiTuongThanhToanModel> GetAll(UnitOfWork uow, string? tuKhoa = null)
        {
            bool coTuKhoa = !string.IsNullOrWhiteSpace(tuKhoa);

            using SqlCommand sqlCommand = new SqlCommand(
                $"""
                SELECT MaLoai, TenLoai, TyLeHuong, LaBHYT, MoTa,
                       DaXoa, DaXoaVaoThoiDiem, NgayTao, NgaySua
                FROM LoaiDoiTuongThanhToan
                WHERE DaXoa = 0
                {(coTuKhoa ? "AND (CAST(MaLoai AS NVARCHAR(20)) LIKE @TuKhoa OR TenLoai LIKE @TuKhoa)" : "")}
                ORDER BY MaLoai DESC
                """,
                uow.Connection,
                uow.Transaction
            );

            if (coTuKhoa)
            {
                sqlCommand.Parameters.Add("@TuKhoa", System.Data.SqlDbType.NVarChar).Value = $"%{tuKhoa!.Trim()}%";
            }

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            List<LoaiDoiTuongThanhToanModel> list = new List<LoaiDoiTuongThanhToanModel>();
            while (reader.Read())
            {
                list.Add(Map(reader));
            }

            return list;
        }

        public LoaiDoiTuongThanhToanModel? GetByMaLoai(UnitOfWork uow, int maLoai)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT MaLoai, TenLoai, TyLeHuong, LaBHYT, MoTa,
                       DaXoa, DaXoaVaoThoiDiem, NgayTao, NgaySua
                FROM LoaiDoiTuongThanhToan
                WHERE MaLoai = @MaLoai AND DaXoa = 0
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaLoai", System.Data.SqlDbType.Int).Value = maLoai;

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            if (!reader.Read())
            {
                return null;
            }

            return Map(reader);
        }

        public (int MaLoai, DateTime NgayTao) Create(UnitOfWork uow, CreateLoaiDoiTuongThanhToanDto dto)
        {
            KiemTraTrungTen(uow, dto.TenLoai, 0);

            DateTime now = DateTime.UtcNow;

            using SqlCommand sqlCommand = new SqlCommand(
                """
                INSERT INTO LoaiDoiTuongThanhToan(TenLoai, TyLeHuong, LaBHYT, MoTa, NgayTao)
                OUTPUT INSERTED.MaLoai
                VALUES (@TenLoai, @TyLeHuong, @LaBHYT, @MoTa, @NgayTao)
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@TenLoai", System.Data.SqlDbType.NVarChar).Value = dto.TenLoai;
            sqlCommand.Parameters.Add("@TyLeHuong", System.Data.SqlDbType.Decimal).Value = dto.TyLeHuong;
            sqlCommand.Parameters.Add("@LaBHYT", System.Data.SqlDbType.Bit).Value = dto.LaBHYT;
            sqlCommand.Parameters.Add("@MoTa", System.Data.SqlDbType.NVarChar).Value = string.IsNullOrWhiteSpace(dto.MoTa)
                ? DBNull.Value
                : dto.MoTa;
            sqlCommand.Parameters.Add("@NgayTao", System.Data.SqlDbType.DateTime2).Value = now;

            int maLoai = (int)sqlCommand.ExecuteScalar()!;

            return (maLoai, now);
        }

        public DateTime Update(UnitOfWork uow, UpdateLoaiDoiTuongThanhToanDto dto)
        {
            LoaiDoiTuongThanhToanModel? loaiModel = GetByMaLoai(uow, dto.MaLoai);

            if (loaiModel is null)
            {
                throw new ArgumentException($"Loại đối tượng thanh toán {dto.MaLoai} không tồn tại");
            }

            KiemTraTrungTen(uow, dto.TenLoai, dto.MaLoai);

            DateTime now = DateTime.UtcNow;

            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE LoaiDoiTuongThanhToan
                SET TenLoai = @TenLoai,
                    TyLeHuong = @TyLeHuong,
                    LaBHYT = @LaBHYT,
                    MoTa = @MoTa,
                    NgaySua = @NgaySua
                WHERE MaLoai = @MaLoai AND DaXoa = 0
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaLoai", System.Data.SqlDbType.Int).Value = loaiModel.MaLoai;
            sqlCommand.Parameters.Add("@TenLoai", System.Data.SqlDbType.NVarChar).Value = dto.TenLoai;
            sqlCommand.Parameters.Add("@TyLeHuong", System.Data.SqlDbType.Decimal).Value = dto.TyLeHuong;
            sqlCommand.Parameters.Add("@LaBHYT", System.Data.SqlDbType.Bit).Value = dto.LaBHYT;
            sqlCommand.Parameters.Add("@MoTa", System.Data.SqlDbType.NVarChar).Value = string.IsNullOrWhiteSpace(dto.MoTa)
                ? DBNull.Value
                : dto.MoTa;
            sqlCommand.Parameters.Add("@NgaySua", System.Data.SqlDbType.DateTime2).Value = now;

            sqlCommand.ExecuteNonQuery();

            return now;
        }

        public DateTime Delete(UnitOfWork uow, int maLoai)
        {
            LoaiDoiTuongThanhToanModel? loaiModel = GetByMaLoai(uow, maLoai);

            if (loaiModel is null)
            {
                throw new ArgumentException($"Loại đối tượng thanh toán {maLoai} không tồn tại");
            }

            DateTime now = DateTime.UtcNow;

            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE LoaiDoiTuongThanhToan
                SET DaXoa = 1,
                    DaXoaVaoThoiDiem = @DaXoaVaoThoiDiem,
                    NgaySua = @NgaySua
                WHERE MaLoai = @MaLoai AND DaXoa = 0
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaLoai", System.Data.SqlDbType.Int).Value = loaiModel.MaLoai;
            sqlCommand.Parameters.Add("@DaXoaVaoThoiDiem", System.Data.SqlDbType.DateTime2).Value = now;
            sqlCommand.Parameters.Add("@NgaySua", System.Data.SqlDbType.DateTime2).Value = now;

            sqlCommand.ExecuteNonQuery();

            return now;
        }

        private static void KiemTraTrungTen(UnitOfWork uow, string tenLoai, int maLoaiLoaiTru)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT COUNT(1) FROM LoaiDoiTuongThanhToan
                WHERE TenLoai = @TenLoai AND DaXoa = 0 AND MaLoai <> @MaLoaiLoaiTru
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@TenLoai", System.Data.SqlDbType.NVarChar).Value = tenLoai;
            sqlCommand.Parameters.Add("@MaLoaiLoaiTru", System.Data.SqlDbType.Int).Value = maLoaiLoaiTru;

            if ((int)sqlCommand.ExecuteScalar()! > 0)
            {
                throw new ArgumentException($"Loại đối tượng thanh toán \"{tenLoai}\" đã tồn tại");
            }
        }

        private static LoaiDoiTuongThanhToanModel Map(SqlDataReader reader)
        {
            return new LoaiDoiTuongThanhToanModel
            {
                MaLoai = reader.GetInt32(reader.GetOrdinal("MaLoai")),
                TenLoai = reader.GetString(reader.GetOrdinal("TenLoai")),
                TyLeHuong = reader.GetDecimal(reader.GetOrdinal("TyLeHuong")),
                LaBHYT = reader.GetBoolean(reader.GetOrdinal("LaBHYT")),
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
