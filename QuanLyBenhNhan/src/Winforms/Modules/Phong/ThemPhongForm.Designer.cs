namespace QuanLyBenhNhan.Winforms.Modules.Phong
{
    partial class ThemPhongForm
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
            labelKhoa = new Label();
            comboBoxKhoa = new ComboBox();
            labelTenPhong = new Label();
            textBoxTenPhong = new TextBox();
            labelLoaiPhong = new Label();
            textBoxLoaiPhong = new TextBox();
            labelSucChua = new Label();
            numericUpDownSucChua = new NumericUpDown();
            labelTitle = new Label();
            ((System.ComponentModel.ISupportInitialize)numericUpDownSucChua).BeginInit();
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
            // labelKhoa
            // 
            labelKhoa.AutoSize = true;
            labelKhoa.Location = new Point(19, 66);
            labelKhoa.Name = "labelKhoa";
            labelKhoa.Size = new Size(34, 20);
            labelKhoa.TabIndex = 14;
            labelKhoa.Text = "Khoa";
            // 
            // comboBoxKhoa
            // 
            comboBoxKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxKhoa.FormattingEnabled = true;
            comboBoxKhoa.Location = new Point(139, 63);
            comboBoxKhoa.Name = "comboBoxKhoa";
            comboBoxKhoa.Size = new Size(280, 28);
            comboBoxKhoa.TabIndex = 15;
            // 
            // labelTenPhong
            // 
            labelTenPhong.AutoSize = true;
            labelTenPhong.Location = new Point(19, 106);
            labelTenPhong.Name = "labelTenPhong";
            labelTenPhong.Size = new Size(68, 20);
            labelTenPhong.TabIndex = 16;
            labelTenPhong.Text = "Tên phòng";
            // 
            // textBoxTenPhong
            // 
            textBoxTenPhong.Location = new Point(139, 103);
            textBoxTenPhong.Name = "textBoxTenPhong";
            textBoxTenPhong.Size = new Size(280, 27);
            textBoxTenPhong.TabIndex = 17;
            // 
            // labelLoaiPhong
            // 
            labelLoaiPhong.AutoSize = true;
            labelLoaiPhong.Location = new Point(19, 148);
            labelLoaiPhong.Name = "labelLoaiPhong";
            labelLoaiPhong.Size = new Size(72, 20);
            labelLoaiPhong.TabIndex = 18;
            labelLoaiPhong.Text = "Loại phòng";
            // 
            // textBoxLoaiPhong
            // 
            textBoxLoaiPhong.Location = new Point(139, 145);
            textBoxLoaiPhong.Name = "textBoxLoaiPhong";
            textBoxLoaiPhong.Size = new Size(280, 27);
            textBoxLoaiPhong.TabIndex = 19;
            // 
            // labelSucChua
            // 
            labelSucChua.AutoSize = true;
            labelSucChua.Location = new Point(19, 190);
            labelSucChua.Name = "labelSucChua";
            labelSucChua.Size = new Size(65, 20);
            labelSucChua.TabIndex = 20;
            labelSucChua.Text = "Sức chứa";
            // 
            // numericUpDownSucChua
            // 
            numericUpDownSucChua.Location = new Point(139, 187);
            numericUpDownSucChua.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericUpDownSucChua.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownSucChua.Name = "numericUpDownSucChua";
            numericUpDownSucChua.Size = new Size(120, 27);
            numericUpDownSucChua.TabIndex = 21;
            numericUpDownSucChua.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelTitle.Location = new Point(19, 24);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(94, 25);
            labelTitle.TabIndex = 13;
            labelTitle.Text = "Thêm phòng";
            // 
            // ThemPhongForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(487, 356);
            Controls.Add(numericUpDownSucChua);
            Controls.Add(labelSucChua);
            Controls.Add(textBoxLoaiPhong);
            Controls.Add(labelLoaiPhong);
            Controls.Add(textBoxTenPhong);
            Controls.Add(labelTenPhong);
            Controls.Add(comboBoxKhoa);
            Controls.Add(labelKhoa);
            Controls.Add(buttonLuu);
            Controls.Add(buttonHuy);
            Controls.Add(labelTitle);
            Name = "ThemPhongForm";
            Text = "Thêm phòng";
            ((System.ComponentModel.ISupportInitialize)numericUpDownSucChua).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonLuu;
        private Button buttonHuy;
        private Label labelKhoa;
        private ComboBox comboBoxKhoa;
        private Label labelTenPhong;
        private TextBox textBoxTenPhong;
        private Label labelLoaiPhong;
        private TextBox textBoxLoaiPhong;
        private Label labelSucChua;
        private NumericUpDown numericUpDownSucChua;
        private Label labelTitle;
    }
}
