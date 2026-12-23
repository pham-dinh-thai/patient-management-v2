namespace QuanLyBenhNhan.Winforms.Modules.Giuong
{
    partial class TinhTrangGiuongUserControl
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
            dataGridViewGiuong = new DataGridView();
            TenKhoa = new DataGridViewTextBoxColumn();
            TenPhong = new DataGridViewTextBoxColumn();
            TenGiuong = new DataGridViewTextBoxColumn();
            LoaiGiuong = new DataGridViewTextBoxColumn();
            TinhTrang = new DataGridViewTextBoxColumn();
            HoTenBenhNhan = new DataGridViewTextBoxColumn();
            MaPhieuNhapVien = new DataGridViewTextBoxColumn();
            NgayNhapVien = new DataGridViewTextBoxColumn();
            panelHeader = new Panel();
            panelHeaderLine = new Panel();
            buttonTimKiem = new Button();
            comboTinhTrang = new ComboBox();
            textTimKiem = new TextBox();
            labelTieuDe = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewGiuong).BeginInit();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewGiuong
            // 
            dataGridViewGiuong.AllowUserToAddRows = false;
            dataGridViewGiuong.AllowUserToDeleteRows = false;
            dataGridViewGiuong.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewGiuong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewGiuong.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewGiuong.Columns.AddRange(new DataGridViewColumn[] { TenKhoa, TenPhong, TenGiuong, LoaiGiuong, TinhTrang, HoTenBenhNhan, MaPhieuNhapVien, NgayNhapVien });
            dataGridViewGiuong.Location = new Point(0, 118);
            dataGridViewGiuong.MultiSelect = false;
            dataGridViewGiuong.Name = "dataGridViewGiuong";
            dataGridViewGiuong.ReadOnly = true;
            dataGridViewGiuong.RowHeadersWidth = 51;
            dataGridViewGiuong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewGiuong.Size = new Size(1157, 542);
            dataGridViewGiuong.TabIndex = 1;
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
            // LoaiGiuong
            // 
            LoaiGiuong.HeaderText = "Loại giường";
            LoaiGiuong.MinimumWidth = 6;
            LoaiGiuong.Name = "LoaiGiuong";
            LoaiGiuong.ReadOnly = true;
            // 
            // TinhTrang
            // 
            TinhTrang.HeaderText = "Tình trạng";
            TinhTrang.MinimumWidth = 6;
            TinhTrang.Name = "TinhTrang";
            TinhTrang.ReadOnly = true;
            // 
            // HoTenBenhNhan
            // 
            HoTenBenhNhan.HeaderText = "Bệnh nhân";
            HoTenBenhNhan.MinimumWidth = 6;
            HoTenBenhNhan.Name = "HoTenBenhNhan";
            HoTenBenhNhan.ReadOnly = true;
            // 
            // MaPhieuNhapVien
            // 
            MaPhieuNhapVien.HeaderText = "Mã phiếu";
            MaPhieuNhapVien.MinimumWidth = 6;
            MaPhieuNhapVien.Name = "MaPhieuNhapVien";
            MaPhieuNhapVien.ReadOnly = true;
            // 
            // NgayNhapVien
            // 
            NgayNhapVien.HeaderText = "Ngày nhập viện";
            NgayNhapVien.MinimumWidth = 6;
            NgayNhapVien.Name = "NgayNhapVien";
            NgayNhapVien.ReadOnly = true;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.White;
            panelHeader.Controls.Add(panelHeaderLine);
            panelHeader.Controls.Add(buttonTimKiem);
            panelHeader.Controls.Add(comboTinhTrang);
            panelHeader.Controls.Add(textTimKiem);
            panelHeader.Controls.Add(labelTieuDe);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1157, 118);
            panelHeader.TabIndex = 0;
            // 
            // panelHeaderLine
            // 
            panelHeaderLine.BackColor = Color.FromArgb(221, 229, 227);
            panelHeaderLine.Dock = DockStyle.Bottom;
            panelHeaderLine.Location = new Point(0, 117);
            panelHeaderLine.Name = "panelHeaderLine";
            panelHeaderLine.Size = new Size(1157, 1);
            panelHeaderLine.TabIndex = 4;
            // 
            // buttonTimKiem
            // 
            buttonTimKiem.Location = new Point(444, 52);
            buttonTimKiem.Name = "buttonTimKiem";
            buttonTimKiem.Size = new Size(92, 30);
            buttonTimKiem.TabIndex = 3;
            buttonTimKiem.Text = "Tìm kiếm";
            buttonTimKiem.UseVisualStyleBackColor = true;
            buttonTimKiem.Click += buttonTimKiem_Click;
            // 
            // comboTinhTrang
            // 
            comboTinhTrang.DropDownStyle = ComboBoxStyle.DropDownList;
            comboTinhTrang.Font = new Font("Segoe UI", 10F);
            comboTinhTrang.Items.AddRange(new object[] { "Tất cả", "Trống", "Đang dùng", "Bảo trì" });
            comboTinhTrang.Location = new Point(308, 52);
            comboTinhTrang.Name = "comboTinhTrang";
            comboTinhTrang.Size = new Size(126, 31);
            comboTinhTrang.TabIndex = 2;
            // 
            // textTimKiem
            // 
            textTimKiem.BorderStyle = BorderStyle.FixedSingle;
            textTimKiem.Font = new Font("Segoe UI", 10F);
            textTimKiem.Location = new Point(16, 52);
            textTimKiem.Name = "textTimKiem";
            textTimKiem.PlaceholderText = "Nhập khoa, phòng, tên giường, tên bệnh nhân";
            textTimKiem.Size = new Size(280, 30);
            textTimKiem.TabIndex = 1;
            // 
            // labelTieuDe
            // 
            labelTieuDe.AutoSize = true;
            labelTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            labelTieuDe.ForeColor = Color.FromArgb(19, 78, 74);
            labelTieuDe.Location = new Point(16, 12);
            labelTieuDe.Name = "labelTieuDe";
            labelTieuDe.Size = new Size(223, 32);
            labelTieuDe.TabIndex = 0;
            labelTieuDe.Text = "Tình trạng giường";
            // 
            // TinhTrangGiuongUserControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelHeader);
            Controls.Add(dataGridViewGiuong);
            Name = "TinhTrangGiuongUserControl";
            Size = new Size(1157, 660);
            ((System.ComponentModel.ISupportInitialize)dataGridViewGiuong).EndInit();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewGiuong;
        private DataGridViewTextBoxColumn TenKhoa;
        private DataGridViewTextBoxColumn TenPhong;
        private DataGridViewTextBoxColumn TenGiuong;
        private DataGridViewTextBoxColumn LoaiGiuong;
        private DataGridViewTextBoxColumn TinhTrang;
        private DataGridViewTextBoxColumn HoTenBenhNhan;
        private DataGridViewTextBoxColumn MaPhieuNhapVien;
        private DataGridViewTextBoxColumn NgayNhapVien;
        private Panel panelHeader;
        private Panel panelHeaderLine;
        private Button buttonTimKiem;
        private ComboBox comboTinhTrang;
        private TextBox textTimKiem;
        private Label labelTieuDe;
    }
}
