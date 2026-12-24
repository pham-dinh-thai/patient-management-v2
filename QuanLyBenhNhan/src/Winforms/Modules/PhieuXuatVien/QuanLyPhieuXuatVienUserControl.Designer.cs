namespace QuanLyBenhNhan.Winforms.Modules.PhieuXuatVien
{
    partial class QuanLyPhieuXuatVienUserControl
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
            dataGridViewPhieuXuatVien = new DataGridView();
            MaPhieuXuatVien = new DataGridViewTextBoxColumn();
            MaDotDieuTri = new DataGridViewTextBoxColumn();
            HoTenBenhNhan = new DataGridViewTextBoxColumn();
            NgayXuatVien = new DataGridViewTextBoxColumn();
            HinhThucRaVien = new DataGridViewTextBoxColumn();
            ChanDoanRaVien = new DataGridViewTextBoxColumn();
            TinhTrangRaVien = new DataGridViewTextBoxColumn();
            HoTenBacSi = new DataGridViewTextBoxColumn();
            DaHuy = new DataGridViewTextBoxColumn();
            panelButtons = new Panel();
            buttonInPhieuXuatVien = new Button();
            buttonXoaPhieuXuatVien = new Button();
            buttonXemPhieuXuatVien = new Button();
            buttonThemPhieuXuatVien = new Button();
            panelHeader = new Panel();
            panelHeaderLine = new Panel();
            buttonTimKiem = new Button();
            textTimKiem = new TextBox();
            labelTieuDe = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPhieuXuatVien).BeginInit();
            panelButtons.SuspendLayout();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewPhieuXuatVien
            // 
            dataGridViewPhieuXuatVien.AllowUserToAddRows = false;
            dataGridViewPhieuXuatVien.AllowUserToDeleteRows = false;
            dataGridViewPhieuXuatVien.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewPhieuXuatVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewPhieuXuatVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewPhieuXuatVien.Columns.AddRange(new DataGridViewColumn[] {
                MaPhieuXuatVien, MaDotDieuTri, HoTenBenhNhan, NgayXuatVien,
                HinhThucRaVien, ChanDoanRaVien, TinhTrangRaVien, HoTenBacSi, DaHuy });
            dataGridViewPhieuXuatVien.Location = new Point(0, 92);
            dataGridViewPhieuXuatVien.MultiSelect = false;
            dataGridViewPhieuXuatVien.Name = "dataGridViewPhieuXuatVien";
            dataGridViewPhieuXuatVien.ReadOnly = true;
            dataGridViewPhieuXuatVien.RowHeadersWidth = 51;
            dataGridViewPhieuXuatVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewPhieuXuatVien.Size = new Size(1041, 568);
            dataGridViewPhieuXuatVien.TabIndex = 2;
            // 
            // MaPhieuXuatVien
            // 
            MaPhieuXuatVien.HeaderText = "Mã phiếu";
            MaPhieuXuatVien.MinimumWidth = 6;
            MaPhieuXuatVien.Name = "MaPhieuXuatVien";
            MaPhieuXuatVien.ReadOnly = true;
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
            // NgayXuatVien
            // 
            NgayXuatVien.HeaderText = "Ngày xuất viện";
            NgayXuatVien.MinimumWidth = 6;
            NgayXuatVien.Name = "NgayXuatVien";
            NgayXuatVien.ReadOnly = true;
            // 
            // HinhThucRaVien
            // 
            HinhThucRaVien.HeaderText = "Hình thức ra viện";
            HinhThucRaVien.MinimumWidth = 6;
            HinhThucRaVien.Name = "HinhThucRaVien";
            HinhThucRaVien.ReadOnly = true;
            // 
            // ChanDoanRaVien
            // 
            ChanDoanRaVien.HeaderText = "Chẩn đoán ra viện";
            ChanDoanRaVien.MinimumWidth = 6;
            ChanDoanRaVien.Name = "ChanDoanRaVien";
            ChanDoanRaVien.ReadOnly = true;
            // 
            // TinhTrangRaVien
            // 
            TinhTrangRaVien.HeaderText = "Tình trạng ra viện";
            TinhTrangRaVien.MinimumWidth = 6;
            TinhTrangRaVien.Name = "TinhTrangRaVien";
            TinhTrangRaVien.ReadOnly = true;
            // 
            // HoTenBacSi
            // 
            HoTenBacSi.HeaderText = "Bác sĩ";
            HoTenBacSi.MinimumWidth = 6;
            HoTenBacSi.Name = "HoTenBacSi";
            HoTenBacSi.ReadOnly = true;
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
            panelButtons.Controls.Add(buttonInPhieuXuatVien);
            panelButtons.Controls.Add(buttonXoaPhieuXuatVien);
            panelButtons.Controls.Add(buttonXemPhieuXuatVien);
            panelButtons.Controls.Add(buttonThemPhieuXuatVien);
            panelButtons.Location = new Point(1041, 92);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(116, 568);
            panelButtons.TabIndex = 1;
            // 
            // buttonXoaPhieuXuatVien
            // 
            buttonXoaPhieuXuatVien.Location = new Point(7, 87);
            buttonXoaPhieuXuatVien.Name = "buttonXoaPhieuXuatVien";
            buttonXoaPhieuXuatVien.Size = new Size(94, 29);
            buttonXoaPhieuXuatVien.TabIndex = 3;
            buttonXoaPhieuXuatVien.Text = "Xoá";
            buttonXoaPhieuXuatVien.UseVisualStyleBackColor = true;
            buttonXoaPhieuXuatVien.Click += buttonXoaPhieuXuatVien_Click;
            // 
            // buttonXemPhieuXuatVien
            // 
            buttonXemPhieuXuatVien.Location = new Point(7, 47);
            buttonXemPhieuXuatVien.Name = "buttonXemPhieuXuatVien";
            buttonXemPhieuXuatVien.Size = new Size(94, 29);
            buttonXemPhieuXuatVien.TabIndex = 2;
            buttonXemPhieuXuatVien.Text = "Xem";
            buttonXemPhieuXuatVien.UseVisualStyleBackColor = true;
            buttonXemPhieuXuatVien.Click += buttonXemPhieuXuatVien_Click;
            // 
            // buttonThemPhieuXuatVien
            // 
            buttonThemPhieuXuatVien.Location = new Point(7, 12);
            buttonThemPhieuXuatVien.Name = "buttonThemPhieuXuatVien";
            buttonThemPhieuXuatVien.Size = new Size(94, 29);
            buttonThemPhieuXuatVien.TabIndex = 1;
            buttonThemPhieuXuatVien.Text = "Thêm";
            buttonThemPhieuXuatVien.UseVisualStyleBackColor = true;
            buttonThemPhieuXuatVien.Click += buttonThemPhieuXuatVien_Click;
            // 
            // buttonInPhieuXuatVien
            // 
            buttonInPhieuXuatVien.Location = new Point(7, 127);
            buttonInPhieuXuatVien.Name = "buttonInPhieuXuatVien";
            buttonInPhieuXuatVien.Size = new Size(94, 29);
            buttonInPhieuXuatVien.TabIndex = 4;
            buttonInPhieuXuatVien.Text = "In phiếu";
            buttonInPhieuXuatVien.UseVisualStyleBackColor = true;
            buttonInPhieuXuatVien.Click += buttonInPhieuXuatVien_Click;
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
            textTimKiem.PlaceholderText = "Nhập mã phiếu, mã đợt, tên bệnh nhân, chẩn đoán";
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
            labelTieuDe.Text = "Phiếu xuất viện";
            // 
            // QuanLyPhieuXuatVienUserControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelHeader);
            Controls.Add(panelButtons);
            Controls.Add(dataGridViewPhieuXuatVien);
            Name = "QuanLyPhieuXuatVienUserControl";
            Size = new Size(1157, 660);
            ((System.ComponentModel.ISupportInitialize)dataGridViewPhieuXuatVien).EndInit();
            panelButtons.ResumeLayout(false);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewPhieuXuatVien;
        private DataGridViewTextBoxColumn MaPhieuXuatVien;
        private DataGridViewTextBoxColumn MaDotDieuTri;
        private DataGridViewTextBoxColumn HoTenBenhNhan;
        private DataGridViewTextBoxColumn NgayXuatVien;
        private DataGridViewTextBoxColumn HinhThucRaVien;
        private DataGridViewTextBoxColumn ChanDoanRaVien;
        private DataGridViewTextBoxColumn TinhTrangRaVien;
        private DataGridViewTextBoxColumn HoTenBacSi;
        private DataGridViewTextBoxColumn DaHuy;
        private Panel panelButtons;
        private Button buttonInPhieuXuatVien;
        private Button buttonXoaPhieuXuatVien;
        private Button buttonXemPhieuXuatVien;
        private Button buttonThemPhieuXuatVien;
        private Panel panelHeader;
        private Panel panelHeaderLine;
        private Button buttonTimKiem;
        private TextBox textTimKiem;
        private Label labelTieuDe;
    }
}
