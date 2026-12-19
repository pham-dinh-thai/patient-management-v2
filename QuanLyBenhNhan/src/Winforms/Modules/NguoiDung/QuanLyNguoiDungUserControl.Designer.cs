namespace QuanLyBenhNhan.Winforms.Modules.NguoiDung
{
    partial class QuanLyNguoiDungUserControl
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
            dataGridViewNguoiDung = new DataGridView();
            MaNguoiDung = new DataGridViewTextBoxColumn();
            HoTenNguoiDung = new DataGridViewTextBoxColumn();
            TenDangNhap = new DataGridViewTextBoxColumn();
            Email = new DataGridViewTextBoxColumn();
            TenVaiTro = new DataGridViewTextBoxColumn();
            NgayTao = new DataGridViewTextBoxColumn();
            NgaySua = new DataGridViewTextBoxColumn();
            panelButtons = new Panel();
            buttonXoaNguoiDung = new Button();
            buttonSuaNguoiDung = new Button();
            buttonThemNguoiDung = new Button();
            panelHeader = new Panel();
            panelHeaderLine = new Panel();
            buttonTimKiem = new Button();
            textTimKiem = new TextBox();
            labelTieuDe = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewNguoiDung).BeginInit();
            panelButtons.SuspendLayout();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewNguoiDung
            // 
            dataGridViewNguoiDung.AllowUserToAddRows = false;
            dataGridViewNguoiDung.AllowUserToDeleteRows = false;
            dataGridViewNguoiDung.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewNguoiDung.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewNguoiDung.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewNguoiDung.Columns.AddRange(new DataGridViewColumn[] { MaNguoiDung, HoTenNguoiDung, TenDangNhap, Email, TenVaiTro, NgayTao, NgaySua });
            dataGridViewNguoiDung.Location = new Point(0, 92);
            dataGridViewNguoiDung.MultiSelect = false;
            dataGridViewNguoiDung.Name = "dataGridViewNguoiDung";
            dataGridViewNguoiDung.ReadOnly = true;
            dataGridViewNguoiDung.RowHeadersWidth = 51;
            dataGridViewNguoiDung.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewNguoiDung.Size = new Size(556, 341);
            dataGridViewNguoiDung.TabIndex = 2;
            // 
            // MaNguoiDung
            // 
            MaNguoiDung.HeaderText = "Mã";
            MaNguoiDung.MinimumWidth = 6;
            MaNguoiDung.Name = "MaNguoiDung";
            MaNguoiDung.ReadOnly = true;
            // 
            // HoTenNguoiDung
            // 
            HoTenNguoiDung.HeaderText = "Họ tên";
            HoTenNguoiDung.MinimumWidth = 6;
            HoTenNguoiDung.Name = "HoTenNguoiDung";
            HoTenNguoiDung.ReadOnly = true;
            // 
            // TenDangNhap
            // 
            TenDangNhap.HeaderText = "Tên đăng nhập";
            TenDangNhap.MinimumWidth = 6;
            TenDangNhap.Name = "TenDangNhap";
            TenDangNhap.ReadOnly = true;
            // 
            // Email
            // 
            Email.HeaderText = "Email";
            Email.MinimumWidth = 6;
            Email.Name = "Email";
            Email.ReadOnly = true;
            // 
            // TenVaiTro
            // 
            TenVaiTro.HeaderText = "Vai trò";
            TenVaiTro.MinimumWidth = 6;
            TenVaiTro.Name = "TenVaiTro";
            TenVaiTro.ReadOnly = true;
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
            // panelButtons
            // 
            panelButtons.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            panelButtons.Controls.Add(buttonXoaNguoiDung);
            panelButtons.Controls.Add(buttonSuaNguoiDung);
            panelButtons.Controls.Add(buttonThemNguoiDung);
            panelButtons.Location = new Point(556, 92);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(116, 341);
            panelButtons.TabIndex = 1;
            // 
            // buttonXoaNguoiDung
            // 
            buttonXoaNguoiDung.Location = new Point(7, 82);
            buttonXoaNguoiDung.Name = "buttonXoaNguoiDung";
            buttonXoaNguoiDung.Size = new Size(94, 29);
            buttonXoaNguoiDung.TabIndex = 3;
            buttonXoaNguoiDung.Text = "Xoá";
            buttonXoaNguoiDung.UseVisualStyleBackColor = true;
            buttonXoaNguoiDung.Click += buttonXoaNguoiDung_Click;
            // 
            // buttonSuaNguoiDung
            // 
            buttonSuaNguoiDung.Location = new Point(7, 47);
            buttonSuaNguoiDung.Name = "buttonSuaNguoiDung";
            buttonSuaNguoiDung.Size = new Size(94, 29);
            buttonSuaNguoiDung.TabIndex = 2;
            buttonSuaNguoiDung.Text = "Sửa";
            buttonSuaNguoiDung.UseVisualStyleBackColor = true;
            buttonSuaNguoiDung.Click += buttonSuaNguoiDung_Click;
            // 
            // buttonThemNguoiDung
            // 
            buttonThemNguoiDung.Location = new Point(7, 12);
            buttonThemNguoiDung.Name = "buttonThemNguoiDung";
            buttonThemNguoiDung.Size = new Size(94, 29);
            buttonThemNguoiDung.TabIndex = 1;
            buttonThemNguoiDung.Text = "Thêm";
            buttonThemNguoiDung.UseVisualStyleBackColor = true;
            buttonThemNguoiDung.Click += buttonThemNguoiDung_Click;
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
            panelHeader.Size = new Size(672, 92);
            panelHeader.TabIndex = 0;
            // 
            // panelHeaderLine
            // 
            panelHeaderLine.BackColor = Color.FromArgb(221, 229, 227);
            panelHeaderLine.Dock = DockStyle.Bottom;
            panelHeaderLine.Location = new Point(0, 91);
            panelHeaderLine.Name = "panelHeaderLine";
            panelHeaderLine.Size = new Size(672, 1);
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
            textTimKiem.PlaceholderText = "Nhập tên, mã người dùng";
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
            labelTieuDe.Size = new Size(244, 32);
            labelTieuDe.TabIndex = 0;
            labelTieuDe.Text = "Quản lý người dùng";
            // 
            // QuanLyNguoiDungUserControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelHeader);
            Controls.Add(panelButtons);
            Controls.Add(dataGridViewNguoiDung);
            Name = "QuanLyNguoiDungUserControl";
            Size = new Size(672, 433);
            ((System.ComponentModel.ISupportInitialize)dataGridViewNguoiDung).EndInit();
            panelButtons.ResumeLayout(false);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewNguoiDung;
        private DataGridViewTextBoxColumn MaNguoiDung;
        private DataGridViewTextBoxColumn HoTenNguoiDung;
        private DataGridViewTextBoxColumn TenDangNhap;
        private DataGridViewTextBoxColumn Email;
        private DataGridViewTextBoxColumn TenVaiTro;
        private DataGridViewTextBoxColumn NgayTao;
        private DataGridViewTextBoxColumn NgaySua;
        private Panel panelButtons;
        private Button buttonXoaNguoiDung;
        private Button buttonSuaNguoiDung;
        private Button buttonThemNguoiDung;
        private Panel panelHeader;
        private Panel panelHeaderLine;
        private Label labelTieuDe;
        private TextBox textTimKiem;
        private Button buttonTimKiem;
    }
}
