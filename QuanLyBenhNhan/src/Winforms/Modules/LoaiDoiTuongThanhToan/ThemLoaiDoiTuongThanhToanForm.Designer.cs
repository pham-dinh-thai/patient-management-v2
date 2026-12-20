namespace QuanLyBenhNhan.Winforms.Modules.LoaiDoiTuongThanhToan
{
    partial class ThemLoaiDoiTuongThanhToanForm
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
            labelTenLoai = new Label();
            textBoxTenLoai = new TextBox();
            labelTyLeHuong = new Label();
            numericUpDownTyLeHuong = new NumericUpDown();
            checkBoxLaBHYT = new CheckBox();
            labelMoTa = new Label();
            textBoxMoTa = new TextBox();
            labelTitle = new Label();
            ((System.ComponentModel.ISupportInitialize)numericUpDownTyLeHuong).BeginInit();
            SuspendLayout();
            // 
            // buttonLuu
            // 
            buttonLuu.Location = new Point(325, 362);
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
            buttonHuy.Location = new Point(223, 362);
            buttonHuy.Name = "buttonHuy";
            buttonHuy.Size = new Size(94, 29);
            buttonHuy.TabIndex = 24;
            buttonHuy.Text = "Huỷ";
            buttonHuy.UseVisualStyleBackColor = false;
            buttonHuy.Click += buttonHuy_Click;
            // 
            // labelTenLoai
            // 
            labelTenLoai.AutoSize = true;
            labelTenLoai.Location = new Point(19, 66);
            labelTenLoai.Name = "labelTenLoai";
            labelTenLoai.Size = new Size(56, 20);
            labelTenLoai.TabIndex = 14;
            labelTenLoai.Text = "Tên loại";
            // 
            // textBoxTenLoai
            // 
            textBoxTenLoai.Location = new Point(139, 63);
            textBoxTenLoai.Name = "textBoxTenLoai";
            textBoxTenLoai.Size = new Size(280, 27);
            textBoxTenLoai.TabIndex = 15;
            // 
            // labelTyLeHuong
            // 
            labelTyLeHuong.AutoSize = true;
            labelTyLeHuong.Location = new Point(19, 108);
            labelTyLeHuong.Name = "labelTyLeHuong";
            labelTyLeHuong.Size = new Size(77, 20);
            labelTyLeHuong.TabIndex = 16;
            labelTyLeHuong.Text = "Tỷ lệ hưởng";
            // 
            // numericUpDownTyLeHuong
            // 
            numericUpDownTyLeHuong.DecimalPlaces = 2;
            numericUpDownTyLeHuong.Location = new Point(139, 105);
            numericUpDownTyLeHuong.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownTyLeHuong.Name = "numericUpDownTyLeHuong";
            numericUpDownTyLeHuong.Size = new Size(120, 27);
            numericUpDownTyLeHuong.TabIndex = 17;
            // 
            // checkBoxLaBHYT
            // 
            checkBoxLaBHYT.AutoSize = true;
            checkBoxLaBHYT.Location = new Point(139, 147);
            checkBoxLaBHYT.Name = "checkBoxLaBHYT";
            checkBoxLaBHYT.Size = new Size(90, 24);
            checkBoxLaBHYT.TabIndex = 18;
            checkBoxLaBHYT.Text = "Là BHYT";
            checkBoxLaBHYT.UseVisualStyleBackColor = true;
            // 
            // labelMoTa
            // 
            labelMoTa.AutoSize = true;
            labelMoTa.Location = new Point(19, 189);
            labelMoTa.Name = "labelMoTa";
            labelMoTa.Size = new Size(44, 20);
            labelMoTa.TabIndex = 19;
            labelMoTa.Text = "Mô tả";
            // 
            // textBoxMoTa
            // 
            textBoxMoTa.Location = new Point(139, 186);
            textBoxMoTa.Multiline = true;
            textBoxMoTa.Name = "textBoxMoTa";
            textBoxMoTa.ScrollBars = ScrollBars.Vertical;
            textBoxMoTa.Size = new Size(280, 120);
            textBoxMoTa.TabIndex = 20;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelTitle.Location = new Point(19, 24);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(232, 25);
            labelTitle.TabIndex = 13;
            labelTitle.Text = "Thêm loại đối tượng thanh toán";
            // 
            // ThemLoaiDoiTuongThanhToanForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(487, 443);
            Controls.Add(textBoxMoTa);
            Controls.Add(labelMoTa);
            Controls.Add(checkBoxLaBHYT);
            Controls.Add(numericUpDownTyLeHuong);
            Controls.Add(labelTyLeHuong);
            Controls.Add(textBoxTenLoai);
            Controls.Add(labelTenLoai);
            Controls.Add(buttonLuu);
            Controls.Add(buttonHuy);
            Controls.Add(labelTitle);
            Name = "ThemLoaiDoiTuongThanhToanForm";
            Text = "Thêm loại đối tượng thanh toán";
            ((System.ComponentModel.ISupportInitialize)numericUpDownTyLeHuong).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonLuu;
        private Button buttonHuy;
        private Label labelTenLoai;
        private TextBox textBoxTenLoai;
        private Label labelTyLeHuong;
        private NumericUpDown numericUpDownTyLeHuong;
        private CheckBox checkBoxLaBHYT;
        private Label labelMoTa;
        private TextBox textBoxMoTa;
        private Label labelTitle;
    }
}
