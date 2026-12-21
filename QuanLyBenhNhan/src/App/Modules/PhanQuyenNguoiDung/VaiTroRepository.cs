using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.App.Modules.PhanQuyenNguoiDung.Dtos;
using QuanLyBenhNhan.src.App.Common;
using System;
using System.Collections.Generic;

namespace QuanLyBenhNhan.App.Modules.PhanQuyenNguoiDung
{
    internal class VaiTroRepository
    {
        public List<VaiTroModel> GetAll(UnitOfWork uow)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT * FROM VaiTro
                WHERE DaXoa = 0
                """,
                uow.Connection,
                uow.Transaction
            );

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            List<VaiTroModel> list = new List<VaiTroModel>();
            while (reader.Read())
            {
                list.Add(Map(reader));
            }

            return list;
        }

        public VaiTroModel? GetByMaVaiTro(UnitOfWork uow, int maVaiTro)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT * FROM VaiTro
                WHERE MaVaiTro = @MaVaiTro AND DaXoa = 0
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaVaiTro", System.Data.SqlDbType.Int).Value = maVaiTro;

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            if (!reader.Read())
            {
                return null;
            }

            return Map(reader);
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
            VaiTroModel? vaiTroModel = GetByMaVaiTro(uow, dto.MaVaiTro);

            if (vaiTroModel is null)
            {
                throw new ArgumentException($"Vai trò {dto.MaVaiTro} không tồn tại");
            }

            DateTime now = DateTime.UtcNow;

            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE VaiTro
                SET TenVaiTro = @TenVaiTro,
                    NgaySua = @NgaySua
                WHERE MaVaiTro = @MaVaiTro
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaVaiTro", System.Data.SqlDbType.Int).Value = vaiTroModel.MaVaiTro;
            sqlCommand.Parameters.Add("@TenVaiTro", System.Data.SqlDbType.NVarChar).Value = dto.TenVaiTro;
            sqlCommand.Parameters.Add("@NgaySua", System.Data.SqlDbType.DateTime2).Value = now;

            sqlCommand.ExecuteNonQuery();

            return now;
        }

        public DateTime Delete(UnitOfWork uow, int maVaiTro)
        {
            VaiTroModel? vaiTroModel = GetByMaVaiTro(uow, maVaiTro);

            if (vaiTroModel is null)
            {
                throw new ArgumentException($"Vai trò {maVaiTro} không tồn tại");
            }

            DateTime now = DateTime.UtcNow;

            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE VaiTro
                SET DaXoa = 1,
                    DaXoaVaoThoiDiem = @DaXoaVaoThoiDiem,
                    NgaySua = @NgaySua
                WHERE MaVaiTro = @MaVaiTro
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaVaiTro", System.Data.SqlDbType.Int).Value = vaiTroModel.MaVaiTro;
            sqlCommand.Parameters.Add("@DaXoaVaoThoiDiem", System.Data.SqlDbType.DateTime2).Value = now;
            sqlCommand.Parameters.Add("@NgaySua", System.Data.SqlDbType.DateTime2).Value = now;

            sqlCommand.ExecuteNonQuery();

            return now;
        }

        private static VaiTroModel Map(SqlDataReader reader)
        {
            return new VaiTroModel
            {
                MaVaiTro = reader.GetInt32(reader.GetOrdinal("MaVaiTro")),
                TenVaiTro = reader.GetString(reader.GetOrdinal("TenVaiTro")),
                DaXoa = reader.GetBoolean(reader.GetOrdinal("DaXoa")),
                DaXoaVaoThoiDiem = reader.IsDBNull(reader.GetOrdinal("DaXoaVaoThoiDiem")) ? null : reader.GetDateTime(reader.GetOrdinal("DaXoaVaoThoiDiem")),
                NgayTao = reader.GetDateTime(reader.GetOrdinal("NgayTao")),
                NgaySua = reader.IsDBNull(reader.GetOrdinal("NgaySua")) ? null : reader.GetDateTime(reader.GetOrdinal("NgaySua"))
            };
        }
    }
}
