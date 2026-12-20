using QuanLyBenhNhan.App.Modules.NhatKyHoatDong;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QuanLyBenhNhan.src.Winforms.Modules.NhatKyHoatDong
{
    public partial class QuanLyNhatKyHoatDongUserControl : UserControl
    {
        readonly NhatKyHoatDongController _nhatKyHoatDongController = NhatKyHoatDongFactory.CreateController();

        public QuanLyNhatKyHoatDongUserControl()
        {
            InitializeComponent();

            Load += QuanLyNhatKyHoatDongUserControl_Load;

            dataGridViewNhatKy.AutoGenerateColumns = false;

            MaNhatKy.DataPropertyName = "MaNhatKy";
            ThoiDiemXayRa.DataPropertyName = "ThoiDiemXayRa";
            HanhDong.DataPropertyName = "HanhDong";
            TacNhan.DataPropertyName = "TacNhan";
            DoiTuongBiTacDong.DataPropertyName = "DoiTuongBiTacDong";
            Metadata.DataPropertyName = "Metadata";
            DiaChiIp.DataPropertyName = "DiaChiIp";

            dataGridViewNhatKy.DefaultCellStyle.NullValue = "null";
            dataGridViewNhatKy.AllowUserToAddRows = false;
            dataGridViewNhatKy.DataError += (_, e) => e.ThrowException = false;
        }

        private void QuanLyNhatKyHoatDongUserControl_Load(object? sender, EventArgs e)
        {
            if (DesignMode)
            {
                return;
            }

            LoadData();
        }

        private void LoadData()
        {
            dataGridViewNhatKy.DataSource = _nhatKyHoatDongController.GetAll();
        }

        private void panelButtons_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
