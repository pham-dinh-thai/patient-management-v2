namespace QuanLyBenhNhan.Winforms.Modules.PhieuThuTamUng
{
    partial class QuanLyPhieuThuTamUngUserControl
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
            dataGridViewPhieuThuTamUng = new DataGridView();
            MaPhieuThu = new DataGridViewTextBoxColumn();
            MaDotDieuTri = new DataGridViewTextBoxColumn();
            HoTenBenhNhan = new DataGridViewTextBoxColumn();
            SoTien = new DataGridViewTextBoxColumn();
            HinhThucThanhToan = new DataGridViewTextBoxColumn();
            NgayThu = new DataGridViewTextBoxColumn();
            HoTenNguoiThu = new DataGridViewTextBoxColumn();
            TrangThai = new DataGridViewTextBoxColumn();
            DaHuy = new DataGridViewTextBoxColumn();
            panelButtons = new Panel();
            buttonInPhieuThu = new Button();
            buttonHuyPhieuThu = new Button();
            buttonXemPhieuThu = new Button();
            buttonThemPhieuThu = new Button();
            panelHeader = new Panel();
            panelHeaderLine = new Panel();
            buttonTimKiem = new Button();
            textTimKiem = new TextBox();
            labelTieuDe = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPhieuThuTamUng).BeginInit();
            panelButtons.SuspendLayout();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewPhieuThuTamUng
            // 
            dataGridViewPhieuThuTamUng.AllowUserToAddRows = false;
            dataGridViewPhieuThuTamUng.AllowUserToDeleteRows = false;
            dataGridViewPhieuThuTamUng.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewPhieuThuTamUng.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewPhieuThuTamUng.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewPhieuThuTamUng.Columns.AddRange(new DataGridViewColumn[] {
                MaPhieuThu, MaDotDieuTri, HoTenBenhNhan, SoTien,
                HinhThucThanhToan, NgayThu, HoTenNguoiThu, TrangThai, DaHuy });
            dataGridViewPhieuThuTamUng.Location = new Point(0, 92);
            dataGridViewPhieuThuTamUng.MultiSelect = false;
            dataGridViewPhieuThuTamUng.Name = "dataGridViewPhieuThuTamUng";
            dataGridViewPhieuThuTamUng.ReadOnly = true;
            dataGridViewPhieuThuTamUng.RowHeadersWidth = 51;
            dataGridViewPhieuThuTamUng.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewPhieuThuTamUng.Size = new Size(1041, 568);
            dataGridViewPhieuThuTamUng.TabIndex = 2;
            // 
            // MaPhieuThu
            // 
            MaPhieuThu.HeaderText = "Mã phiếu";
            MaPhieuThu.MinimumWidth = 6;
            MaPhieuThu.Name = "MaPhieuThu";
            MaPhieuThu.ReadOnly = true;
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
            // SoTien
            // 
            SoTien.HeaderText = "Số tiền (đ)";
            SoTien.MinimumWidth = 6;
            SoTien.Name = "SoTien";
            SoTien.ReadOnly = true;
            // 
            // HinhThucThanhToan
            // 
            HinhThucThanhToan.HeaderText = "Hình thức";
            HinhThucThanhToan.MinimumWidth = 6;
            HinhThucThanhToan.Name = "HinhThucThanhToan";
            HinhThucThanhToan.ReadOnly = true;
            // 
            // NgayThu
            // 
            NgayThu.HeaderText = "Ngày thu";
            NgayThu.MinimumWidth = 6;
            NgayThu.Name = "NgayThu";
            NgayThu.ReadOnly = true;
            // 
            // HoTenNguoiThu
            // 
            HoTenNguoiThu.HeaderText = "Người thu";
            HoTenNguoiThu.MinimumWidth = 6;
            HoTenNguoiThu.Name = "HoTenNguoiThu";
            HoTenNguoiThu.ReadOnly = true;
            // 
            // TrangThai
            // 
            TrangThai.HeaderText = "Trạng thái";
            TrangThai.MinimumWidth = 6;
            TrangThai.Name = "TrangThai";
            TrangThai.ReadOnly = true;
            // 
            // DaHuy
            // 
            DaHuy.HeaderText = "DaHuy";
            DaHuy.MinimumWidth = 6;
            DaHuy.Name = "DaHuy";
            DaHuy.ReadOnly = true;
            DaHuy.Visible = false;
            // 
            // panelButtons
            // 
            panelButtons.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            panelButtons.Controls.Add(buttonInPhieuThu);
            panelButtons.Controls.Add(buttonHuyPhieuThu);
            panelButtons.Controls.Add(buttonXemPhieuThu);
            panelButtons.Controls.Add(buttonThemPhieuThu);
            panelButtons.Location = new Point(1041, 92);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(116, 568);
            panelButtons.TabIndex = 1;
            // 
            // buttonHuyPhieuThu
            // 
            buttonHuyPhieuThu.Location = new Point(7, 87);
            buttonHuyPhieuThu.Name = "buttonHuyPhieuThu";
            buttonHuyPhieuThu.Size = new Size(94, 29);
            buttonHuyPhieuThu.TabIndex = 3;
            buttonHuyPhieuThu.Text = "Huỷ phiếu";
            buttonHuyPhieuThu.UseVisualStyleBackColor = true;
            buttonHuyPhieuThu.Click += buttonHuyPhieuThu_Click;
            // 
            // buttonXemPhieuThu
            // 
            buttonXemPhieuThu.Location = new Point(7, 47);
            buttonXemPhieuThu.Name = "buttonXemPhieuThu";
            buttonXemPhieuThu.Size = new Size(94, 29);
            buttonXemPhieuThu.TabIndex = 2;
            buttonXemPhieuThu.Text = "Xem";
            buttonXemPhieuThu.UseVisualStyleBackColor = true;
            buttonXemPhieuThu.Click += buttonXemPhieuThu_Click;
            // 
            // buttonThemPhieuThu
            // 
            buttonThemPhieuThu.Location = new Point(7, 12);
            buttonThemPhieuThu.Name = "buttonThemPhieuThu";
            buttonThemPhieuThu.Size = new Size(94, 29);
            buttonThemPhieuThu.TabIndex = 1;
            buttonThemPhieuThu.Text = "Thêm";
            buttonThemPhieuThu.UseVisualStyleBackColor = true;
            buttonThemPhieuThu.Click += buttonThemPhieuThu_Click;
            // 
            // buttonInPhieuThu
            // 
            buttonInPhieuThu.Location = new Point(7, 127);
            buttonInPhieuThu.Name = "buttonInPhieuThu";
            buttonInPhieuThu.Size = new Size(94, 29);
            buttonInPhieuThu.TabIndex = 4;
            buttonInPhieuThu.Text = "In phiếu";
            buttonInPhieuThu.UseVisualStyleBackColor = true;
            buttonInPhieuThu.Click += buttonInPhieuThu_Click;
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
            textTimKiem.PlaceholderText = "Nhập mã phiếu, mã đợt, tên bệnh nhân, CCCD";
            textTimKiem.Size = new Size(300, 30);
            textTimKiem.TabIndex = 1;
            textTimKiem.KeyDown += textTimKiem_KeyDown;
            // 
            // labelTieuDe
            // 
            labelTieuDe.AutoSize = true;
            labelTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            labelTieuDe.ForeColor = Color.FromArgb(19, 78, 74);
            labelTieuDe.Location = new Point(16, 12);
            labelTieuDe.Name = "labelTieuDe";
            labelTieuDe.Size = new Size(260, 32);
            labelTieuDe.TabIndex = 0;
            labelTieuDe.Text = "Phiếu thu tạm ứng";
            // 
            // QuanLyPhieuThuTamUngUserControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelHeader);
            Controls.Add(panelButtons);
            Controls.Add(dataGridViewPhieuThuTamUng);
            Name = "QuanLyPhieuThuTamUngUserControl";
            Size = new Size(1157, 660);
            ((System.ComponentModel.ISupportInitialize)dataGridViewPhieuThuTamUng).EndInit();
            panelButtons.ResumeLayout(false);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewPhieuThuTamUng;
        private DataGridViewTextBoxColumn MaPhieuThu;
        private DataGridViewTextBoxColumn MaDotDieuTri;
        private DataGridViewTextBoxColumn HoTenBenhNhan;
        private DataGridViewTextBoxColumn SoTien;
        private DataGridViewTextBoxColumn HinhThucThanhToan;
        private DataGridViewTextBoxColumn NgayThu;
        private DataGridViewTextBoxColumn HoTenNguoiThu;
        private DataGridViewTextBoxColumn TrangThai;
        private DataGridViewTextBoxColumn DaHuy;
        private Panel panelButtons;
        private Button buttonInPhieuThu;
        private Button buttonHuyPhieuThu;
        private Button buttonXemPhieuThu;
        private Button buttonThemPhieuThu;
        private Panel panelHeader;
        private Panel panelHeaderLine;
        private Button buttonTimKiem;
        private TextBox textTimKiem;
        private Label labelTieuDe;
    }
}
