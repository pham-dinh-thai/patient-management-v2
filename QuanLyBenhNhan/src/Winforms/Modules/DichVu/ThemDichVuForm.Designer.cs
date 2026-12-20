namespace QuanLyBenhNhan.Winforms.Modules.DichVu
{
    partial class ThemDichVuForm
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
            labelTenDichVu = new Label();
            textBoxTenDichVu = new TextBox();
            labelNhomDichVu = new Label();
            textBoxNhomDichVu = new TextBox();
            labelDonViTinh = new Label();
            textBoxDonViTinh = new TextBox();
            labelDonGia = new Label();
            numericUpDownDonGia = new NumericUpDown();
            checkBoxTrongPhamViBHYT = new CheckBox();
            labelTitle = new Label();
            ((System.ComponentModel.ISupportInitialize)numericUpDownDonGia).BeginInit();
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
            // labelTenDichVu
            // 
            labelTenDichVu.AutoSize = true;
            labelTenDichVu.Location = new Point(19, 66);
            labelTenDichVu.Name = "labelTenDichVu";
            labelTenDichVu.Size = new Size(76, 20);
            labelTenDichVu.TabIndex = 14;
            labelTenDichVu.Text = "Tên dịch vụ";
            // 
            // textBoxTenDichVu
            // 
            textBoxTenDichVu.Location = new Point(139, 63);
            textBoxTenDichVu.Name = "textBoxTenDichVu";
            textBoxTenDichVu.Size = new Size(280, 27);
            textBoxTenDichVu.TabIndex = 15;
            // 
            // labelNhomDichVu
            // 
            labelNhomDichVu.AutoSize = true;
            labelNhomDichVu.Location = new Point(19, 108);
            labelNhomDichVu.Name = "labelNhomDichVu";
            labelNhomDichVu.Size = new Size(92, 20);
            labelNhomDichVu.TabIndex = 16;
            labelNhomDichVu.Text = "Nhóm dịch vụ";
            // 
            // textBoxNhomDichVu
            // 
            textBoxNhomDichVu.Location = new Point(139, 105);
            textBoxNhomDichVu.Name = "textBoxNhomDichVu";
            textBoxNhomDichVu.Size = new Size(280, 27);
            textBoxNhomDichVu.TabIndex = 17;
            // 
            // labelDonViTinh
            // 
            labelDonViTinh.AutoSize = true;
            labelDonViTinh.Location = new Point(19, 150);
            labelDonViTinh.Name = "labelDonViTinh";
            labelDonViTinh.Size = new Size(76, 20);
            labelDonViTinh.TabIndex = 18;
            labelDonViTinh.Text = "Đơn vị tính";
            // 
            // textBoxDonViTinh
            // 
            textBoxDonViTinh.Location = new Point(139, 147);
            textBoxDonViTinh.Name = "textBoxDonViTinh";
            textBoxDonViTinh.Size = new Size(280, 27);
            textBoxDonViTinh.TabIndex = 19;
            // 
            // labelDonGia
            // 
            labelDonGia.AutoSize = true;
            labelDonGia.Location = new Point(19, 192);
            labelDonGia.Name = "labelDonGia";
            labelDonGia.Size = new Size(57, 20);
            labelDonGia.TabIndex = 20;
            labelDonGia.Text = "Đơn giá";
            // 
            // numericUpDownDonGia
            // 
            numericUpDownDonGia.DecimalPlaces = 2;
            numericUpDownDonGia.Location = new Point(139, 189);
            numericUpDownDonGia.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numericUpDownDonGia.Name = "numericUpDownDonGia";
            numericUpDownDonGia.Size = new Size(150, 27);
            numericUpDownDonGia.TabIndex = 21;
            numericUpDownDonGia.ThousandsSeparator = true;
            // 
            // checkBoxTrongPhamViBHYT
            // 
            checkBoxTrongPhamViBHYT.AutoSize = true;
            checkBoxTrongPhamViBHYT.Location = new Point(139, 231);
            checkBoxTrongPhamViBHYT.Name = "checkBoxTrongPhamViBHYT";
            checkBoxTrongPhamViBHYT.Size = new Size(163, 24);
            checkBoxTrongPhamViBHYT.TabIndex = 22;
            checkBoxTrongPhamViBHYT.Text = "Thuộc phạm vi BHYT";
            checkBoxTrongPhamViBHYT.UseVisualStyleBackColor = true;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelTitle.Location = new Point(19, 24);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(100, 25);
            labelTitle.TabIndex = 13;
            labelTitle.Text = "Thêm dịch vụ";
            // 
            // ThemDichVuForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(487, 356);
            Controls.Add(checkBoxTrongPhamViBHYT);
            Controls.Add(numericUpDownDonGia);
            Controls.Add(labelDonGia);
            Controls.Add(textBoxDonViTinh);
            Controls.Add(labelDonViTinh);
            Controls.Add(textBoxNhomDichVu);
            Controls.Add(labelNhomDichVu);
            Controls.Add(textBoxTenDichVu);
            Controls.Add(labelTenDichVu);
            Controls.Add(buttonLuu);
            Controls.Add(buttonHuy);
            Controls.Add(labelTitle);
            Name = "ThemDichVuForm";
            Text = "Thêm dịch vụ";
            ((System.ComponentModel.ISupportInitialize)numericUpDownDonGia).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonLuu;
        private Button buttonHuy;
        private Label labelTenDichVu;
        private TextBox textBoxTenDichVu;
        private Label labelNhomDichVu;
        private TextBox textBoxNhomDichVu;
        private Label labelDonViTinh;
        private TextBox textBoxDonViTinh;
        private Label labelDonGia;
        private NumericUpDown numericUpDownDonGia;
        private CheckBox checkBoxTrongPhamViBHYT;
        private Label labelTitle;
    }
}
