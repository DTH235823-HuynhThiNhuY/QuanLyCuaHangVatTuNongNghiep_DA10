namespace QuanLyCuaHangVatTuNongNghiep
{
    partial class HoaDonBan_CTForm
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
            groupBox1 = new GroupBox();
            pcbThemKhachHang = new PictureBox();
            pcbInHoaDon = new PictureBox();
            pcbXuat = new PictureBox();
            pcbLuu = new PictureBox();
            pcbNhap = new PictureBox();
            txtGhiChuHoaDon = new TextBox();
            pcbThoat = new PictureBox();
            cboLoaiHoaDon = new ComboBox();
            cboKhachHang = new ComboBox();
            cboNhanVien = new ComboBox();
            label7 = new Label();
            label2 = new Label();
            label3 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            pcbXoa = new PictureBox();
            pcbXacNhanBan = new PictureBox();
            dgvHoaDonBan_CT = new DataGridView();
            numSoLuongBan = new NumericUpDown();
            numDonGiaBan = new NumericUpDown();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            cboSanPham = new ComboBox();
            label8 = new Label();
            colId = new DataGridViewTextBoxColumn();
            TenSanPham = new DataGridViewTextBoxColumn();
            SoLuongBan = new DataGridViewTextBoxColumn();
            DonGiaBan = new DataGridViewTextBoxColumn();
            ThanhTien = new DataGridViewTextBoxColumn();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pcbThemKhachHang).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbInHoaDon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbXuat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbLuu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbNhap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbThoat).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pcbXoa).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbXacNhanBan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDonBan_CT).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuongBan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDonGiaBan).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.PowderBlue;
            groupBox1.Controls.Add(pcbThemKhachHang);
            groupBox1.Controls.Add(pcbInHoaDon);
            groupBox1.Controls.Add(pcbXuat);
            groupBox1.Controls.Add(pcbLuu);
            groupBox1.Controls.Add(pcbNhap);
            groupBox1.Controls.Add(txtGhiChuHoaDon);
            groupBox1.Controls.Add(pcbThoat);
            groupBox1.Controls.Add(cboLoaiHoaDon);
            groupBox1.Controls.Add(cboKhachHang);
            groupBox1.Controls.Add(cboNhanVien);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(991, 111);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(440, 478);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin hóa đơn";
            // 
            // pcbThemKhachHang
            // 
            pcbThemKhachHang.Image = Properties.Resources.add;
            pcbThemKhachHang.Location = new Point(6, 224);
            pcbThemKhachHang.Name = "pcbThemKhachHang";
            pcbThemKhachHang.Size = new Size(39, 35);
            pcbThemKhachHang.SizeMode = PictureBoxSizeMode.Zoom;
            pcbThemKhachHang.TabIndex = 31;
            pcbThemKhachHang.TabStop = false;
            pcbThemKhachHang.Click += pcbThemKhachHang_Click;
            // 
            // pcbInHoaDon
            // 
            pcbInHoaDon.BackColor = Color.PowderBlue;
            pcbInHoaDon.Image = Properties.Resources.invoiec;
            pcbInHoaDon.Location = new Point(300, 99);
            pcbInHoaDon.Name = "pcbInHoaDon";
            pcbInHoaDon.Size = new Size(107, 48);
            pcbInHoaDon.SizeMode = PictureBoxSizeMode.Zoom;
            pcbInHoaDon.TabIndex = 26;
            pcbInHoaDon.TabStop = false;
            pcbInHoaDon.Click += pcbInHoaDon_Click;
            // 
            // pcbXuat
            // 
            pcbXuat.BackColor = Color.PowderBlue;
            pcbXuat.Image = Properties.Resources.export;
            pcbXuat.Location = new Point(302, 417);
            pcbXuat.Name = "pcbXuat";
            pcbXuat.Size = new Size(107, 48);
            pcbXuat.SizeMode = PictureBoxSizeMode.Zoom;
            pcbXuat.TabIndex = 30;
            pcbXuat.TabStop = false;
            pcbXuat.Click += pcbXuat_Click;
            // 
            // pcbLuu
            // 
            pcbLuu.BackColor = Color.PowderBlue;
            pcbLuu.Image = Properties.Resources.save;
            pcbLuu.Location = new Point(38, 99);
            pcbLuu.Name = "pcbLuu";
            pcbLuu.Size = new Size(107, 48);
            pcbLuu.SizeMode = PictureBoxSizeMode.Zoom;
            pcbLuu.TabIndex = 27;
            pcbLuu.TabStop = false;
            pcbLuu.Click += pcbLuu_Click;
            // 
            // pcbNhap
            // 
            pcbNhap.BackColor = Color.PowderBlue;
            pcbNhap.Image = Properties.Resources.import;
            pcbNhap.Location = new Point(154, 417);
            pcbNhap.Name = "pcbNhap";
            pcbNhap.Size = new Size(107, 48);
            pcbNhap.SizeMode = PictureBoxSizeMode.Zoom;
            pcbNhap.TabIndex = 29;
            pcbNhap.TabStop = false;
            pcbNhap.Click += pcbNhap_Click;
            // 
            // txtGhiChuHoaDon
            // 
            txtGhiChuHoaDon.Location = new Point(162, 348);
            txtGhiChuHoaDon.Name = "txtGhiChuHoaDon";
            txtGhiChuHoaDon.Size = new Size(253, 27);
            txtGhiChuHoaDon.TabIndex = 2;
            // 
            // pcbThoat
            // 
            pcbThoat.BackColor = Color.PowderBlue;
            pcbThoat.Image = Properties.Resources.exit;
            pcbThoat.Location = new Point(14, 417);
            pcbThoat.Name = "pcbThoat";
            pcbThoat.Size = new Size(109, 48);
            pcbThoat.SizeMode = PictureBoxSizeMode.Zoom;
            pcbThoat.TabIndex = 28;
            pcbThoat.TabStop = false;
            pcbThoat.Click += pcbThoat_Click;
            // 
            // cboLoaiHoaDon
            // 
            cboLoaiHoaDon.FormattingEnabled = true;
            cboLoaiHoaDon.Location = new Point(160, 292);
            cboLoaiHoaDon.Name = "cboLoaiHoaDon";
            cboLoaiHoaDon.Size = new Size(253, 27);
            cboLoaiHoaDon.TabIndex = 1;
            cboLoaiHoaDon.SelectedIndexChanged += cboLoaiHoaDon_SelectedIndexChanged;
            // 
            // cboKhachHang
            // 
            cboKhachHang.FormattingEnabled = true;
            cboKhachHang.Location = new Point(160, 232);
            cboKhachHang.Name = "cboKhachHang";
            cboKhachHang.Size = new Size(253, 27);
            cboKhachHang.TabIndex = 1;
            // 
            // cboNhanVien
            // 
            cboNhanVien.FormattingEnabled = true;
            cboNhanVien.Location = new Point(160, 177);
            cboNhanVien.Name = "cboNhanVien";
            cboNhanVien.Size = new Size(253, 27);
            cboNhanVien.TabIndex = 1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.White;
            label7.Location = new Point(44, 300);
            label7.Name = "label7";
            label7.Size = new Size(103, 19);
            label7.TabIndex = 0;
            label7.Text = "Loại hóa đơn:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Location = new Point(22, 351);
            label2.Name = "label2";
            label2.Size = new Size(125, 19);
            label2.TabIndex = 0;
            label2.Text = "Ghi chú hóa đơn:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.White;
            label3.Location = new Point(53, 235);
            label3.Name = "label3";
            label3.Size = new Size(92, 19);
            label3.TabIndex = 0;
            label3.Text = "Khách hàng:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.Location = new Point(40, 180);
            label1.Name = "label1";
            label1.Size = new Size(105, 19);
            label1.TabIndex = 0;
            label1.Text = "Nhân viên lập:";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.PowderBlue;
            groupBox2.Controls.Add(pcbXoa);
            groupBox2.Controls.Add(pcbXacNhanBan);
            groupBox2.Controls.Add(dgvHoaDonBan_CT);
            groupBox2.Controls.Add(numSoLuongBan);
            groupBox2.Controls.Add(numDonGiaBan);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(cboSanPham);
            groupBox2.Location = new Point(7, 111);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(986, 478);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thông tin chi tiết hóa đơn";
            // 
            // pcbXoa
            // 
            pcbXoa.BackColor = Color.PowderBlue;
            pcbXoa.Image = Properties.Resources.delete;
            pcbXoa.Location = new Point(845, 36);
            pcbXoa.Name = "pcbXoa";
            pcbXoa.Size = new Size(114, 49);
            pcbXoa.SizeMode = PictureBoxSizeMode.Zoom;
            pcbXoa.TabIndex = 14;
            pcbXoa.TabStop = false;
            pcbXoa.Click += pcbXoa_Click;
            // 
            // pcbXacNhanBan
            // 
            pcbXacNhanBan.BackColor = Color.PowderBlue;
            pcbXacNhanBan.Image = Properties.Resources.xacnhan;
            pcbXacNhanBan.Location = new Point(709, 36);
            pcbXacNhanBan.Name = "pcbXacNhanBan";
            pcbXacNhanBan.Size = new Size(114, 51);
            pcbXacNhanBan.SizeMode = PictureBoxSizeMode.Zoom;
            pcbXacNhanBan.TabIndex = 15;
            pcbXacNhanBan.TabStop = false;
            pcbXacNhanBan.Click += pcbXacNhanBan_Click;
            // 
            // dgvHoaDonBan_CT
            // 
            dgvHoaDonBan_CT.AllowUserToAddRows = false;
            dgvHoaDonBan_CT.AllowUserToDeleteRows = false;
            dgvHoaDonBan_CT.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHoaDonBan_CT.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHoaDonBan_CT.Columns.AddRange(new DataGridViewColumn[] { colId, TenSanPham, SoLuongBan, DonGiaBan, ThanhTien });
            dgvHoaDonBan_CT.Location = new Point(0, 93);
            dgvHoaDonBan_CT.MultiSelect = false;
            dgvHoaDonBan_CT.Name = "dgvHoaDonBan_CT";
            dgvHoaDonBan_CT.RowHeadersWidth = 51;
            dgvHoaDonBan_CT.Size = new Size(986, 385);
            dgvHoaDonBan_CT.TabIndex = 6;
            // 
            // numSoLuongBan
            // 
            numSoLuongBan.Location = new Point(453, 60);
            numSoLuongBan.Maximum = new decimal(new int[] { 1215752192, 23, 0, 0 });
            numSoLuongBan.Name = "numSoLuongBan";
            numSoLuongBan.Size = new Size(150, 27);
            numSoLuongBan.TabIndex = 4;
            // 
            // numDonGiaBan
            // 
            numDonGiaBan.Location = new Point(242, 60);
            numDonGiaBan.Maximum = new decimal(new int[] { 1215752192, 23, 0, 0 });
            numDonGiaBan.Name = "numDonGiaBan";
            numDonGiaBan.Size = new Size(150, 27);
            numDonGiaBan.TabIndex = 4;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.White;
            label6.Location = new Point(453, 37);
            label6.Name = "label6";
            label6.Size = new Size(102, 19);
            label6.TabIndex = 3;
            label6.Text = "Số lượng bán:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.White;
            label5.Location = new Point(242, 37);
            label5.Name = "label5";
            label5.Size = new Size(94, 19);
            label5.TabIndex = 3;
            label5.Text = "Đơn giá bán:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.White;
            label4.Location = new Point(20, 37);
            label4.Name = "label4";
            label4.Size = new Size(78, 19);
            label4.TabIndex = 3;
            label4.Text = "Sản phẩm:";
            // 
            // cboSanPham
            // 
            cboSanPham.FormattingEnabled = true;
            cboSanPham.Location = new Point(20, 60);
            cboSanPham.Name = "cboSanPham";
            cboSanPham.Size = new Size(164, 27);
            cboSanPham.TabIndex = 1;
            cboSanPham.SelectionChangeCommitted += cboSanPham_SelectionChangeCommitted;
            // 
            // label8
            // 
            label8.BackColor = Color.PowderBlue;
            label8.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(408, 24);
            label8.Name = "label8";
            label8.Size = new Size(585, 45);
            label8.TabIndex = 2;
            label8.Text = "QUẢN LÝ HÓA ĐƠN BÁN CHI TIẾT";
            // 
            // colId
            // 
            colId.DataPropertyName = "SanPhamID";
            colId.HeaderText = "Mã SP";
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
            // SoLuongBan
            // 
            SoLuongBan.DataPropertyName = "SoLuongBan";
            SoLuongBan.HeaderText = "SL";
            SoLuongBan.MinimumWidth = 6;
            SoLuongBan.Name = "SoLuongBan";
            // 
            // DonGiaBan
            // 
            DonGiaBan.DataPropertyName = "DonGiaBan";
            DonGiaBan.HeaderText = "Đơn giá ";
            DonGiaBan.MinimumWidth = 6;
            DonGiaBan.Name = "DonGiaBan";
            // 
            // ThanhTien
            // 
            ThanhTien.DataPropertyName = "ThanhTien";
            ThanhTien.HeaderText = "Thành tiền";
            ThanhTien.MinimumWidth = 6;
            ThanhTien.Name = "ThanhTien";
            // 
            // HoaDonBan_CTForm
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MediumTurquoise;
            ClientSize = new Size(1443, 654);
            Controls.Add(label8);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "HoaDonBan_CTForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hóa Đơn Bán Chi Tiết";
            Load += HoaDonBan_CTForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pcbThemKhachHang).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbInHoaDon).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbXuat).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbLuu).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbNhap).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbThoat).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pcbXoa).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbXacNhanBan).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDonBan_CT).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuongBan).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDonGiaBan).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtGhiChuHoaDon;
        private ComboBox cboKhachHang;
        private ComboBox cboNhanVien;
        private Label label2;
        private Label label3;
        private Label label1;
        private GroupBox groupBox2;
        private NumericUpDown numSoLuongBan;
        private NumericUpDown numDonGiaBan;
        private Label label6;
        private Label label5;
        private Label label4;
        private ComboBox cboSanPham;
        private DataGridView dgvHoaDonBan_CT;
        private PictureBox pcbLuu;
        private PictureBox pcbInHoaDon;
        private PictureBox pcbThoat;
        private PictureBox pcbXuat;
        private PictureBox pcbNhap;
        private PictureBox pcbXacNhanBan;
        private PictureBox pcbXoa;
        private ComboBox cboLoaiHoaDon;
        private Label label7;
        private Label label8;
        private PictureBox pcbThemKhachHang;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn TenSanPham;
        private DataGridViewTextBoxColumn SoLuongBan;
        private DataGridViewTextBoxColumn DonGiaBan;
        private DataGridViewTextBoxColumn ThanhTien;
    }
}