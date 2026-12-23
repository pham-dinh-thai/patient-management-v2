using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.src.App.Modules.NguoiDung;
using QuanLyBenhNhan.src.App.Modules.PhanQuyenNguoiDung;
using QuanLyBenhNhan.src.App.Common;

namespace QuanLyBenhNhan.src.App.Modules.XacThucNguoiDung
{
    internal class XacThucNguoiDungRepository
    {
        public NguoiDungModel? GetByTenDangNhap(UnitOfWork uow, string tenDangNhap)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                SELECT MaNguoiDung, HoTenNguoiDung, TenDangNhap, MatKhau, Email,
                       DaXoa, DoiMatKhauLanDauSauKhiDangNhap, MaVaiTro
                FROM NguoiDung
                WHERE TenDangNhap = @TenDangNhap AND DaXoa = 0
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

            return new NguoiDungModel
            {
                MaNguoiDung = reader.GetInt32(reader.GetOrdinal("MaNguoiDung")),
                HoTenNguoiDung = reader.GetString(reader.GetOrdinal("HoTenNguoiDung")),
                TenDangNhap = reader.GetString(reader.GetOrdinal("TenDangNhap")),
                MatKhau = reader.GetString(reader.GetOrdinal("MatKhau")),
                Email = reader.GetString(reader.GetOrdinal("Email")),
                DaXoa = reader.GetBoolean(reader.GetOrdinal("DaXoa")),
                DoiMatKhauLanDauSauKhiDangNhap = reader.GetBoolean(reader.GetOrdinal("DoiMatKhauLanDauSauKhiDangNhap")),
                VaiTro = new VaiTroModel
                {
                    MaVaiTro = reader.GetInt32(reader.GetOrdinal("MaVaiTro"))
                }
            };
        }
    }
}
