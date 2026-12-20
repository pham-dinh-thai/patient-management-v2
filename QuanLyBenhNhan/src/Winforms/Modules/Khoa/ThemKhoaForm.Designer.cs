namespace QuanLyBenhNhan.Winforms.Modules.Khoa
{
    partial class ThemKhoaForm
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
            buttonLuu = new Button();
            buttonHuy = new Button();
            labelMoTa = new Label();
            textBoxTenKhoa = new TextBox();
            labelTenKhoa = new Label();
            labelTitle = new Label();
            TextBoxMoTa = new RichTextBox();
            SuspendLayout();
            // 
            // buttonLuu
            // 
            buttonLuu.Location = new Point(325, 275);
            buttonLuu.Name = "buttonLuu";
            buttonLuu.Size = new Size(94, 29);
            buttonLuu.TabIndex = 25;
            buttonLuu.Text = "Lưu";
            buttonLuu.UseVisualStyleBackColor = true;
            buttonLuu.Click += buttonLuu_Click;
            // 
            // buttonHuy
            // 
            buttonHuy.BackColor = Color.Red;
            buttonHuy.ForeColor = Color.White;
            buttonHuy.Location = new Point(223, 275);
            buttonHuy.Name = "buttonHuy";
            buttonHuy.Size = new Size(94, 29);
            buttonHuy.TabIndex = 24;
            buttonHuy.Text = "Huỷ";
            buttonHuy.UseVisualStyleBackColor = false;
            buttonHuy.Click += buttonHuy_Click;
            // 
            // labelMoTa
            // 
            labelMoTa.AutoSize = true;
            labelMoTa.Location = new Point(19, 106);
            labelMoTa.Name = "labelMoTa";
            labelMoTa.Size = new Size(48, 20);
            labelMoTa.TabIndex = 16;
            labelMoTa.Text = "Mô tả";
            // 
            // textBoxTenKhoa
            // 
            textBoxTenKhoa.Location = new Point(139, 63);
            textBoxTenKhoa.Name = "textBoxTenKhoa";
            textBoxTenKhoa.Size = new Size(280, 27);
            textBoxTenKhoa.TabIndex = 15;
            // 
            // labelTenKhoa
            // 
            labelTenKhoa.AutoSize = true;
            labelTenKhoa.Location = new Point(19, 66);
            labelTenKhoa.Name = "labelTenKhoa";
            labelTenKhoa.Size = new Size(68, 20);
            labelTenKhoa.TabIndex = 14;
            labelTenKhoa.Text = "Tên khoa";
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelTitle.Location = new Point(19, 24);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(110, 25);
            labelTitle.TabIndex = 13;
            labelTitle.Text = "Thêm khoa";
            // 
            // TextBoxMoTa
            // 
            TextBoxMoTa.Location = new Point(139, 103);
            TextBoxMoTa.Name = "TextBoxMoTa";
            TextBoxMoTa.Size = new Size(280, 163);
            TextBoxMoTa.TabIndex = 26;
            TextBoxMoTa.Text = "";
            // 
            // ThemKhoaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(487, 356);
            Controls.Add(TextBoxMoTa);
            Controls.Add(buttonLuu);
            Controls.Add(buttonHuy);
            Controls.Add(labelMoTa);
            Controls.Add(textBoxTenKhoa);
            Controls.Add(labelTenKhoa);
            Controls.Add(labelTitle);
            Name = "ThemKhoaForm";
            Text = "ThemKhoaForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonLuu;
        private Button buttonHuy;
        private Label labelMoTa;
        private TextBox textBoxTenKhoa;
        private Label labelTenKhoa;
        private Label labelTitle;
        private RichTextBox TextBoxMoTa;
    }
}