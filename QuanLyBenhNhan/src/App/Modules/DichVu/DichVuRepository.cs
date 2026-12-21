using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.App.Modules.DichVu.Dtos;
using QuanLyBenhNhan.src.App.Common;
using System;
using System.Collections.Generic;

namespace QuanLyBenhNhan.App.Modules.DichVu
{
    internal class DichVuRepository
    {
        public List<DichVuModel> GetAll(UnitOfWork uow, string? tuKhoa = null)
        {
            bool coTuKhoa = !string.IsNullOrWhiteSpace(tuKhoa);

            using SqlCommand sqlCommand = new SqlCommand(
                $"""
                SELECT MaDichVu, TenDichVu, NhomDichVu, DonViTinh, DonGia, TrongPhamViBHYT,
                       DaXoa, DaXoaVaoThoiDiem, NgayTao, NgaySua
                FROM DichVu
                WHERE DaXoa = 0
                {(coTuKhoa ? "AND (CAST(MaDichVu AS NVARCHAR(20)) LIKE @TuKhoa OR TenDichVu LIKE @TuKhoa OR NhomDichVu LIKE @TuKhoa)" : "")}
                ORDER BY MaDichVu DESC
                """,
                uow.Connection,
                uow.Transaction
            );

            if (coTuKhoa)
            {
                sqlCommand.Parameters.Add("@TuKhoa", System.Data.SqlDbType.NVarChar).Value = $"%{tuKhoa!.Trim()}%";
            }

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            List<DichVuModel> list = new List<DichVuModel>();
            while (reader.Read())
            {
                list.Add(Map(reader));
            }

            return list;
        }

        public DichVuModel? GetByMaDichVu(UnitOfWork uow, int maDichVu)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT MaDichVu, TenDichVu, NhomDichVu, DonViTinh, DonGia, TrongPhamViBHYT,
                       DaXoa, DaXoaVaoThoiDiem, NgayTao, NgaySua
                FROM DichVu
                WHERE MaDichVu = @MaDichVu AND DaXoa = 0
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaDichVu", System.Data.SqlDbType.Int).Value = maDichVu;

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            if (!reader.Read())
            {
                return null;
            }

            return Map(reader);
        }

        public (int MaDichVu, DateTime NgayTao) Create(UnitOfWork uow, CreateDichVuDto dto)
        {
            DateTime now = DateTime.UtcNow;

            using SqlCommand sqlCommand = new SqlCommand(
                """
                INSERT INTO DichVu(TenDichVu, NhomDichVu, DonViTinh, DonGia, TrongPhamViBHYT, NgayTao)
                OUTPUT INSERTED.MaDichVu
                VALUES (@TenDichVu, @NhomDichVu, @DonViTinh, @DonGia, @TrongPhamViBHYT, @NgayTao)
                """,
                uow.Connection,
                uow.Transaction
            );

            ThemLoaiChuoi(sqlCommand, "@NhomDichVu", dto.NhomDichVu);
            ThemLoaiChuoi(sqlCommand, "@DonViTinh", dto.DonViTinh);
            sqlCommand.Parameters.Add("@TenDichVu", System.Data.SqlDbType.NVarChar).Value = dto.TenDichVu;
            sqlCommand.Parameters.Add("@DonGia", System.Data.SqlDbType.Decimal).Value = dto.DonGia;
            sqlCommand.Parameters.Add("@TrongPhamViBHYT", System.Data.SqlDbType.Bit).Value = dto.TrongPhamViBHYT;
            sqlCommand.Parameters.Add("@NgayTao", System.Data.SqlDbType.DateTime2).Value = now;

            int maDichVu = (int)sqlCommand.ExecuteScalar()!;

            return (maDichVu, now);
        }

        public DateTime Update(UnitOfWork uow, UpdateDichVuDto dto)
        {
            DichVuModel? dichVuModel = GetByMaDichVu(uow, dto.MaDichVu);

            if (dichVuModel is null)
            {
                throw new ArgumentException($"Dịch vụ {dto.MaDichVu} không tồn tại");
            }

            DateTime now = DateTime.UtcNow;

            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE DichVu
                SET TenDichVu = @TenDichVu,
                    NhomDichVu = @NhomDichVu,
                    DonViTinh = @DonViTinh,
                    DonGia = @DonGia,
                    TrongPhamViBHYT = @TrongPhamViBHYT,
                    NgaySua = @NgaySua
                WHERE MaDichVu = @MaDichVu AND DaXoa = 0
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaDichVu", System.Data.SqlDbType.Int).Value = dichVuModel.MaDichVu;
            sqlCommand.Parameters.Add("@TenDichVu", System.Data.SqlDbType.NVarChar).Value = dto.TenDichVu;
            ThemLoaiChuoi(sqlCommand, "@NhomDichVu", dto.NhomDichVu);
            ThemLoaiChuoi(sqlCommand, "@DonViTinh", dto.DonViTinh);
            sqlCommand.Parameters.Add("@DonGia", System.Data.SqlDbType.Decimal).Value = dto.DonGia;
            sqlCommand.Parameters.Add("@TrongPhamViBHYT", System.Data.SqlDbType.Bit).Value = dto.TrongPhamViBHYT;
            sqlCommand.Parameters.Add("@NgaySua", System.Data.SqlDbType.DateTime2).Value = now;

            sqlCommand.ExecuteNonQuery();

            return now;
        }

        public DateTime Delete(UnitOfWork uow, int maDichVu)
        {
            DichVuModel? dichVuModel = GetByMaDichVu(uow, maDichVu);

            if (dichVuModel is null)
            {
                throw new ArgumentException($"Dịch vụ {maDichVu} không tồn tại");
            }

            DateTime now = DateTime.UtcNow;

            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE DichVu
                SET DaXoa = 1,
                    DaXoaVaoThoiDiem = @DaXoaVaoThoiDiem,
                    NgaySua = @NgaySua
                WHERE MaDichVu = @MaDichVu AND DaXoa = 0
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaDichVu", System.Data.SqlDbType.Int).Value = dichVuModel.MaDichVu;
            sqlCommand.Parameters.Add("@DaXoaVaoThoiDiem", System.Data.SqlDbType.DateTime2).Value = now;
            sqlCommand.Parameters.Add("@NgaySua", System.Data.SqlDbType.DateTime2).Value = now;

            sqlCommand.ExecuteNonQuery();

            return now;
        }

        private static void ThemLoaiChuoi(SqlCommand sqlCommand, string tenThamSo, string? giaTri)
        {
            sqlCommand.Parameters.Add(tenThamSo, System.Data.SqlDbType.NVarChar).Value =
                string.IsNullOrWhiteSpace(giaTri) ? DBNull.Value : giaTri;
        }

        private static DichVuModel Map(SqlDataReader reader)
        {
            return new DichVuModel
            {
                MaDichVu = reader.GetInt32(reader.GetOrdinal("MaDichVu")),
                TenDichVu = reader.GetString(reader.GetOrdinal("TenDichVu")),
                NhomDichVu = reader.IsDBNull(reader.GetOrdinal("NhomDichVu")) ? null : reader.GetString(reader.GetOrdinal("NhomDichVu")),
                DonViTinh = reader.IsDBNull(reader.GetOrdinal("DonViTinh")) ? null : reader.GetString(reader.GetOrdinal("DonViTinh")),
                DonGia = reader.GetDecimal(reader.GetOrdinal("DonGia")),
                TrongPhamViBHYT = reader.GetBoolean(reader.GetOrdinal("TrongPhamViBHYT")),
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
