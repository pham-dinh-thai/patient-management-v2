using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.Common;
using QuanLyBenhNhan.Database;
using QuanLyBenhNhan.Modules.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.Modules.NguoiDung
{
    internal class NguoiDungRepository
    {
        readonly DatabaseConnection _databaseConnection;

        public NguoiDungRepository(DatabaseConnection databaseConnection)
        {
            _databaseConnection = databaseConnection;
        }

        public List<NguoiDungModel> GetAll()
        {
            using SqlConnection conn = _databaseConnection.GetConnection();

            conn.Open();

            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT * FROM NguoiDung WHERE DaXoa = 0
                """,
                conn
            );

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            List<NguoiDungModel> list = new List<NguoiDungModel>();
            while (reader.Read())
            {
                list.Add(Map(reader));
            }

            return list;
        }

        public NguoiDungModel? GetByMaNguoiDung(int maNguoiDung)
        {
            using SqlConnection conn = _databaseConnection.GetConnection();

            conn.Open();

            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT * FROM NguoiDung WHERE DaXoa = 0 AND MaNguoiDung = @MaNguoiDung
                """,
                conn
            );

            sqlCommand.Parameters.Add("@MaNguoiDung", System.Data.SqlDbType.Int).Value = maNguoiDung;

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            if (!reader.Read())
            {
                return null;
            }

            return Map(reader);
        }

        public void Create(CreateNguoiDungDto dto)
        {
            using SqlConnection conn = _databaseConnection.GetConnection();

            conn.Open();

            using SqlCommand sqlCommand = new SqlCommand(
                """
                INSERT INTO NguoiDung(HoTenNguoiDung, TenDangNhap, MatKhau, Email, MaVaiTro)
                VALUES (@HoTenNguoiDung, @TenDangNhap, @MatKhau, @Email, @MaVaiTro)
                """, 
                conn
            );

            sqlCommand.Parameters.Add("@HoTenNguoiDung", System.Data.SqlDbType.NVarChar).Value = dto.HoTenNguoiDung;
            sqlCommand.Parameters.Add("@TenDangNhap", System.Data.SqlDbType.NVarChar).Value = dto.TenDangNhap;
            sqlCommand.Parameters.Add("@MatKhau", System.Data.SqlDbType.NVarChar).Value = Sha256PasswordHasher.Hash(dto.MatKhau);
            sqlCommand.Parameters.Add("@Email", System.Data.SqlDbType.NVarChar).Value = dto.Email;
            sqlCommand.Parameters.Add("@MaVaiTro", System.Data.SqlDbType.Int).Value = dto.MaVaiTro;

            sqlCommand.ExecuteNonQuery();
        }

        public void Update(UpdateNguoiDungDto dto)
        {
            NguoiDungModel? nguoiDungModel = GetByMaNguoiDung(dto.MaNguoiDung);

            if (nguoiDungModel is null)
            {
                throw new ArgumentException($"Người dùng {dto.MaNguoiDung} không tồn tại");
            }

            using SqlConnection conn = _databaseConnection.GetConnection();

            conn.Open();

            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE NguoiDung
                SET HoTenNguoiDung = @HoTenNguoiDung,
                    Email = @Email,
                    MaVaiTro = @MaVaiTro,
                    NgaySua = SYSDATETIME()
                WHERE MaNguoiDung = @MaNguoiDung
                """,
                conn
            );

            sqlCommand.Parameters.Add("@MaNguoiDung", System.Data.SqlDbType.Int).Value = nguoiDungModel.MaNguoiDung;
            sqlCommand.Parameters.Add("@HoTenNguoiDung", System.Data.SqlDbType.NVarChar).Value = dto.HoTenNguoiDung;
            sqlCommand.Parameters.Add("@Email", System.Data.SqlDbType.NVarChar).Value = dto.Email;
            sqlCommand.Parameters.Add("@MaVaiTro", System.Data.SqlDbType.Int).Value = dto.MaVaiTro;

            sqlCommand.ExecuteNonQuery();
        }

        public void Delete(int maNguoiDung)
        {
            NguoiDungModel? nguoiDungModel = GetByMaNguoiDung(maNguoiDung);

            if (nguoiDungModel is null)
            {
                throw new ArgumentException($"Người dùng {maNguoiDung} không tồn tại");
            }

            using SqlConnection conn = _databaseConnection.GetConnection();

            conn.Open();

            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE NguoiDung
                SET DaXoa = 1,
                    DaXoaVaoThoiDiem = SYSDATETIME(),
                    NgaySua = SYSDATETIME()
                WHERE MaNguoiDung = @MaNguoiDung
                """,
                conn
            );

            sqlCommand.Parameters.Add("@MaNguoiDung", System.Data.SqlDbType.Int).Value = nguoiDungModel.MaNguoiDung;

            sqlCommand.ExecuteNonQuery();
        }

        private NguoiDungModel Map(SqlDataReader reader)
        {
            return new NguoiDungModel(
                reader.GetInt32(reader.GetOrdinal("MaNguoiDung")),
                reader.GetString(reader.GetOrdinal("HoTenNguoiDung")),
                reader.GetString(reader.GetOrdinal("TenDangNhap")),
                reader.GetString(reader.GetOrdinal("MatKhau")),
                reader.GetString(reader.GetOrdinal("Email")),
                reader.GetBoolean(reader.GetOrdinal("DaXoa")),
                reader.IsDBNull(reader.GetOrdinal("DaXoaVaoThoiDiem")) ? null : reader.GetDateTime(reader.GetOrdinal("DaXoaVaoThoiDiem")),
                reader.GetBoolean(reader.GetOrdinal("DoiMatKhauLanDauSauKhiDangNhap")),
                reader.GetInt32(reader.GetOrdinal("MaVaiTro")),
                reader.GetDateTime(reader.GetOrdinal("NgayTao")),
                reader.IsDBNull(reader.GetOrdinal("NgaySua")) ? null : reader.GetDateTime(reader.GetOrdinal("NgaySua"))
            );
        }
    }
}
