namespace QuanLyBenhNhan.Modules.NguoiDung.Views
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
            MaVaiTro = new DataGridViewComboBoxColumn();
            NgayTao = new DataGridViewTextBoxColumn();
            NgaySua = new DataGridViewTextBoxColumn();
            panelButtons = new Panel();
            buttonXoaNguoiDung = new Button();
            buttonSuaNguoiDung = new Button();
            buttonThemNguoiDung = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewNguoiDung).BeginInit();
            panelButtons.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewNguoiDung
            // 
            dataGridViewNguoiDung.AllowUserToAddRows = false;
            dataGridViewNguoiDung.AllowUserToDeleteRows = false;
            dataGridViewNguoiDung.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewNguoiDung.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewNguoiDung.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewNguoiDung.Columns.AddRange(new DataGridViewColumn[] { MaNguoiDung, HoTenNguoiDung, TenDangNhap, Email, MaVaiTro, NgayTao, NgaySua });
            dataGridViewNguoiDung.Location = new Point(0, 0);
            dataGridViewNguoiDung.MultiSelect = false;
            dataGridViewNguoiDung.Name = "dataGridViewNguoiDung";
            dataGridViewNguoiDung.ReadOnly = true;
            dataGridViewNguoiDung.RowHeadersWidth = 51;
            dataGridViewNguoiDung.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewNguoiDung.Size = new Size(556, 433);
            dataGridViewNguoiDung.TabIndex = 0;
            // 
            // MaNguoiDung
            // 
            MaNguoiDung.HeaderText = "Mã";
            MaNguoiDung.MinimumWidth = 6;
            MaNguoiDung.Name = "MaNguoiDung";
            // 
            // HoTenNguoiDung
            // 
            HoTenNguoiDung.HeaderText = "Họ tên";
            HoTenNguoiDung.MinimumWidth = 6;
            HoTenNguoiDung.Name = "HoTenNguoiDung";
            // 
            // TenDangNhap
            // 
            TenDangNhap.HeaderText = "Tên đăng nhập";
            TenDangNhap.MinimumWidth = 6;
            TenDangNhap.Name = "TenDangNhap";
            // 
            // Email
            // 
            Email.HeaderText = "Email";
            Email.MinimumWidth = 6;
            Email.Name = "Email";
            // 
            // MaVaiTro
            // 
            MaVaiTro.DisplayMember = "TenVaiTro";
            MaVaiTro.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
            MaVaiTro.FlatStyle = FlatStyle.Flat;
            MaVaiTro.HeaderText = "Vai trò";
            MaVaiTro.MinimumWidth = 6;
            MaVaiTro.Name = "MaVaiTro";
            MaVaiTro.ReadOnly = true;
            MaVaiTro.ValueMember = "MaVaiTro";
            // 
            // NgayTao
            // 
            NgayTao.HeaderText = "Ngày tạo";
            NgayTao.MinimumWidth = 6;
            NgayTao.Name = "NgayTao";
            // 
            // NgaySua
            // 
            NgaySua.HeaderText = "Ngày sửa";
            NgaySua.MinimumWidth = 6;
            NgaySua.Name = "NgaySua";
            // 
            // panelButtons
            // 
            panelButtons.Controls.Add(buttonXoaNguoiDung);
            panelButtons.Controls.Add(buttonSuaNguoiDung);
            panelButtons.Controls.Add(buttonThemNguoiDung);
            panelButtons.Dock = DockStyle.Right;
            panelButtons.Location = new Point(556, 0);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(116, 433);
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
            // QuanLyNguoiDungUserControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelButtons);
            Controls.Add(dataGridViewNguoiDung);
            Name = "QuanLyNguoiDungUserControl";
            Size = new Size(672, 433);
            ((System.ComponentModel.ISupportInitialize)dataGridViewNguoiDung).EndInit();
            panelButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewNguoiDung;
        private DataGridViewTextBoxColumn MaNguoiDung;
        private DataGridViewTextBoxColumn HoTenNguoiDung;
        private DataGridViewTextBoxColumn TenDangNhap;
        private DataGridViewTextBoxColumn Email;
        private DataGridViewComboBoxColumn MaVaiTro;
        private DataGridViewTextBoxColumn NgayTao;
        private DataGridViewTextBoxColumn NgaySua;
        private Panel panelButtons;
        private Button buttonXoaNguoiDung;
        private Button buttonSuaNguoiDung;
        private Button buttonThemNguoiDung;
    }
}
