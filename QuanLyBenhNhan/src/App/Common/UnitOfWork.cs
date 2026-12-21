using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.App.Database;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.src.App.Common
{
    internal class UnitOfWork : IDisposable
    {
        public SqlConnection Connection { get; }
        public SqlTransaction Transaction { get; private set; }


        public UnitOfWork()
        {
            Connection = (new DatabaseConnection()).GetConnection();

            Connection.Open();

            Transaction = Connection.BeginTransaction();
        }

        public void Commit()
        {
            Transaction.Commit();
        }

        public void Dispose()
        {
            Transaction.Dispose();
            Connection.Dispose();
        }
    }
}
