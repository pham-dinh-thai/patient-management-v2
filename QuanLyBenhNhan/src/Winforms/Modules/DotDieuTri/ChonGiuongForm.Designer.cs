namespace QuanLyBenhNhan.Winforms.Modules.DotDieuTri
{
    partial class ChonGiuongForm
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
            labelDot = new Label();
            labelGiaTriDot = new Label();
            labelGiuongHienTai = new Label();
            labelGiaTriGiuongHienTai = new Label();
            labelGiuongMoi = new Label();
            comboBoxGiuong = new ComboBox();
            labelGhiChu = new Label();
            textBoxGhiChu = new TextBox();
            buttonLuu = new Button();
            buttonHuy = new Button();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelTitle.Location = new Point(19, 20);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(260, 25);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Chọn giường cho bệnh nhân";
            // 
            // labelDot
            // 
            labelDot.AutoSize = true;
            labelDot.Location = new Point(19, 62);
            labelDot.Name = "labelDot";
            labelDot.Size = new Size(92, 20);
            labelDot.TabIndex = 1;
            labelDot.Text = "Đợt điều trị";
            // 
            // labelGiaTriDot
            // 
            labelGiaTriDot.AutoEllipsis = true;
            labelGiaTriDot.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelGiaTriDot.Location = new Point(155, 62);
            labelGiaTriDot.Name = "labelGiaTriDot";
            labelGiaTriDot.Size = new Size(462, 22);
            labelGiaTriDot.TabIndex = 2;
            labelGiaTriDot.Text = "#1 - Bệnh nhân";
            // 
            // labelGiuongHienTai
            // 
            labelGiuongHienTai.AutoSize = true;
            labelGiuongHienTai.Location = new Point(19, 102);
            labelGiuongHienTai.Name = "labelGiuongHienTai";
            labelGiuongHienTai.Size = new Size(118, 20);
            labelGiuongHienTai.TabIndex = 3;
            labelGiuongHienTai.Text = "Giường hiện tại";
            // 
            // labelGiaTriGiuongHienTai
            // 
            labelGiaTriGiuongHienTai.AutoEllipsis = true;
            labelGiaTriGiuongHienTai.ForeColor = Color.FromArgb(19, 78, 74);
            labelGiaTriGiuongHienTai.Location = new Point(155, 102);
            labelGiaTriGiuongHienTai.Name = "labelGiaTriGiuongHienTai";
            labelGiaTriGiuongHienTai.Size = new Size(462, 22);
            labelGiaTriGiuongHienTai.TabIndex = 4;
            labelGiaTriGiuongHienTai.Text = "Chưa phân giường";
            // 
            // labelGiuongMoi
            // 
            labelGiuongMoi.AutoSize = true;
            labelGiuongMoi.Location = new Point(19, 142);
            labelGiuongMoi.Name = "labelGiuongMoi";
            labelGiuongMoi.Size = new Size(92, 20);
            labelGiuongMoi.TabIndex = 5;
            labelGiuongMoi.Text = "Chọn giường";
            // 
            // comboBoxGiuong
            // 
            comboBoxGiuong.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxGiuong.FormattingEnabled = true;
            comboBoxGiuong.Location = new Point(155, 138);
            comboBoxGiuong.Name = "comboBoxGiuong";
            comboBoxGiuong.Size = new Size(462, 28);
            comboBoxGiuong.TabIndex = 6;
            // 
            // labelGhiChu
            // 
            labelGhiChu.AutoSize = true;
            labelGhiChu.Location = new Point(19, 182);
            labelGhiChu.Name = "labelGhiChu";
            labelGhiChu.Size = new Size(60, 20);
            labelGhiChu.TabIndex = 7;
            labelGhiChu.Text = "Ghi chú";
            // 
            // textBoxGhiChu
            // 
            textBoxGhiChu.Location = new Point(155, 182);
            textBoxGhiChu.Multiline = true;
            textBoxGhiChu.Name = "textBoxGhiChu";
            textBoxGhiChu.ScrollBars = ScrollBars.Vertical;
            textBoxGhiChu.Size = new Size(462, 86);
            textBoxGhiChu.TabIndex = 8;
            // 
            // buttonLuu
            // 
            buttonLuu.Location = new Point(523, 298);
            buttonLuu.Name = "buttonLuu";
            buttonLuu.Size = new Size(94, 29);
            buttonLuu.TabIndex = 10;
            buttonLuu.Text = "Lưu";
            buttonLuu.UseVisualStyleBackColor = true;
            buttonLuu.Click += buttonLuu_Click;
            // 
            // buttonHuy
            // 
            buttonHuy.Location = new Point(403, 298);
            buttonHuy.Name = "buttonHuy";
            buttonHuy.Size = new Size(94, 29);
            buttonHuy.TabIndex = 9;
            buttonHuy.Text = "Huỷ";
            buttonHuy.UseVisualStyleBackColor = true;
            buttonHuy.Click += buttonHuy_Click;
            // 
            // ChonGiuongForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(648, 350);
            Controls.Add(labelTitle);
            Controls.Add(labelDot);
            Controls.Add(labelGiaTriDot);
            Controls.Add(labelGiuongHienTai);
            Controls.Add(labelGiaTriGiuongHienTai);
            Controls.Add(labelGiuongMoi);
            Controls.Add(comboBoxGiuong);
            Controls.Add(labelGhiChu);
            Controls.Add(textBoxGhiChu);
            Controls.Add(buttonLuu);
            Controls.Add(buttonHuy);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ChonGiuongForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Chọn giường cho bệnh nhân";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Label labelDot;
        private Label labelGiaTriDot;
        private Label labelGiuongHienTai;
        private Label labelGiaTriGiuongHienTai;
        private Label labelGiuongMoi;
        private ComboBox comboBoxGiuong;
        private Label labelGhiChu;
        private TextBox textBoxGhiChu;
        private Button buttonLuu;
        private Button buttonHuy;
    }
}
