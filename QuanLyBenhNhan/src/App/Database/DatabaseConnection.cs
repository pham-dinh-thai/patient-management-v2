using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.App.Database
{
    internal class DatabaseConnection
    {
        public SqlConnection GetConnection()
        {
            string connectionString = @"Server=.\SQLEXPRESS;Database=QuanLyBenhNhan;Integrated Security=True;TrustServerCertificate=True";

            return new SqlConnection(connectionString);
        }
    }
}
