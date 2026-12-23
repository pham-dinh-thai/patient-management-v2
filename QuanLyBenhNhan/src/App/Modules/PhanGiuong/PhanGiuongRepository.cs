using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.src.App.Common;
using System;

namespace QuanLyBenhNhan.src.App.Modules.PhanGiuong
{
    internal class PhanGiuongRepository
    {
        public void Create(UnitOfWork uow, int maDotDieuTri, int maGiuong, DateTime ngayBatDau)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                INSERT INTO PhanGiuong(MaDotDieuTri, MaGiuong, NgayBatDau)
                VALUES(@MaDotDieuTri, @MaGiuong, @NgayBatDau)
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaDotDieuTri", System.Data.SqlDbType.Int).Value = maDotDieuTri;
            sqlCommand.Parameters.Add("@MaGiuong", System.Data.SqlDbType.Int).Value = maGiuong;
            sqlCommand.Parameters.Add("@NgayBatDau", System.Data.SqlDbType.DateTime2).Value = ngayBatDau;
            sqlCommand.ExecuteNonQuery();
        }

        public void KetThucDangMo(UnitOfWork uow, int maDotDieuTri, DateTime ngayKetThuc)
        {
            using SqlCommand sqlCommand = new SqlCommand(
                """
                UPDATE PhanGiuong
                SET NgayKetThuc = @NgayKetThuc,
                    NgaySua = @NgayKetThuc
                WHERE MaDotDieuTri = @MaDotDieuTri AND DaXoa = 0 AND NgayKetThuc IS NULL
                """,
                uow.Connection,
                uow.Transaction
            );

            sqlCommand.Parameters.Add("@MaDotDieuTri", System.Data.SqlDbType.Int).Value = maDotDieuTri;
            sqlCommand.Parameters.Add("@NgayKetThuc", System.Data.SqlDbType.DateTime2).Value = ngayKetThuc;
            sqlCommand.ExecuteNonQuery();
        }
    }
}
