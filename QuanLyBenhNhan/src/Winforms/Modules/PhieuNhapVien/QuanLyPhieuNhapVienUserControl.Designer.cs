namespace QuanLyBenhNhan.Winforms.Modules.PhieuNhapVien
{
    partial class QuanLyPhieuNhapVienUserControl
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
            dataGridViewPhieuNhapVien = new DataGridView();
            MaPhieuNhapVien = new DataGridViewTextBoxColumn();
            NgayNhapVien = new DataGridViewTextBoxColumn();
            HoTenBenhNhan = new DataGridViewTextBoxColumn();
            TenLoaiDoiTuong = new DataGridViewTextBoxColumn();
            TenPhong = new DataGridViewTextBoxColumn();
            TenGiuong = new DataGridViewTextBoxColumn();
            HoTenBacSi = new DataGridViewTextBoxColumn();
            panelButtons = new Panel();
            buttonXoaPhieuNhapVien = new Button();
            buttonSuaPhieuNhapVien = new Button();
            buttonThemPhieuNhapVien = new Button();
            panelHeader = new Panel();
            panelHeaderLine = new Panel();
            buttonTimKiem = new Button();
            textTimKiem = new TextBox();
            labelTieuDe = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPhieuNhapVien).BeginInit();
            panelButtons.SuspendLayout();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewPhieuNhapVien
            // 
            dataGridViewPhieuNhapVien.AllowUserToAddRows = false;
            dataGridViewPhieuNhapVien.AllowUserToDeleteRows = false;
            dataGridViewPhieuNhapVien.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewPhieuNhapVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewPhieuNhapVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewPhieuNhapVien.Columns.AddRange(new DataGridViewColumn[] {
                MaPhieuNhapVien, NgayNhapVien, HoTenBenhNhan, TenLoaiDoiTuong,
                TenPhong, TenGiuong, HoTenBacSi });
            dataGridViewPhieuNhapVien.Location = new Point(0, 92);
            dataGridViewPhieuNhapVien.MultiSelect = false;
            dataGridViewPhieuNhapVien.Name = "dataGridViewPhieuNhapVien";
            dataGridViewPhieuNhapVien.ReadOnly = true;
            dataGridViewPhieuNhapVien.RowHeadersWidth = 51;
            dataGridViewPhieuNhapVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewPhieuNhapVien.Size = new Size(1041, 568);
            dataGridViewPhieuNhapVien.TabIndex = 2;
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
            // HoTenBenhNhan
            // 
            HoTenBenhNhan.HeaderText = "Bệnh nhân";
            HoTenBenhNhan.MinimumWidth = 6;
            HoTenBenhNhan.Name = "HoTenBenhNhan";
            HoTenBenhNhan.ReadOnly = true;
            // 
            // TenLoaiDoiTuong
            // 
            TenLoaiDoiTuong.HeaderText = "Đối tượng thanh toán";
            TenLoaiDoiTuong.MinimumWidth = 6;
            TenLoaiDoiTuong.Name = "TenLoaiDoiTuong";
            TenLoaiDoiTuong.ReadOnly = true;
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
            // HoTenBacSi
            // 
            HoTenBacSi.HeaderText = "Bác sĩ";
            HoTenBacSi.MinimumWidth = 6;
            HoTenBacSi.Name = "HoTenBacSi";
            HoTenBacSi.ReadOnly = true;
            // 
            // panelButtons
            // 
            panelButtons.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            panelButtons.Controls.Add(buttonXoaPhieuNhapVien);
            panelButtons.Controls.Add(buttonSuaPhieuNhapVien);
            panelButtons.Controls.Add(buttonThemPhieuNhapVien);
            panelButtons.Location = new Point(1041, 92);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(116, 568);
            panelButtons.TabIndex = 1;
            // 
            // buttonXoaPhieuNhapVien
            // 
            buttonXoaPhieuNhapVien.Location = new Point(7, 82);
            buttonXoaPhieuNhapVien.Name = "buttonXoaPhieuNhapVien";
            buttonXoaPhieuNhapVien.Size = new Size(94, 29);
            buttonXoaPhieuNhapVien.TabIndex = 3;
            buttonXoaPhieuNhapVien.Text = "Xoá";
            buttonXoaPhieuNhapVien.UseVisualStyleBackColor = true;
            buttonXoaPhieuNhapVien.Click += buttonXoaPhieuNhapVien_Click;
            // 
            // buttonSuaPhieuNhapVien
            // 
            buttonSuaPhieuNhapVien.Location = new Point(7, 47);
            buttonSuaPhieuNhapVien.Name = "buttonSuaPhieuNhapVien";
            buttonSuaPhieuNhapVien.Size = new Size(94, 29);
            buttonSuaPhieuNhapVien.TabIndex = 2;
            buttonSuaPhieuNhapVien.Text = "Sửa";
            buttonSuaPhieuNhapVien.UseVisualStyleBackColor = true;
            buttonSuaPhieuNhapVien.Click += buttonSuaPhieuNhapVien_Click;
            // 
            // buttonThemPhieuNhapVien
            // 
            buttonThemPhieuNhapVien.Location = new Point(7, 12);
            buttonThemPhieuNhapVien.Name = "buttonThemPhieuNhapVien";
            buttonThemPhieuNhapVien.Size = new Size(94, 29);
            buttonThemPhieuNhapVien.TabIndex = 1;
            buttonThemPhieuNhapVien.Text = "Thêm";
            buttonThemPhieuNhapVien.UseVisualStyleBackColor = true;
            buttonThemPhieuNhapVien.Click += buttonThemPhieuNhapVien_Click;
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
            textTimKiem.PlaceholderText = "Nhập mã phiếu, tên bệnh nhân, tên giường";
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
            labelTieuDe.Text = "Phiếu nhập viện";
            // 
            // QuanLyPhieuNhapVienUserControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelHeader);
            Controls.Add(panelButtons);
            Controls.Add(dataGridViewPhieuNhapVien);
            Name = "QuanLyPhieuNhapVienUserControl";
            Size = new Size(1157, 660);
            ((System.ComponentModel.ISupportInitialize)dataGridViewPhieuNhapVien).EndInit();
            panelButtons.ResumeLayout(false);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewPhieuNhapVien;
        private DataGridViewTextBoxColumn MaPhieuNhapVien;
        private DataGridViewTextBoxColumn NgayNhapVien;
        private DataGridViewTextBoxColumn HoTenBenhNhan;
        private DataGridViewTextBoxColumn TenLoaiDoiTuong;
        private DataGridViewTextBoxColumn TenPhong;
        private DataGridViewTextBoxColumn TenGiuong;
        private DataGridViewTextBoxColumn HoTenBacSi;
        private Panel panelButtons;
        private Button buttonXoaPhieuNhapVien;
        private Button buttonSuaPhieuNhapVien;
        private Button buttonThemPhieuNhapVien;
        private Panel panelHeader;
        private Panel panelHeaderLine;
        private Button buttonTimKiem;
        private TextBox textTimKiem;
        private Label labelTieuDe;
    }
}
