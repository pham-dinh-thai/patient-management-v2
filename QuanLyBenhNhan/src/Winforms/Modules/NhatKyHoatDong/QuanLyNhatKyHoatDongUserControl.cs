using QuanLyBenhNhan.src.App.Modules.NhatKyHoatDong;
using QuanLyBenhNhan.Winforms.Modules.NhatKyHoatDong.ReadModels;
using System.Linq;
using System;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Modules.NhatKyHoatDong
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

            LoadData(null);
        }

        private void LoadData(string? tuKhoa)
        {
            dataGridViewNhatKy.DataSource = _nhatKyHoatDongController.GetAll(tuKhoa).Select(x => x.ToQuanLyNhatKyHoatDongReadModel()).ToList();
        }

        private void panelButtons_Paint(object sender, PaintEventArgs e)
        {

        }

        private void buttonTimKiem_Click(object sender, EventArgs e)
        {
            LoadData(textTimKiem.Text.Trim());
        }
    }
}
