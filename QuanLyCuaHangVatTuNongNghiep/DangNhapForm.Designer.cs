namespace QuanLyCuaHangVatTuNongNghiep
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
            label1 = new Label();
            txtUserName = new TextBox();
            btnDangNhap = new Button();
            txtPassWord = new TextBox();
            label2 = new Label();
            label3 = new Label();
            btnThoat = new Button();
            pictureBox1 = new PictureBox();
            chkHienMatKhau = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.White;
            label1.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Blue;
            label1.Location = new Point(525, 52);
            label1.Name = "label1";
            label1.Size = new Size(161, 40);
            label1.TabIndex = 0;
            label1.Text = "Đăng Nhập ";
            // 
            // txtUserName
            // 
            txtUserName.Location = new Point(466, 134);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(296, 27);
            txtUserName.TabIndex = 1;
            // 
            // btnDangNhap
            // 
            btnDangNhap.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDangNhap.ForeColor = Color.Blue;
            btnDangNhap.Location = new Point(460, 274);
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.Size = new Size(146, 37);
            btnDangNhap.TabIndex = 2;
            btnDangNhap.Text = "Đăng Nhập";
            btnDangNhap.UseVisualStyleBackColor = true;
            btnDangNhap.Click += btnDangNhap_Click;
            // 
            // txtPassWord
            // 
            txtPassWord.Location = new Point(466, 192);
            txtPassWord.Name = "txtPassWord";
            txtPassWord.Size = new Size(296, 27);
            txtPassWord.TabIndex = 1;
            txtPassWord.UseSystemPasswordChar = true;
            txtPassWord.KeyDown += txtPassWord_KeyDown;
            // 
            // label2
            // 
            label2.Font = new Font("Times New Roman", 13.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(329, 133);
            label2.Name = "label2";
            label2.Size = new Size(131, 27);
            label2.TabIndex = 3;
            label2.Text = "User name:";
            // 
            // label3
            // 
            label3.Font = new Font("Times New Roman", 13.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(329, 192);
            label3.Name = "label3";
            label3.Size = new Size(122, 31);
            label3.TabIndex = 3;
            label3.Text = "Pass word:";
            // 
            // btnThoat
            // 
            btnThoat.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThoat.ForeColor = Color.Blue;
            btnThoat.Location = new Point(612, 271);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(150, 40);
            btnThoat.TabIndex = 2;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.anhDN;
            pictureBox1.Location = new Point(17, 23);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(306, 321);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // chkHienMatKhau
            // 
            chkHienMatKhau.AutoSize = true;
            chkHienMatKhau.Location = new Point(466, 225);
            chkHienMatKhau.Name = "chkHienMatKhau";
            chkHienMatKhau.Size = new Size(127, 24);
            chkHienMatKhau.TabIndex = 5;
            chkHienMatKhau.Text = "Hiện mật khẩu";
            chkHienMatKhau.UseVisualStyleBackColor = true;
            chkHienMatKhau.CheckedChanged += chkHienMatKhau_CheckedChanged_1;
            // 
            // DangNhapForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MediumTurquoise;
            ClientSize = new Size(789, 382);
            Controls.Add(chkHienMatKhau);
            Controls.Add(pictureBox1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnThoat);
            Controls.Add(btnDangNhap);
            Controls.Add(txtPassWord);
            Controls.Add(txtUserName);
            Controls.Add(label1);
            Name = "DangNhapForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng Nhập";
            Load += DangNhapForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtUserName;
        private Button btnDangNhap;
        private TextBox txtPassWord;
        private Label label2;
        private Label label3;
        private Button btnThoat;
        private PictureBox pictureBox1;
        private CheckBox chkHienMatKhau;
    }
}