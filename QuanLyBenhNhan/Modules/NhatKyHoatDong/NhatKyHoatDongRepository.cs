using QuanLyBenhNhan.Database;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.Modules.NhatKyHoatDong
{
    internal class NhatKyHoatDongRepository
    {
        readonly DatabaseConnection _databaseConnection; 

        public NhatKyHoatDongRepository(DatabaseConnection databaseConnection)
        {
            _databaseConnection = databaseConnection;
        }
    }
}
