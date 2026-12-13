namespace QuanLyBenhNhan.Modules.PhanQuyenNguoiDung.Views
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
            dataGridView1 = new DataGridView();
            MaVaiTro = new DataGridViewTextBoxColumn();
            TenVaiTro = new DataGridViewTextBoxColumn();
            NgayTao = new DataGridViewTextBoxColumn();
            NgaySua = new DataGridViewTextBoxColumn();
            themVaiTro = new Button();
            panel1 = new Panel();
            buttonXoaVaiTro = new Button();
            buttonSuaVaiTro = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { MaVaiTro, TenVaiTro, NgayTao, NgaySua });
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(557, 433);
            dataGridView1.TabIndex = 0;
            // 
            // MaVaiTro
            // 
            MaVaiTro.HeaderText = "Mã Vai Trò";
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
            NgayTao.HeaderText = "Ngày Tạo";
            NgayTao.MinimumWidth = 6;
            NgayTao.Name = "NgayTao";
            // 
            // NgaySua
            // 
            NgaySua.HeaderText = "Ngày Sửa";
            NgaySua.MinimumWidth = 6;
            NgaySua.Name = "NgaySua";
            // 
            // themVaiTro
            // 
            themVaiTro.Location = new Point(7, 12);
            themVaiTro.Name = "themVaiTro";
            themVaiTro.Size = new Size(94, 29);
            themVaiTro.TabIndex = 1;
            themVaiTro.Text = "Thêm";
            themVaiTro.TextAlign = ContentAlignment.BottomCenter;
            themVaiTro.UseVisualStyleBackColor = true;
            themVaiTro.Click += themVaiTro_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(buttonXoaVaiTro);
            panel1.Controls.Add(buttonSuaVaiTro);
            panel1.Controls.Add(themVaiTro);
            panel1.Dock = DockStyle.Right;
            panel1.Location = new Point(556, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(116, 433);
            panel1.TabIndex = 2;
            // 
            // buttonXoaVaiTro
            // 
            buttonXoaVaiTro.Location = new Point(7, 82);
            buttonXoaVaiTro.Name = "buttonXoaVaiTro";
            buttonXoaVaiTro.Size = new Size(94, 29);
            buttonXoaVaiTro.TabIndex = 3;
            buttonXoaVaiTro.Text = "Xoá";
            buttonXoaVaiTro.TextAlign = ContentAlignment.BottomCenter;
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
            buttonSuaVaiTro.TextAlign = ContentAlignment.BottomCenter;
            buttonSuaVaiTro.UseVisualStyleBackColor = true;
            buttonSuaVaiTro.Click += buttonSuaVaiTro_Click;
            // 
            // QuanLyVaiTroUserControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Controls.Add(dataGridView1);
            Name = "QuanLyVaiTroUserControl";
            Size = new Size(672, 433);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn MaVaiTro;
        private DataGridViewTextBoxColumn TenVaiTro;
        private DataGridViewTextBoxColumn NgayTao;
        private DataGridViewTextBoxColumn NgaySua;
        private Button themVaiTro;
        private Panel panel1;
        private Button buttonXoaVaiTro;
        private Button buttonSuaVaiTro;
    }
}
