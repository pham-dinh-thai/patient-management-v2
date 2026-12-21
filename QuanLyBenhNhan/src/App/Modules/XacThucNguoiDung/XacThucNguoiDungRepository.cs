using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.App.Modules.NguoiDung;
using QuanLyBenhNhan.src.App.Common;

namespace QuanLyBenhNhan.App.Modules.XacThucNguoiDung
{
    internal class XacThucNguoiDungRepository
    {
        public NguoiDungModel? GetByTenDangNhap(UnitOfWork uow, string tenDangNhap)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT * FROM NguoiDung
                WHERE TenDangNhap = @TenDangNhap
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@TenDangNhap", System.Data.SqlDbType.NVarChar).Value = tenDangNhap;

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            if (!reader.Read())
            {
                return null;
            }

            return Map(reader);
        }

        private static NguoiDungModel Map(SqlDataReader reader)
        {
            return new NguoiDungModel
            {
                MaNguoiDung = reader.GetInt32(reader.GetOrdinal("MaNguoiDung")),
                HoTenNguoiDung = reader.GetString(reader.GetOrdinal("HoTenNguoiDung")),
                TenDangNhap = reader.GetString(reader.GetOrdinal("TenDangNhap")),
                MatKhau = reader.GetString(reader.GetOrdinal("MatKhau")),
                Email = reader.GetString(reader.GetOrdinal("Email")),
                DaXoa = reader.GetBoolean(reader.GetOrdinal("DaXoa")),
                DaXoaVaoThoiDiem = reader.IsDBNull(reader.GetOrdinal("DaXoaVaoThoiDiem")) ? null : reader.GetDateTime(reader.GetOrdinal("DaXoaVaoThoiDiem")),
                DoiMatKhauLanDauSauKhiDangNhap = reader.GetBoolean(reader.GetOrdinal("DoiMatKhauLanDauSauKhiDangNhap")),
                MaVaiTro = reader.GetInt32(reader.GetOrdinal("MaVaiTro")),
                NgayTao = reader.GetDateTime(reader.GetOrdinal("NgayTao")),
                NgaySua = reader.IsDBNull(reader.GetOrdinal("NgaySua")) ? null : reader.GetDateTime(reader.GetOrdinal("NgaySua"))
            };
        }
    }
}
