namespace QuanLyBenhNhan.Winforms.Modules.NguoiDung
{
    partial class SuaNguoiDungForm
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
            labelTitle = new Label();
            labelMaNguoiDung = new Label();
            textBoxMaNguoiDung = new TextBox();
            labelTenDangNhap = new Label();
            textBoxTenDangNhap = new TextBox();
            labelHoTen = new Label();
            textBoxHoTen = new TextBox();
            labelEmail = new Label();
            textBoxEmail = new TextBox();
            labelVaiTro = new Label();
            comboBoxVaiTro = new ComboBox();
            buttonHuy = new Button();
            buttonLuu = new Button();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelTitle.Location = new Point(20, 15);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(140, 25);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Sửa người dùng";
            // 
            // labelMaNguoiDung
            // 
            labelMaNguoiDung.AutoSize = true;
            labelMaNguoiDung.Location = new Point(20, 57);
            labelMaNguoiDung.Name = "labelMaNguoiDung";
            labelMaNguoiDung.Size = new Size(115, 20);
            labelMaNguoiDung.TabIndex = 1;
            labelMaNguoiDung.Text = "Mã người dùng";
            // 
            // textBoxMaNguoiDung
            // 
            textBoxMaNguoiDung.Location = new Point(140, 54);
            textBoxMaNguoiDung.Name = "textBoxMaNguoiDung";
            textBoxMaNguoiDung.ReadOnly = true;
            textBoxMaNguoiDung.Size = new Size(280, 27);
            textBoxMaNguoiDung.TabIndex = 2;
            textBoxMaNguoiDung.TabStop = false;
            // 
            // labelTenDangNhap
            // 
            labelTenDangNhap.AutoSize = true;
            labelTenDangNhap.Location = new Point(20, 97);
            labelTenDangNhap.Name = "labelTenDangNhap";
            labelTenDangNhap.Size = new Size(107, 20);
            labelTenDangNhap.TabIndex = 3;
            labelTenDangNhap.Text = "Tên đăng nhập";
            // 
            // textBoxTenDangNhap
            // 
            textBoxTenDangNhap.Location = new Point(140, 94);
            textBoxTenDangNhap.Name = "textBoxTenDangNhap";
            textBoxTenDangNhap.ReadOnly = true;
            textBoxTenDangNhap.Size = new Size(280, 27);
            textBoxTenDangNhap.TabIndex = 4;
            textBoxTenDangNhap.TabStop = false;
            // 
            // labelHoTen
            // 
            labelHoTen.AutoSize = true;
            labelHoTen.Location = new Point(20, 137);
            labelHoTen.Name = "labelHoTen";
            labelHoTen.Size = new Size(56, 20);
            labelHoTen.TabIndex = 5;
            labelHoTen.Text = "Họ tên";
            // 
            // textBoxHoTen
            // 
            textBoxHoTen.Location = new Point(140, 134);
            textBoxHoTen.Name = "textBoxHoTen";
            textBoxHoTen.Size = new Size(280, 27);
            textBoxHoTen.TabIndex = 6;
            // 
            // labelEmail
            // 
            labelEmail.AutoSize = true;
            labelEmail.Location = new Point(20, 177);
            labelEmail.Name = "labelEmail";
            labelEmail.Size = new Size(46, 20);
            labelEmail.TabIndex = 7;
            labelEmail.Text = "Email";
            // 
            // textBoxEmail
            // 
            textBoxEmail.Location = new Point(140, 174);
            textBoxEmail.Name = "textBoxEmail";
            textBoxEmail.Size = new Size(280, 27);
            textBoxEmail.TabIndex = 8;
            // 
            // labelVaiTro
            // 
            labelVaiTro.AutoSize = true;
            labelVaiTro.Location = new Point(20, 217);
            labelVaiTro.Name = "labelVaiTro";
            labelVaiTro.Size = new Size(51, 20);
            labelVaiTro.TabIndex = 9;
            labelVaiTro.Text = "Vai trò";
            // 
            // comboBoxVaiTro
            // 
            comboBoxVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxVaiTro.FormattingEnabled = true;
            comboBoxVaiTro.Location = new Point(140, 214);
            comboBoxVaiTro.Name = "comboBoxVaiTro";
            comboBoxVaiTro.Size = new Size(280, 28);
            comboBoxVaiTro.TabIndex = 10;
            // 
            // buttonHuy
            // 
            buttonHuy.BackColor = Color.Red;
            buttonHuy.ForeColor = Color.White;
            buttonHuy.Location = new Point(224, 266);
            buttonHuy.Name = "buttonHuy";
            buttonHuy.Size = new Size(94, 29);
            buttonHuy.TabIndex = 11;
            buttonHuy.Text = "Huỷ";
            buttonHuy.UseVisualStyleBackColor = false;
            buttonHuy.Click += buttonHuy_Click;
            // 
            // buttonLuu
            // 
            buttonLuu.Location = new Point(326, 266);
            buttonLuu.Name = "buttonLuu";
            buttonLuu.Size = new Size(94, 29);
            buttonLuu.TabIndex = 12;
            buttonLuu.Text = "Lưu";
            buttonLuu.UseVisualStyleBackColor = true;
            buttonLuu.Click += buttonLuu_Click;
            // 
            // SuaNguoiDungForm
            // 
            AcceptButton = buttonLuu;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = buttonHuy;
            ClientSize = new Size(450, 315);
            Controls.Add(buttonLuu);
            Controls.Add(buttonHuy);
            Controls.Add(comboBoxVaiTro);
            Controls.Add(labelVaiTro);
            Controls.Add(textBoxEmail);
            Controls.Add(labelEmail);
            Controls.Add(textBoxHoTen);
            Controls.Add(labelHoTen);
            Controls.Add(textBoxTenDangNhap);
            Controls.Add(labelTenDangNhap);
            Controls.Add(textBoxMaNguoiDung);
            Controls.Add(labelMaNguoiDung);
            Controls.Add(labelTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SuaNguoiDungForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Sửa người dùng";
            Load += SuaNguoiDungForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Label labelMaNguoiDung;
        private TextBox textBoxMaNguoiDung;
        private Label labelTenDangNhap;
        private TextBox textBoxTenDangNhap;
        private Label labelHoTen;
        private TextBox textBoxHoTen;
        private Label labelEmail;
        private TextBox textBoxEmail;
        private Label labelVaiTro;
        private ComboBox comboBoxVaiTro;
        private Button buttonHuy;
        private Button buttonLuu;
    }
}
