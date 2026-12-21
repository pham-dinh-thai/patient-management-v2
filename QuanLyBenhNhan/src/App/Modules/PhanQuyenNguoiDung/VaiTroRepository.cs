using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.src.App.Modules.PhanQuyenNguoiDung.Dtos;
using QuanLyBenhNhan.src.App.Common;
using System;
using System.Collections.Generic;

namespace QuanLyBenhNhan.src.App.Modules.PhanQuyenNguoiDung
{
    internal class VaiTroRepository
    {
        public List<VaiTroModel> GetAll(UnitOfWork uow)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT MaVaiTro, TenVaiTro, DaXoa, DaXoaVaoThoiDiem, NgayTao, NgaySua
                FROM VaiTro
                WHERE DaXoa = 0
                ORDER BY MaVaiTro DESC
                """,
                uow.Connection,
                uow.Transaction
            );

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            List<VaiTroModel> list = new List<VaiTroModel>();
            while (reader.Read())
            {
                list.Add(new VaiTroModel
                {
                    MaVaiTro = reader.GetInt32(reader.GetOrdinal("MaVaiTro")),
                    TenVaiTro = reader.GetString(reader.GetOrdinal("TenVaiTro")),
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

        public (int MaVaiTro, DateTime NgayTao) Create(UnitOfWork uow, CreateVaiTroDto dto)
        {
            DateTime now = DateTime.UtcNow;

            using SqlCommand sqlCommand = new SqlCommand(
                """
                INSERT INTO VaiTro (TenVaiTro, NgayTao)
                OUTPUT INSERTED.MaVaiTro
                VALUES (@TenVaiTro, @NgayTao)
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@TenVaiTro", System.Data.SqlDbType.NVarChar).Value = dto.TenVaiTro;
            sqlCommand.Parameters.Add("@NgayTao", System.Data.SqlDbType.DateTime2).Value = now;

            int maVaiTro = (int)sqlCommand.ExecuteScalar()!;

            return (maVaiTro, now);
        }

        public DateTime Update(UnitOfWork uow, UpdateVaiTroDto dto)
        {
            DateTime now = DateTime.UtcNow;

            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE VaiTro
                SET TenVaiTro = @TenVaiTro,
                    NgaySua = @NgaySua
                WHERE MaVaiTro = @MaVaiTro AND DaXoa = 0
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaVaiTro", System.Data.SqlDbType.Int).Value = dto.MaVaiTro;
            sqlCommand.Parameters.Add("@TenVaiTro", System.Data.SqlDbType.NVarChar).Value = dto.TenVaiTro;
            sqlCommand.Parameters.Add("@NgaySua", System.Data.SqlDbType.DateTime2).Value = now;

            if (sqlCommand.ExecuteNonQuery() == 0)
            {
                throw new ArgumentException($"Vai trò {dto.MaVaiTro} không tồn tại");
            }

            return now;
        }

        public DateTime Delete(UnitOfWork uow, int maVaiTro)
        {
            DateTime now = DateTime.UtcNow;

            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE VaiTro
                SET DaXoa = 1,
                    DaXoaVaoThoiDiem = @DaXoaVaoThoiDiem,
                    NgaySua = @NgaySua
                WHERE MaVaiTro = @MaVaiTro AND DaXoa = 0
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaVaiTro", System.Data.SqlDbType.Int).Value = maVaiTro;
            sqlCommand.Parameters.Add("@DaXoaVaoThoiDiem", System.Data.SqlDbType.DateTime2).Value = now;
            sqlCommand.Parameters.Add("@NgaySua", System.Data.SqlDbType.DateTime2).Value = now;

            if (sqlCommand.ExecuteNonQuery() == 0)
            {
                throw new ArgumentException($"Vai trò {maVaiTro} không tồn tại");
            }

            return now;
        }
    }
}
