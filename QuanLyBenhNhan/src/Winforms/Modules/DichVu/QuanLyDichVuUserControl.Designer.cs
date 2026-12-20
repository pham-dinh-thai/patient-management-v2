namespace QuanLyBenhNhan.Winforms.Modules.DichVu
{
    partial class QuanLyDichVuUserControl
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
            panelHeaderLine = new Panel();
            buttonTimKiem = new Button();
            labelTieuDe = new Label();
            panelHeader = new Panel();
            textTimKiem = new TextBox();
            buttonXoaDichVu = new Button();
            buttonSuaDichVu = new Button();
            buttonThemDichVu = new Button();
            panelButtons = new Panel();
            dataGridViewDichVu = new DataGridView();
            MaDichVu = new DataGridViewTextBoxColumn();
            TenDichVu = new DataGridViewTextBoxColumn();
            NhomDichVu = new DataGridViewTextBoxColumn();
            DonViTinh = new DataGridViewTextBoxColumn();
            DonGia = new DataGridViewTextBoxColumn();
            TrongPhamViBHYT = new DataGridViewCheckBoxColumn();
            NgayTao = new DataGridViewTextBoxColumn();
            NgaySua = new DataGridViewTextBoxColumn();
            panelHeader.SuspendLayout();
            panelButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDichVu).BeginInit();
            SuspendLayout();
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
            // labelTieuDe
            // 
            labelTieuDe.AutoSize = true;
            labelTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            labelTieuDe.ForeColor = Color.FromArgb(19, 78, 74);
            labelTieuDe.Location = new Point(16, 12);
            labelTieuDe.Name = "labelTieuDe";
            labelTieuDe.Size = new Size(148, 32);
            labelTieuDe.TabIndex = 0;
            labelTieuDe.Text = "Quản lý dịch vụ";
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
            panelHeader.TabIndex = 3;
            // 
            // textTimKiem
            // 
            textTimKiem.BorderStyle = BorderStyle.FixedSingle;
            textTimKiem.Font = new Font("Segoe UI", 10F);
            textTimKiem.Location = new Point(16, 52);
            textTimKiem.Name = "textTimKiem";
            textTimKiem.PlaceholderText = "Nhập mã, tên dịch vụ, nhóm dịch vụ";
            textTimKiem.Size = new Size(300, 30);
            textTimKiem.TabIndex = 1;
            // 
            // buttonXoaDichVu
            // 
            buttonXoaDichVu.Location = new Point(7, 82);
            buttonXoaDichVu.Name = "buttonXoaDichVu";
            buttonXoaDichVu.Size = new Size(94, 29);
            buttonXoaDichVu.TabIndex = 3;
            buttonXoaDichVu.Text = "Xoá";
            buttonXoaDichVu.UseVisualStyleBackColor = true;
            buttonXoaDichVu.Click += buttonXoaDichVu_Click;
            // 
            // buttonSuaDichVu
            // 
            buttonSuaDichVu.Location = new Point(7, 47);
            buttonSuaDichVu.Name = "buttonSuaDichVu";
            buttonSuaDichVu.Size = new Size(94, 29);
            buttonSuaDichVu.TabIndex = 2;
            buttonSuaDichVu.Text = "Sửa";
            buttonSuaDichVu.UseVisualStyleBackColor = true;
            buttonSuaDichVu.Click += buttonSuaDichVu_Click;
            // 
            // buttonThemDichVu
            // 
            buttonThemDichVu.Location = new Point(7, 12);
            buttonThemDichVu.Name = "buttonThemDichVu";
            buttonThemDichVu.Size = new Size(94, 29);
            buttonThemDichVu.TabIndex = 1;
            buttonThemDichVu.Text = "Thêm";
            buttonThemDichVu.UseVisualStyleBackColor = true;
            buttonThemDichVu.Click += buttonThemDichVu_Click;
            // 
            // panelButtons
            // 
            panelButtons.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            panelButtons.Controls.Add(buttonXoaDichVu);
            panelButtons.Controls.Add(buttonSuaDichVu);
            panelButtons.Controls.Add(buttonThemDichVu);
            panelButtons.Location = new Point(1048, 91);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(109, 569);
            panelButtons.TabIndex = 4;
            // 
            // dataGridViewDichVu
            // 
            dataGridViewDichVu.AllowUserToAddRows = false;
            dataGridViewDichVu.AllowUserToDeleteRows = false;
            dataGridViewDichVu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewDichVu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewDichVu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewDichVu.Columns.AddRange(new DataGridViewColumn[] { MaDichVu, TenDichVu, NhomDichVu, DonViTinh, DonGia, TrongPhamViBHYT, NgayTao, NgaySua });
            dataGridViewDichVu.Location = new Point(0, 91);
            dataGridViewDichVu.MultiSelect = false;
            dataGridViewDichVu.Name = "dataGridViewDichVu";
            dataGridViewDichVu.ReadOnly = true;
            dataGridViewDichVu.RowHeadersWidth = 51;
            dataGridViewDichVu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewDichVu.Size = new Size(1049, 569);
            dataGridViewDichVu.TabIndex = 5;
            // 
            // MaDichVu
            // 
            MaDichVu.HeaderText = "Mã dịch vụ";
            MaDichVu.MinimumWidth = 6;
            MaDichVu.Name = "MaDichVu";
            MaDichVu.ReadOnly = true;
            // 
            // TenDichVu
            // 
            TenDichVu.HeaderText = "Tên dịch vụ";
            TenDichVu.MinimumWidth = 6;
            TenDichVu.Name = "TenDichVu";
            TenDichVu.ReadOnly = true;
            // 
            // NhomDichVu
            // 
            NhomDichVu.HeaderText = "Nhóm dịch vụ";
            NhomDichVu.MinimumWidth = 6;
            NhomDichVu.Name = "NhomDichVu";
            NhomDichVu.ReadOnly = true;
            // 
            // DonViTinh
            // 
            DonViTinh.HeaderText = "Đơn vị tính";
            DonViTinh.MinimumWidth = 6;
            DonViTinh.Name = "DonViTinh";
            DonViTinh.ReadOnly = true;
            // 
            // DonGia
            // 
            DonGia.HeaderText = "Đơn giá";
            DonGia.MinimumWidth = 6;
            DonGia.Name = "DonGia";
            DonGia.ReadOnly = true;
            // 
            // TrongPhamViBHYT
            // 
            TrongPhamViBHYT.HeaderText = "BHYT";
            TrongPhamViBHYT.MinimumWidth = 6;
            TrongPhamViBHYT.Name = "TrongPhamViBHYT";
            TrongPhamViBHYT.ReadOnly = true;
            // 
            // NgayTao
            // 
            NgayTao.HeaderText = "Ngày tạo";
            NgayTao.MinimumWidth = 6;
            NgayTao.Name = "NgayTao";
            NgayTao.ReadOnly = true;
            // 
            // NgaySua
            // 
            NgaySua.HeaderText = "Ngày sửa";
            NgaySua.MinimumWidth = 6;
            NgaySua.Name = "NgaySua";
            NgaySua.ReadOnly = true;
            // 
            // QuanLyDichVuUserControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelButtons);
            Controls.Add(panelHeader);
            Controls.Add(dataGridViewDichVu);
            Name = "QuanLyDichVuUserControl";
            Size = new Size(1157, 660);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewDichVu).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeaderLine;
        private Button buttonTimKiem;
        private Label labelTieuDe;
        private Panel panelHeader;
        private TextBox textTimKiem;
        private Button buttonXoaDichVu;
        private Button buttonSuaDichVu;
        private Button buttonThemDichVu;
        private Panel panelButtons;
        private DataGridView dataGridViewDichVu;
        private DataGridViewTextBoxColumn MaDichVu;
        private DataGridViewTextBoxColumn TenDichVu;
        private DataGridViewTextBoxColumn NhomDichVu;
        private DataGridViewTextBoxColumn DonViTinh;
        private DataGridViewTextBoxColumn DonGia;
        private DataGridViewCheckBoxColumn TrongPhamViBHYT;
        private DataGridViewTextBoxColumn NgayTao;
        private DataGridViewTextBoxColumn NgaySua;
    }
}
