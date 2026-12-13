namespace QuanLyBenhNhan.Modules.TrangChu.Views
{
    partial class TrangChuView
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            buttonQuanLyVaiTro = new Button();
            panel1 = new Panel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            panel2 = new Panel();
            buttonQuanLyNguoiDung = new Button();
            panel3 = new Panel();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // buttonQuanLyVaiTro
            // 
            buttonQuanLyVaiTro.BackColor = Color.Transparent;
            buttonQuanLyVaiTro.FlatStyle = FlatStyle.Flat;
            buttonQuanLyVaiTro.ForeColor = SystemColors.Control;
            buttonQuanLyVaiTro.Location = new Point(0, 48);
            buttonQuanLyVaiTro.Name = "buttonQuanLyVaiTro";
            buttonQuanLyVaiTro.Padding = new Padding(16, 0, 0, 0);
            buttonQuanLyVaiTro.Size = new Size(174, 42);
            buttonQuanLyVaiTro.TabIndex = 1;
            buttonQuanLyVaiTro.Text = "Quản lý vai trò";
            buttonQuanLyVaiTro.TextAlign = ContentAlignment.MiddleLeft;
            buttonQuanLyVaiTro.UseVisualStyleBackColor = false;
            buttonQuanLyVaiTro.Click += button1_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(255, 255, 192);
            panel1.Controls.Add(flowLayoutPanel1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(937, 61);
            panel1.TabIndex = 1;
            panel1.Paint += panel1_Paint;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = SystemColors.AppWorkspace;
            flowLayoutPanel1.Location = new Point(0, 73);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(174, 505);
            flowLayoutPanel1.TabIndex = 2;
            flowLayoutPanel1.Paint += flowLayoutPanel1_Paint_1;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(19, 78, 74);
            panel2.Controls.Add(buttonQuanLyNguoiDung);
            panel2.Controls.Add(buttonQuanLyVaiTro);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 61);
            panel2.Name = "panel2";
            panel2.Size = new Size(174, 399);
            panel2.TabIndex = 3;
            // 
            // buttonQuanLyNguoiDung
            // 
            buttonQuanLyNguoiDung.BackColor = Color.Transparent;
            buttonQuanLyNguoiDung.FlatStyle = FlatStyle.Flat;
            buttonQuanLyNguoiDung.ForeColor = SystemColors.Control;
            buttonQuanLyNguoiDung.Location = new Point(0, 0);
            buttonQuanLyNguoiDung.Name = "buttonQuanLyNguoiDung";
            buttonQuanLyNguoiDung.Padding = new Padding(16, 0, 0, 0);
            buttonQuanLyNguoiDung.Size = new Size(174, 42);
            buttonQuanLyNguoiDung.TabIndex = 2;
            buttonQuanLyNguoiDung.Text = "Quản lý người dùng";
            buttonQuanLyNguoiDung.TextAlign = ContentAlignment.MiddleLeft;
            buttonQuanLyNguoiDung.UseVisualStyleBackColor = false;
            // 
            // panel3
            // 
            panel3.BackColor = Color.LightGray;
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(174, 61);
            panel3.Name = "panel3";
            panel3.Size = new Size(763, 399);
            panel3.TabIndex = 4;
            panel3.Paint += panel3_Paint;
            // 
            // TrangChuView
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(937, 460);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "TrangChuView";
            Text = "TrangChuView";
            Load += TrangChuView_Load;
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Button buttonQuanLyVaiTro;
        private Panel panel1;
        private FlowLayoutPanel flowLayoutPanel1;
        private Panel panel2;
        private Panel panel3;
        private Button buttonQuanLyNguoiDung;
    }
}