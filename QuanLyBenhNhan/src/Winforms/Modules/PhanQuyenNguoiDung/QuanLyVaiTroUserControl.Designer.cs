namespace QuanLyBenhNhan.Winforms.Modules.PhanQuyenNguoiDung
{
    partial class QuanLyVaiTroUserControl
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
            dataGridViewVaiTro = new DataGridView();
            MaVaiTro = new DataGridViewTextBoxColumn();
            TenVaiTro = new DataGridViewTextBoxColumn();
            NgayTao = new DataGridViewTextBoxColumn();
            NgaySua = new DataGridViewTextBoxColumn();
            panelButtons = new Panel();
            buttonXoaVaiTro = new Button();
            buttonSuaVaiTro = new Button();
            buttonThemVaiTro = new Button();
            panelHeader = new Panel();
            panelHeaderLine = new Panel();
            labelTieuDe = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewVaiTro).BeginInit();
            panelButtons.SuspendLayout();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewVaiTro
            // 
            dataGridViewVaiTro.AllowUserToAddRows = false;
            dataGridViewVaiTro.AllowUserToDeleteRows = false;
            dataGridViewVaiTro.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewVaiTro.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewVaiTro.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewVaiTro.Columns.AddRange(new DataGridViewColumn[] { MaVaiTro, TenVaiTro, NgayTao, NgaySua });
            dataGridViewVaiTro.Location = new Point(0, 64);
            dataGridViewVaiTro.MultiSelect = false;
            dataGridViewVaiTro.Name = "dataGridViewVaiTro";
            dataGridViewVaiTro.ReadOnly = true;
            dataGridViewVaiTro.RowHeadersWidth = 51;
            dataGridViewVaiTro.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewVaiTro.Size = new Size(556, 369);
            dataGridViewVaiTro.TabIndex = 0;
            // 
            // MaVaiTro
            // 
            MaVaiTro.HeaderText = "Mã";
            MaVaiTro.MinimumWidth = 6;
            MaVaiTro.Name = "MaVaiTro";
            // 
            // TenVaiTro
            // 
            TenVaiTro.HeaderText = "Tên vai trò";
            TenVaiTro.MinimumWidth = 6;
            TenVaiTro.Name = "TenVaiTro";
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
            panelButtons.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            panelButtons.Controls.Add(buttonXoaVaiTro);
            panelButtons.Controls.Add(buttonSuaVaiTro);
            panelButtons.Controls.Add(buttonThemVaiTro);
            panelButtons.Location = new Point(556, 64);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(116, 369);
            panelButtons.TabIndex = 1;
            // 
            // buttonXoaVaiTro
            // 
            buttonXoaVaiTro.Location = new Point(7, 82);
            buttonXoaVaiTro.Name = "buttonXoaVaiTro";
            buttonXoaVaiTro.Size = new Size(94, 29);
            buttonXoaVaiTro.TabIndex = 3;
            buttonXoaVaiTro.Text = "Xoá";
            buttonXoaVaiTro.UseVisualStyleBackColor = true;
            buttonXoaVaiTro.Click += buttonXoaVaiTro_Click;
            // 
            // buttonSuaVaiTro
            // 
            buttonSuaVaiTro.Location = new Point(7, 47);
            buttonSuaVaiTro.Name = "buttonSuaVaiTro";
            buttonSuaVaiTro.Size = new Size(94, 29);
            buttonSuaVaiTro.TabIndex = 2;
            buttonSuaVaiTro.Text = "Sửa";
            buttonSuaVaiTro.UseVisualStyleBackColor = true;
            buttonSuaVaiTro.Click += buttonSuaVaiTro_Click;
            // 
            // buttonThemVaiTro
            // 
            buttonThemVaiTro.Location = new Point(7, 12);
            buttonThemVaiTro.Name = "buttonThemVaiTro";
            buttonThemVaiTro.Size = new Size(94, 29);
            buttonThemVaiTro.TabIndex = 1;
            buttonThemVaiTro.Text = "Thêm";
            buttonThemVaiTro.UseVisualStyleBackColor = true;
            buttonThemVaiTro.Click += buttonThemVaiTro_Click;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.White;
            panelHeader.Controls.Add(panelHeaderLine);
            panelHeader.Controls.Add(labelTieuDe);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(672, 64);
            panelHeader.TabIndex = 2;
            // 
            // panelHeaderLine
            // 
            panelHeaderLine.BackColor = Color.FromArgb(221, 229, 227);
            panelHeaderLine.Dock = DockStyle.Bottom;
            panelHeaderLine.Location = new Point(0, 63);
            panelHeaderLine.Name = "panelHeaderLine";
            panelHeaderLine.Size = new Size(672, 1);
            panelHeaderLine.TabIndex = 1;
            // 
            // labelTieuDe
            // 
            labelTieuDe.AutoSize = true;
            labelTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            labelTieuDe.ForeColor = Color.FromArgb(19, 78, 74);
            labelTieuDe.Location = new Point(16, 16);
            labelTieuDe.Name = "labelTieuDe";
            labelTieuDe.Size = new Size(186, 32);
            labelTieuDe.TabIndex = 0;
            labelTieuDe.Text = "Quản lý vai trò";
            // 
            // QuanLyVaiTroUserControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelHeader);
            Controls.Add(panelButtons);
            Controls.Add(dataGridViewVaiTro);
            Name = "QuanLyVaiTroUserControl";
            Size = new Size(672, 433);
            ((System.ComponentModel.ISupportInitialize)dataGridViewVaiTro).EndInit();
            panelButtons.ResumeLayout(false);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewVaiTro;
        private DataGridViewTextBoxColumn MaVaiTro;
        private DataGridViewTextBoxColumn TenVaiTro;
        private DataGridViewTextBoxColumn NgayTao;
        private DataGridViewTextBoxColumn NgaySua;
        private Panel panelButtons;
        private Button buttonXoaVaiTro;
        private Button buttonSuaVaiTro;
        private Button buttonThemVaiTro;
        private Panel panelHeader;
        private Panel panelHeaderLine;
        private Label labelTieuDe;
    }
}
