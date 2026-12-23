namespace QuanLyBenhNhan.Winforms.Modules.PhanGiuong
{
    partial class QuanLyPhanGiuongUserControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridViewPhanGiuong = new DataGridView();
            MaPhanGiuong = new DataGridViewTextBoxColumn();
            MaDotDieuTri = new DataGridViewTextBoxColumn();
            HoTenBenhNhan = new DataGridViewTextBoxColumn();
            TenKhoa = new DataGridViewTextBoxColumn();
            TenPhong = new DataGridViewTextBoxColumn();
            TenGiuong = new DataGridViewTextBoxColumn();
            NgayBatDau = new DataGridViewTextBoxColumn();
            NgayKetThuc = new DataGridViewTextBoxColumn();
            TrangThai = new DataGridViewTextBoxColumn();
            GhiChu = new DataGridViewTextBoxColumn();
            panelHeader = new Panel();
            panelHeaderLine = new Panel();
            buttonTimKiem = new Button();
            textTimKiem = new TextBox();
            labelTieuDe = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPhanGiuong).BeginInit();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewPhanGiuong
            // 
            dataGridViewPhanGiuong.AllowUserToAddRows = false;
            dataGridViewPhanGiuong.AllowUserToDeleteRows = false;
            dataGridViewPhanGiuong.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewPhanGiuong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewPhanGiuong.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewPhanGiuong.Columns.AddRange(new DataGridViewColumn[] {
                MaPhanGiuong, MaDotDieuTri, HoTenBenhNhan, TenKhoa, TenPhong,
                TenGiuong, NgayBatDau, NgayKetThuc, TrangThai, GhiChu });
            dataGridViewPhanGiuong.Location = new Point(0, 92);
            dataGridViewPhanGiuong.MultiSelect = false;
            dataGridViewPhanGiuong.Name = "dataGridViewPhanGiuong";
            dataGridViewPhanGiuong.ReadOnly = true;
            dataGridViewPhanGiuong.RowHeadersWidth = 51;
            dataGridViewPhanGiuong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewPhanGiuong.Size = new Size(1157, 568);
            dataGridViewPhanGiuong.TabIndex = 2;
            // 
            // MaPhanGiuong
            // 
            MaPhanGiuong.HeaderText = "Mã phân giường";
            MaPhanGiuong.MinimumWidth = 6;
            MaPhanGiuong.Name = "MaPhanGiuong";
            MaPhanGiuong.ReadOnly = true;
            // 
            // MaDotDieuTri
            // 
            MaDotDieuTri.HeaderText = "Đợt điều trị";
            MaDotDieuTri.MinimumWidth = 6;
            MaDotDieuTri.Name = "MaDotDieuTri";
            MaDotDieuTri.ReadOnly = true;
            // 
            // HoTenBenhNhan
            // 
            HoTenBenhNhan.HeaderText = "Bệnh nhân";
            HoTenBenhNhan.MinimumWidth = 6;
            HoTenBenhNhan.Name = "HoTenBenhNhan";
            HoTenBenhNhan.ReadOnly = true;
            // 
            // TenKhoa
            // 
            TenKhoa.HeaderText = "Khoa";
            TenKhoa.MinimumWidth = 6;
            TenKhoa.Name = "TenKhoa";
            TenKhoa.ReadOnly = true;
            // 
            // TenPhong
            // 
            TenPhong.HeaderText = "Phòng";
            TenPhong.MinimumWidth = 6;
            TenPhong.Name = "TenPhong";
            TenPhong.ReadOnly = true;
            // 
            // TenGiuong
            // 
            TenGiuong.HeaderText = "Giường";
            TenGiuong.MinimumWidth = 6;
            TenGiuong.Name = "TenGiuong";
            TenGiuong.ReadOnly = true;
            // 
            // NgayBatDau
            // 
            NgayBatDau.HeaderText = "Ngày bắt đầu";
            NgayBatDau.MinimumWidth = 6;
            NgayBatDau.Name = "NgayBatDau";
            NgayBatDau.ReadOnly = true;
            // 
            // NgayKetThuc
            // 
            NgayKetThuc.HeaderText = "Ngày kết thúc";
            NgayKetThuc.MinimumWidth = 6;
            NgayKetThuc.Name = "NgayKetThuc";
            NgayKetThuc.ReadOnly = true;
            // 
            // TrangThai
            // 
            TrangThai.HeaderText = "Trạng thái";
            TrangThai.MinimumWidth = 6;
            TrangThai.Name = "TrangThai";
            TrangThai.ReadOnly = true;
            // 
            // GhiChu
            // 
            GhiChu.HeaderText = "Ghi chú";
            GhiChu.MinimumWidth = 6;
            GhiChu.Name = "GhiChu";
            GhiChu.ReadOnly = true;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.White;
            panelHeader.Controls.Add(panelHeaderLine);
            panelHeader.Controls.Add(buttonTimKiem);
            panelHeader.Controls.Add(textTimKiem);
            panelHeader.Controls.Add(labelTieuDe);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1157, 92);
            panelHeader.TabIndex = 0;
            // 
            // panelHeaderLine
            // 
            panelHeaderLine.BackColor = Color.FromArgb(221, 229, 227);
            panelHeaderLine.Dock = DockStyle.Bottom;
            panelHeaderLine.Location = new Point(0, 91);
            panelHeaderLine.Name = "panelHeaderLine";
            panelHeaderLine.Size = new Size(1157, 1);
            panelHeaderLine.TabIndex = 3;
            // 
            // buttonTimKiem
            // 
            buttonTimKiem.Location = new Point(326, 52);
            buttonTimKiem.Name = "buttonTimKiem";
            buttonTimKiem.Size = new Size(92, 30);
            buttonTimKiem.TabIndex = 2;
            buttonTimKiem.Text = "Tìm kiếm";
            buttonTimKiem.UseVisualStyleBackColor = true;
            buttonTimKiem.Click += buttonTimKiem_Click;
            // 
            // textTimKiem
            // 
            textTimKiem.BorderStyle = BorderStyle.FixedSingle;
            textTimKiem.Font = new Font("Segoe UI", 10F);
            textTimKiem.Location = new Point(16, 52);
            textTimKiem.Name = "textTimKiem";
            textTimKiem.PlaceholderText = "Nhập mã phân giường, mã đợt, tên bệnh nhân, tên giường";
            textTimKiem.Size = new Size(300, 30);
            textTimKiem.TabIndex = 1;
            // 
            // labelTieuDe
            // 
            labelTieuDe.AutoSize = true;
            labelTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            labelTieuDe.ForeColor = Color.FromArgb(19, 78, 74);
            labelTieuDe.Location = new Point(16, 12);
            labelTieuDe.Name = "labelTieuDe";
            labelTieuDe.Size = new Size(252, 32);
            labelTieuDe.TabIndex = 0;
            labelTieuDe.Text = "Lịch sử phân giường";
            // 
            // QuanLyPhanGiuongUserControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelHeader);
            Controls.Add(dataGridViewPhanGiuong);
            Name = "QuanLyPhanGiuongUserControl";
            Size = new Size(1157, 660);
            ((System.ComponentModel.ISupportInitialize)dataGridViewPhanGiuong).EndInit();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewPhanGiuong;
        private DataGridViewTextBoxColumn MaPhanGiuong;
        private DataGridViewTextBoxColumn MaDotDieuTri;
        private DataGridViewTextBoxColumn HoTenBenhNhan;
        private DataGridViewTextBoxColumn TenKhoa;
        private DataGridViewTextBoxColumn TenPhong;
        private DataGridViewTextBoxColumn TenGiuong;
        private DataGridViewTextBoxColumn NgayBatDau;
        private DataGridViewTextBoxColumn NgayKetThuc;
        private DataGridViewTextBoxColumn TrangThai;
        private DataGridViewTextBoxColumn GhiChu;
        private Panel panelHeader;
        private Panel panelHeaderLine;
        private Button buttonTimKiem;
        private TextBox textTimKiem;
        private Label labelTieuDe;
    }
}
