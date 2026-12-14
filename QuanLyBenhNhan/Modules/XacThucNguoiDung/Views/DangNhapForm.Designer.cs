namespace QuanLyBenhNhan.Modules.XacThucNguoiDung.Views
{
    partial class DangNhapForm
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
            panelHeader = new Panel();
            panelHeaderLine = new Panel();
            labelTenHeThong = new Label();
            labelTieuDe = new Label();
            groupBoxThongTin = new GroupBox();
            checkBoxHienMatKhau = new CheckBox();
            textMatKhau = new TextBox();
            labelMatKhau = new Label();
            textTenDangNhap = new TextBox();
            labelTenDangNhap = new Label();
            labelThongBao = new Label();
            buttonDangNhap = new Button();
            panelHeader.SuspendLayout();
            groupBoxThongTin.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.White;
            panelHeader.Controls.Add(panelHeaderLine);
            panelHeader.Controls.Add(labelTenHeThong);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(820, 88);
            panelHeader.TabIndex = 0;
            // 
            // panelHeaderLine
            // 
            panelHeaderLine.BackColor = Color.FromArgb(221, 229, 227);
            panelHeaderLine.Dock = DockStyle.Bottom;
            panelHeaderLine.Location = new Point(0, 87);
            panelHeaderLine.Name = "panelHeaderLine";
            panelHeaderLine.Size = new Size(820, 1);
            panelHeaderLine.TabIndex = 3;
            // 
            // labelTenHeThong
            // 
            labelTenHeThong.AutoSize = true;
            labelTenHeThong.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTenHeThong.ForeColor = Color.FromArgb(19, 78, 74);
            labelTenHeThong.Location = new Point(12, 18);
            labelTenHeThong.Name = "labelTenHeThong";
            labelTenHeThong.Size = new Size(474, 46);
            labelTenHeThong.TabIndex = 2;
            labelTenHeThong.Text = "Hệ thống quản lý bệnh nhân";
            labelTenHeThong.Click += labelTenHeThong_Click;
            // 
            // labelTieuDe
            // 
            labelTieuDe.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            labelTieuDe.ForeColor = Color.FromArgb(19, 78, 74);
            labelTieuDe.Location = new Point(0, 116);
            labelTieuDe.Name = "labelTieuDe";
            labelTieuDe.Size = new Size(820, 44);
            labelTieuDe.TabIndex = 1;
            labelTieuDe.Text = "ĐĂNG NHẬP";
            labelTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBoxThongTin
            // 
            groupBoxThongTin.BackColor = Color.FromArgb(242, 245, 244);
            groupBoxThongTin.Controls.Add(checkBoxHienMatKhau);
            groupBoxThongTin.Controls.Add(textMatKhau);
            groupBoxThongTin.Controls.Add(labelMatKhau);
            groupBoxThongTin.Controls.Add(textTenDangNhap);
            groupBoxThongTin.Controls.Add(labelTenDangNhap);
            groupBoxThongTin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxThongTin.ForeColor = Color.FromArgb(19, 78, 74);
            groupBoxThongTin.Location = new Point(70, 185);
            groupBoxThongTin.Name = "groupBoxThongTin";
            groupBoxThongTin.Size = new Size(680, 205);
            groupBoxThongTin.TabIndex = 3;
            groupBoxThongTin.TabStop = false;
            groupBoxThongTin.Text = "Thông tin đăng nhập";
            // 
            // checkBoxHienMatKhau
            // 
            checkBoxHienMatKhau.AutoSize = true;
            checkBoxHienMatKhau.Font = new Font("Segoe UI", 9F);
            checkBoxHienMatKhau.ForeColor = Color.FromArgb(60, 72, 70);
            checkBoxHienMatKhau.Location = new Point(190, 160);
            checkBoxHienMatKhau.Name = "checkBoxHienMatKhau";
            checkBoxHienMatKhau.Size = new Size(127, 24);
            checkBoxHienMatKhau.TabIndex = 5;
            checkBoxHienMatKhau.Text = "Hiện mật khẩu";
            checkBoxHienMatKhau.UseVisualStyleBackColor = true;
            checkBoxHienMatKhau.CheckedChanged += checkBoxHienMatKhau_CheckedChanged;
            // 
            // textMatKhau
            // 
            textMatKhau.BorderStyle = BorderStyle.FixedSingle;
            textMatKhau.Font = new Font("Segoe UI", 12F);
            textMatKhau.Location = new Point(190, 110);
            textMatKhau.Name = "textMatKhau";
            textMatKhau.Size = new Size(460, 34);
            textMatKhau.TabIndex = 4;
            textMatKhau.UseSystemPasswordChar = true;
            textMatKhau.TextChanged += textBox_TextChanged;
            // 
            // labelMatKhau
            // 
            labelMatKhau.AutoSize = true;
            labelMatKhau.Font = new Font("Segoe UI", 9.5F);
            labelMatKhau.ForeColor = Color.FromArgb(60, 72, 70);
            labelMatKhau.Location = new Point(28, 114);
            labelMatKhau.Name = "labelMatKhau";
            labelMatKhau.Size = new Size(75, 21);
            labelMatKhau.TabIndex = 3;
            labelMatKhau.Text = "Mật khẩu";
            // 
            // textTenDangNhap
            // 
            textTenDangNhap.BorderStyle = BorderStyle.FixedSingle;
            textTenDangNhap.Font = new Font("Segoe UI", 12F);
            textTenDangNhap.Location = new Point(190, 45);
            textTenDangNhap.Name = "textTenDangNhap";
            textTenDangNhap.Size = new Size(460, 34);
            textTenDangNhap.TabIndex = 2;
            textTenDangNhap.TextChanged += textBox_TextChanged;
            // 
            // labelTenDangNhap
            // 
            labelTenDangNhap.AutoSize = true;
            labelTenDangNhap.Font = new Font("Segoe UI", 9.5F);
            labelTenDangNhap.ForeColor = Color.FromArgb(60, 72, 70);
            labelTenDangNhap.Location = new Point(28, 49);
            labelTenDangNhap.Name = "labelTenDangNhap";
            labelTenDangNhap.Size = new Size(111, 21);
            labelTenDangNhap.TabIndex = 1;
            labelTenDangNhap.Text = "Tên đăng nhập";
            // 
            // labelThongBao
            // 
            labelThongBao.Font = new Font("Segoe UI", 9.5F);
            labelThongBao.ForeColor = Color.FromArgb(192, 57, 43);
            labelThongBao.Location = new Point(70, 424);
            labelThongBao.Name = "labelThongBao";
            labelThongBao.Size = new Size(680, 42);
            labelThongBao.TabIndex = 4;
            labelThongBao.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // buttonDangNhap
            // 
            buttonDangNhap.BackColor = Color.FromArgb(19, 78, 74);
            buttonDangNhap.Cursor = Cursors.Hand;
            buttonDangNhap.FlatAppearance.BorderSize = 0;
            buttonDangNhap.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 62, 59);
            buttonDangNhap.FlatAppearance.MouseOverBackColor = Color.FromArgb(27, 106, 100);
            buttonDangNhap.FlatStyle = FlatStyle.Flat;
            buttonDangNhap.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            buttonDangNhap.ForeColor = Color.White;
            buttonDangNhap.Location = new Point(600, 424);
            buttonDangNhap.Name = "buttonDangNhap";
            buttonDangNhap.Size = new Size(150, 44);
            buttonDangNhap.TabIndex = 5;
            buttonDangNhap.Text = "Đăng nhập";
            buttonDangNhap.UseVisualStyleBackColor = false;
            buttonDangNhap.Click += buttonDangNhap_Click;
            // 
            // DangNhapForm
            // 
            AcceptButton = buttonDangNhap;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 245, 244);
            ClientSize = new Size(820, 504);
            Controls.Add(buttonDangNhap);
            Controls.Add(labelThongBao);
            Controls.Add(groupBoxThongTin);
            Controls.Add(labelTieuDe);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DangNhapForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập - Hệ thống quản lý bệnh nhân";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            groupBoxThongTin.ResumeLayout(false);
            groupBoxThongTin.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Panel panelHeaderLine;
        private Label labelTenHeThong;
        private Label labelDonVi;
        private Panel panelLogo;
        private Panel panelLogoNgang;
        private Panel panelLogoDoc;
        private Label labelTieuDe;
        private Label labelPhuDe;
        private GroupBox groupBoxThongTin;
        private Label labelTenDangNhap;
        private TextBox textTenDangNhap;
        private Label labelMatKhau;
        private TextBox textMatKhau;
        private CheckBox checkBoxHienMatKhau;
        private Label labelThongBao;
        private Button buttonDangNhap;
        private Button buttonThoat;
    }
}
