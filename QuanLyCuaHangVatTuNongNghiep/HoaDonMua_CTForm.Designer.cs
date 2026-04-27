namespace QuanLyCuaHangVatTuNongNghiep
{
    partial class HoaDonMua_CTForm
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
            cboNhanVien = new ComboBox();
            cboNhaCungCap = new ComboBox();
            dtpNgayLap = new DateTimePicker();
            txtGhiChu = new TextBox();
            label4 = new Label();
            label2 = new Label();
            label3 = new Label();
            label5 = new Label();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            groupBox2 = new GroupBox();
            pcbXacNhanMua = new PictureBox();
            pcbXoa = new PictureBox();
            dgvHoaDonMua_CT = new DataGridView();
            numSoLuongMua = new NumericUpDown();
            numDonGiaMua = new NumericUpDown();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            cboSanPham = new ComboBox();
            groupBox1 = new GroupBox();
            pcbXuat = new PictureBox();
            pcbThoat = new PictureBox();
            pcbNhap = new PictureBox();
            pcbInHoaDon = new PictureBox();
            pcbLuu = new PictureBox();
            label9 = new Label();
            colId = new DataGridViewTextBoxColumn();
            TenSanPham = new DataGridViewTextBoxColumn();
            SoLuongMua = new DataGridViewTextBoxColumn();
            DonGiaMua = new DataGridViewTextBoxColumn();
            TongTien = new DataGridViewTextBoxColumn();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pcbXacNhanMua).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbXoa).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDonMua_CT).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuongMua).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDonGiaMua).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pcbXuat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbThoat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbNhap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbInHoaDon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbLuu).BeginInit();
            SuspendLayout();
            // 
            // cboNhanVien
            // 
            cboNhanVien.FormattingEnabled = true;
            cboNhanVien.Location = new Point(172, 199);
            cboNhanVien.Name = "cboNhanVien";
            cboNhanVien.Size = new Size(251, 28);
            cboNhanVien.TabIndex = 12;
            // 
            // cboNhaCungCap
            // 
            cboNhaCungCap.FormattingEnabled = true;
            cboNhaCungCap.Location = new Point(172, 145);
            cboNhaCungCap.Name = "cboNhaCungCap";
            cboNhaCungCap.Size = new Size(251, 28);
            cboNhaCungCap.TabIndex = 13;
            // 
            // dtpNgayLap
            // 
            dtpNgayLap.Format = DateTimePickerFormat.Short;
            dtpNgayLap.Location = new Point(172, 94);
            dtpNgayLap.Name = "dtpNgayLap";
            dtpNgayLap.Size = new Size(251, 28);
            dtpNgayLap.TabIndex = 11;
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(176, 252);
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(234, 28);
            txtGhiChu.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.White;
            label4.Location = new Point(26, 207);
            label4.Name = "label4";
            label4.Size = new Size(113, 20);
            label4.TabIndex = 4;
            label4.Text = "Nhân viên lập:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Location = new Point(64, 102);
            label2.Name = "label2";
            label2.Size = new Size(77, 20);
            label2.TabIndex = 5;
            label2.Text = "Ngày lập:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.White;
            label3.Location = new Point(30, 154);
            label3.Name = "label3";
            label3.Size = new Size(112, 20);
            label3.TabIndex = 6;
            label3.Text = "Nhà cung cấp:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.White;
            label5.Location = new Point(71, 252);
            label5.Name = "label5";
            label5.Size = new Size(70, 20);
            label5.TabIndex = 7;
            label5.Text = "Ghi chú:";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.PowderBlue;
            groupBox2.Controls.Add(pcbXacNhanMua);
            groupBox2.Controls.Add(pcbXoa);
            groupBox2.Controls.Add(dgvHoaDonMua_CT);
            groupBox2.Controls.Add(numSoLuongMua);
            groupBox2.Controls.Add(numDonGiaMua);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(cboSanPham);
            groupBox2.Location = new Point(2, 152);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1130, 532);
            groupBox2.TabIndex = 14;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thông tin chi tiết hóa đơn mua";
            // 
            // pcbXacNhanMua
            // 
            pcbXacNhanMua.Image = Properties.Resources.xacnhan;
            pcbXacNhanMua.Location = new Point(783, 27);
            pcbXacNhanMua.Name = "pcbXacNhanMua";
            pcbXacNhanMua.Size = new Size(104, 65);
            pcbXacNhanMua.SizeMode = PictureBoxSizeMode.Zoom;
            pcbXacNhanMua.TabIndex = 13;
            pcbXacNhanMua.TabStop = false;
            pcbXacNhanMua.Click += pcbXacNhanMua_Click;
            // 
            // pcbXoa
            // 
            pcbXoa.BackColor = Color.PowderBlue;
            pcbXoa.Image = Properties.Resources.delete;
            pcbXoa.Location = new Point(955, 27);
            pcbXoa.Name = "pcbXoa";
            pcbXoa.Size = new Size(91, 65);
            pcbXoa.SizeMode = PictureBoxSizeMode.Zoom;
            pcbXoa.TabIndex = 12;
            pcbXoa.TabStop = false;
            pcbXoa.Click += pcbXoa_Click;
            // 
            // dgvHoaDonMua_CT
            // 
            dgvHoaDonMua_CT.AllowUserToAddRows = false;
            dgvHoaDonMua_CT.AllowUserToDeleteRows = false;
            dgvHoaDonMua_CT.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHoaDonMua_CT.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHoaDonMua_CT.Columns.AddRange(new DataGridViewColumn[] { colId, TenSanPham, SoLuongMua, DonGiaMua, TongTien });
            dgvHoaDonMua_CT.Location = new Point(7, 98);
            dgvHoaDonMua_CT.MultiSelect = false;
            dgvHoaDonMua_CT.Name = "dgvHoaDonMua_CT";
            dgvHoaDonMua_CT.RowHeadersWidth = 51;
            dgvHoaDonMua_CT.Size = new Size(1108, 427);
            dgvHoaDonMua_CT.TabIndex = 6;
            // 
            // numSoLuongMua
            // 
            numSoLuongMua.Location = new Point(503, 64);
            numSoLuongMua.Maximum = new decimal(new int[] { 1316134912, 2328, 0, 0 });
            numSoLuongMua.Name = "numSoLuongMua";
            numSoLuongMua.Size = new Size(208, 28);
            numSoLuongMua.TabIndex = 4;
            // 
            // numDonGiaMua
            // 
            numDonGiaMua.Location = new Point(269, 64);
            numDonGiaMua.Maximum = new decimal(new int[] { 1215752192, 23, 0, 0 });
            numDonGiaMua.Name = "numDonGiaMua";
            numDonGiaMua.Size = new Size(191, 28);
            numDonGiaMua.TabIndex = 4;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.White;
            label6.Location = new Point(503, 39);
            label6.Name = "label6";
            label6.Size = new Size(118, 20);
            label6.TabIndex = 3;
            label6.Text = "Số lượng nhập:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.White;
            label7.Location = new Point(269, 39);
            label7.Name = "label7";
            label7.Size = new Size(110, 20);
            label7.TabIndex = 3;
            label7.Text = "Đơn giá nhập:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.White;
            label8.Location = new Point(22, 39);
            label8.Name = "label8";
            label8.Size = new Size(85, 20);
            label8.TabIndex = 3;
            label8.Text = "Sản phẩm:";
            // 
            // cboSanPham
            // 
            cboSanPham.FormattingEnabled = true;
            cboSanPham.Location = new Point(22, 63);
            cboSanPham.Name = "cboSanPham";
            cboSanPham.Size = new Size(182, 28);
            cboSanPham.TabIndex = 1;
            cboSanPham.SelectionChangeCommitted += cboSanPham_SelectionChangeCommitted;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.PowderBlue;
            groupBox1.Controls.Add(pcbXuat);
            groupBox1.Controls.Add(pcbThoat);
            groupBox1.Controls.Add(pcbNhap);
            groupBox1.Controls.Add(pcbInHoaDon);
            groupBox1.Controls.Add(pcbLuu);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(dtpNgayLap);
            groupBox1.Controls.Add(cboNhaCungCap);
            groupBox1.Controls.Add(txtGhiChu);
            groupBox1.Controls.Add(cboNhanVien);
            groupBox1.Controls.Add(label5);
            groupBox1.Location = new Point(1138, 152);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(451, 532);
            groupBox1.TabIndex = 20;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin hóa đơn mua";
            // 
            // pcbXuat
            // 
            pcbXuat.BackColor = Color.PowderBlue;
            pcbXuat.Image = Properties.Resources.export;
            pcbXuat.Location = new Point(331, 384);
            pcbXuat.Name = "pcbXuat";
            pcbXuat.Size = new Size(104, 45);
            pcbXuat.SizeMode = PictureBoxSizeMode.Zoom;
            pcbXuat.TabIndex = 22;
            pcbXuat.TabStop = false;
            pcbXuat.Click += pcbXuat_Click;
            // 
            // pcbThoat
            // 
            pcbThoat.BackColor = Color.PowderBlue;
            pcbThoat.Image = Properties.Resources.exit;
            pcbThoat.Location = new Point(30, 384);
            pcbThoat.Name = "pcbThoat";
            pcbThoat.Size = new Size(104, 45);
            pcbThoat.SizeMode = PictureBoxSizeMode.Zoom;
            pcbThoat.TabIndex = 23;
            pcbThoat.TabStop = false;
            pcbThoat.Click += pcbThoat_Click;
            // 
            // pcbNhap
            // 
            pcbNhap.BackColor = Color.PowderBlue;
            pcbNhap.Image = Properties.Resources.import;
            pcbNhap.Location = new Point(176, 384);
            pcbNhap.Name = "pcbNhap";
            pcbNhap.Size = new Size(104, 45);
            pcbNhap.SizeMode = PictureBoxSizeMode.Zoom;
            pcbNhap.TabIndex = 21;
            pcbNhap.TabStop = false;
            pcbNhap.Click += pcbNhap_Click;
            // 
            // pcbInHoaDon
            // 
            pcbInHoaDon.BackColor = Color.PowderBlue;
            pcbInHoaDon.Image = Properties.Resources.invoiec;
            pcbInHoaDon.Location = new Point(176, 296);
            pcbInHoaDon.Name = "pcbInHoaDon";
            pcbInHoaDon.Size = new Size(104, 52);
            pcbInHoaDon.SizeMode = PictureBoxSizeMode.Zoom;
            pcbInHoaDon.TabIndex = 24;
            pcbInHoaDon.TabStop = false;
            pcbInHoaDon.Click += pcbInHoaDon_Click;
            // 
            // pcbLuu
            // 
            pcbLuu.BackColor = Color.PowderBlue;
            pcbLuu.Image = Properties.Resources.save;
            pcbLuu.Location = new Point(35, 296);
            pcbLuu.Name = "pcbLuu";
            pcbLuu.Size = new Size(104, 45);
            pcbLuu.SizeMode = PictureBoxSizeMode.Zoom;
            pcbLuu.TabIndex = 25;
            pcbLuu.TabStop = false;
            pcbLuu.Click += pcbLuu_Click;
            // 
            // label9
            // 
            label9.BackColor = Color.PowderBlue;
            label9.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(552, 35);
            label9.Name = "label9";
            label9.Size = new Size(580, 44);
            label9.TabIndex = 21;
            label9.Text = "QUẢN LÝ HÓA ĐƠN MUA CHI TIẾT";
            // 
            // colId
            // 
            colId.DataPropertyName = "colId";
            colId.HeaderText = "Mã HD";
            colId.MinimumWidth = 6;
            colId.Name = "colId";
            // 
            // TenSanPham
            // 
            TenSanPham.DataPropertyName = "TenSanPham";
            TenSanPham.HeaderText = "Tên sản phẩm";
            TenSanPham.MinimumWidth = 6;
            TenSanPham.Name = "TenSanPham";
            // 
            // SoLuongMua
            // 
            SoLuongMua.DataPropertyName = "SoLuongMua";
            SoLuongMua.HeaderText = "Số lượng";
            SoLuongMua.MinimumWidth = 6;
            SoLuongMua.Name = "SoLuongMua";
            // 
            // DonGiaMua
            // 
            DonGiaMua.DataPropertyName = "DonGiaMua";
            DonGiaMua.HeaderText = "Giá nhập";
            DonGiaMua.MinimumWidth = 6;
            DonGiaMua.Name = "DonGiaMua";
            // 
            // TongTien
            // 
            TongTien.DataPropertyName = "TongTien";
            TongTien.HeaderText = "Thành tiền";
            TongTien.MinimumWidth = 6;
            TongTien.Name = "TongTien";
            // 
            // HoaDonMua_CTForm
            // 
            AutoScaleDimensions = new SizeF(10F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MediumTurquoise;
            ClientSize = new Size(1621, 805);
            Controls.Add(label9);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "HoaDonMua_CTForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hoá Đơn Mua Chi Tiết";
            Load += HoaDonMua_CTForm_Load;
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pcbXacNhanMua).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbXoa).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDonMua_CT).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuongMua).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDonGiaMua).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pcbXuat).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbThoat).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbNhap).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbInHoaDon).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbLuu).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox cboNhanVien;
        private ComboBox cboNhaCungCap;
        private DateTimePicker dtpNgayLap;
        private TextBox txtGhiChu;
        private Label label4;
        private Label label2;
        private Label label3;
        private Label label5;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private GroupBox groupBox2;
        private DataGridView dgvHoaDonMua_CT;
        private NumericUpDown numSoLuongMua;
        private NumericUpDown numDonGiaMua;
        private Label label6;
        private Label label7;
        private Label label8;
        private ComboBox cboSanPham;
        private GroupBox groupBox1;
        private PictureBox pcbXuat;
        private PictureBox pcbNhap;
        private PictureBox pcbThoat;
        private PictureBox pcbInHoaDon;
        private PictureBox pcbLuu;
        private PictureBox pcbXacNhanMua;
        private PictureBox pcbXoa;
        private Label label9;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn TenSanPham;
        private DataGridViewTextBoxColumn SoLuongMua;
        private DataGridViewTextBoxColumn DonGiaMua;
        private DataGridViewTextBoxColumn TongTien;
    }
}