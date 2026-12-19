using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.App.Database;
using QuanLyBenhNhan.App.Modules.PhanQuyenNguoiDung.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.App.Modules.PhanQuyenNguoiDung
{
    internal class VaiTroRepository
    {
        readonly DatabaseConnection _databaseConnection;

        public VaiTroRepository(DatabaseConnection databaseConnection)
        {
            _databaseConnection = databaseConnection;
        }

        public List<VaiTroModel> GetAll()
        {
            using SqlConnection conn = _databaseConnection.GetConnection();

            conn.Open();

            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT * FROM VaiTro
                WHERE DaXoa = 0
                """,
                conn
            );

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            List<VaiTroModel> list = new List<VaiTroModel>();
            while (reader.Read())
            {
                list.Add(Map(reader));
            }

            return list;
        }

        public VaiTroModel? GetByMaVaiTro(int maVaiTro)
        {
            using SqlConnection conn = _databaseConnection.GetConnection();

            conn.Open();

            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT * FROM VaiTro
                WHERE MaVaiTro = @MaVaiTro AND DaXoa = 0
                """,
                conn
            );

            sqlCommand.Parameters.Add("@MaVaiTro", System.Data.SqlDbType.Int).Value = maVaiTro;

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            if (!reader.Read())
            {
                return null;
            }

            return Map(reader);
        }

        public void Create(CreateVaiTroDto dto)
        {
            using SqlConnection conn = _databaseConnection.GetConnection();

            conn.Open();

            using SqlCommand sqlCommand = new SqlCommand(
                """
                INSERT INTO VaiTro (TenVaiTro)
                VALUES (@TenVaiTro)
                """, 
                conn
            );

            sqlCommand.Parameters.Add("@TenVaiTro", System.Data.SqlDbType.NVarChar).Value = dto.TenVaiTro;

            sqlCommand.ExecuteNonQuery();
        }

        public void Update(UpdateVaiTroDto dto)
        {
            VaiTroModel? vaiTroModel = GetByMaVaiTro(dto.MaVaiTro);

            if (vaiTroModel is null)
            {
                throw new ArgumentException($"Vai trò {dto.MaVaiTro} không tồn tại");
            }

            using SqlConnection conn = _databaseConnection.GetConnection();

            conn.Open();

            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE VaiTro
                SET TenVaiTro = @TenVaiTro,
                    NgaySua = SYSDATETIME()
                WHERE MaVaiTro = @MaVaiTro
                """,
                conn
            );

            sqlCommand.Parameters.Add("@MaVaiTro", System.Data.SqlDbType.Int).Value = vaiTroModel.MaVaiTro;
            sqlCommand.Parameters.Add("@TenVaiTro", System.Data.SqlDbType.NVarChar).Value = dto.TenVaiTro;

            sqlCommand.ExecuteNonQuery();
        }

        public void Delete(int maVaiTro)
        {
            VaiTroModel? vaiTroModel = GetByMaVaiTro(maVaiTro);

            if (vaiTroModel is null)
            {
                throw new ArgumentException($"Vai trò {maVaiTro} không tồn tại");
            }

            using SqlConnection conn = _databaseConnection.GetConnection();

            conn.Open();

            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE VaiTro
                SET DaXoa = 1,
                    DaXoaVaoThoiDiem = SYSDATETIME(),
                    NgaySua = SYSDATETIME()
                WHERE MaVaiTro = @MaVaiTro
                """,
                conn
            );

            sqlCommand.Parameters.Add("@MaVaiTro", System.Data.SqlDbType.Int).Value = vaiTroModel.MaVaiTro;

            sqlCommand.ExecuteNonQuery();
        }

        private VaiTroModel Map(SqlDataReader reader)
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
