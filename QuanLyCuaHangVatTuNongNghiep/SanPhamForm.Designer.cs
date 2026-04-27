namespace QuanLyCuaHangVatTuNongNghiep
{
    partial class SanPhamForm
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
            pcbHuyBo = new PictureBox();
            picHinhAnh = new PictureBox();
            btnDoiAnh = new Button();
            dtpHanSuDung = new DateTimePicker();
            numSoLuongTon = new NumericUpDown();
            numGiaBan = new NumericUpDown();
            numGiaNhap = new NumericUpDown();
            cboNhaCungCap = new ComboBox();
            cboLoaiSanPham = new ComboBox();
            txtDonViTinh = new TextBox();
            txtTenSanPham = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label8 = new Label();
            label7 = new Label();
            label3 = new Label();
            label6 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            dgvSanPham = new DataGridView();
            AnhHienThi = new DataGridViewImageColumn();
            colId = new DataGridViewTextBoxColumn();
            TenSanPham = new DataGridViewTextBoxColumn();
            LoaiSanPham = new DataGridViewTextBoxColumn();
            DonViTinh = new DataGridViewTextBoxColumn();
            SoLuongTon = new DataGridViewTextBoxColumn();
            GiaNhap = new DataGridViewTextBoxColumn();
            GiaBan = new DataGridViewTextBoxColumn();
            NhaCungCap = new DataGridViewTextBoxColumn();
            pcbThem = new PictureBox();
            pcbXoa = new PictureBox();
            pcbSua = new PictureBox();
            pcbLuu = new PictureBox();
            pcbThoat = new PictureBox();
            pcbTimKiem = new PictureBox();
            pcbNhap = new PictureBox();
            pcbXuat = new PictureBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pcbHuyBo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picHinhAnh).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuongTon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numGiaBan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numGiaNhap).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSanPham).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbThem).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbXoa).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbSua).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbLuu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbThoat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbTimKiem).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbNhap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbXuat).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.PowderBlue;
            groupBox1.Controls.Add(pcbHuyBo);
            groupBox1.Controls.Add(picHinhAnh);
            groupBox1.Controls.Add(btnDoiAnh);
            groupBox1.Controls.Add(dtpHanSuDung);
            groupBox1.Controls.Add(numSoLuongTon);
            groupBox1.Controls.Add(numGiaBan);
            groupBox1.Controls.Add(numGiaNhap);
            groupBox1.Controls.Add(cboNhaCungCap);
            groupBox1.Controls.Add(cboLoaiSanPham);
            groupBox1.Controls.Add(txtDonViTinh);
            groupBox1.Controls.Add(txtTenSanPham);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(108, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1392, 273);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin sản phẩm";
            // 
            // pcbHuyBo
            // 
            pcbHuyBo.Image = Properties.Resources.huyTimKiem;
            pcbHuyBo.Location = new Point(1059, 147);
            pcbHuyBo.Name = "pcbHuyBo";
            pcbHuyBo.Size = new Size(106, 98);
            pcbHuyBo.SizeMode = PictureBoxSizeMode.Zoom;
            pcbHuyBo.TabIndex = 8;
            pcbHuyBo.TabStop = false;
            pcbHuyBo.Click += pcbHuyBo_Click;
            // 
            // picHinhAnh
            // 
            picHinhAnh.BackColor = Color.White;
            picHinhAnh.Location = new Point(825, 39);
            picHinhAnh.Name = "picHinhAnh";
            picHinhAnh.Size = new Size(208, 179);
            picHinhAnh.SizeMode = PictureBoxSizeMode.Zoom;
            picHinhAnh.TabIndex = 5;
            picHinhAnh.TabStop = false;
            // 
            // btnDoiAnh
            // 
            btnDoiAnh.Location = new Point(1059, 39);
            btnDoiAnh.Name = "btnDoiAnh";
            btnDoiAnh.Size = new Size(106, 28);
            btnDoiAnh.TabIndex = 1;
            btnDoiAnh.Text = "Đổi ảnh";
            btnDoiAnh.UseVisualStyleBackColor = true;
            btnDoiAnh.Click += btnDoiAnh_Click;
            // 
            // dtpHanSuDung
            // 
            dtpHanSuDung.Format = DateTimePickerFormat.Short;
            dtpHanSuDung.Location = new Point(556, 207);
            dtpHanSuDung.Name = "dtpHanSuDung";
            dtpHanSuDung.Size = new Size(240, 27);
            dtpHanSuDung.TabIndex = 4;
            // 
            // numSoLuongTon
            // 
            numSoLuongTon.Location = new Point(556, 28);
            numSoLuongTon.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numSoLuongTon.Name = "numSoLuongTon";
            numSoLuongTon.Size = new Size(240, 27);
            numSoLuongTon.TabIndex = 3;
            // 
            // numGiaBan
            // 
            numGiaBan.Location = new Point(556, 150);
            numGiaBan.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numGiaBan.Name = "numGiaBan";
            numGiaBan.Size = new Size(240, 27);
            numGiaBan.TabIndex = 3;
            // 
            // numGiaNhap
            // 
            numGiaNhap.Location = new Point(556, 86);
            numGiaNhap.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numGiaNhap.Name = "numGiaNhap";
            numGiaNhap.Size = new Size(240, 27);
            numGiaNhap.TabIndex = 3;
            // 
            // cboNhaCungCap
            // 
            cboNhaCungCap.FormattingEnabled = true;
            cboNhaCungCap.Location = new Point(155, 207);
            cboNhaCungCap.Name = "cboNhaCungCap";
            cboNhaCungCap.Size = new Size(239, 27);
            cboNhaCungCap.TabIndex = 2;
            // 
            // cboLoaiSanPham
            // 
            cboLoaiSanPham.FormattingEnabled = true;
            cboLoaiSanPham.Items.AddRange(new object[] { "Thuốc Trừ Sâu", "Thuốc Trừ Bệnh", "Thuốc Diệt Cỏ ", "Phân Bón" });
            cboLoaiSanPham.Location = new Point(154, 86);
            cboLoaiSanPham.Name = "cboLoaiSanPham";
            cboLoaiSanPham.Size = new Size(240, 27);
            cboLoaiSanPham.TabIndex = 2;
            // 
            // txtDonViTinh
            // 
            txtDonViTinh.Location = new Point(154, 147);
            txtDonViTinh.Name = "txtDonViTinh";
            txtDonViTinh.Size = new Size(240, 27);
            txtDonViTinh.TabIndex = 1;
            // 
            // txtTenSanPham
            // 
            txtTenSanPham.Location = new Point(154, 33);
            txtTenSanPham.Name = "txtTenSanPham";
            txtTenSanPham.Size = new Size(240, 27);
            txtTenSanPham.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.White;
            label5.Location = new Point(425, 207);
            label5.Name = "label5";
            label5.Size = new Size(97, 19);
            label5.TabIndex = 0;
            label5.Text = "Hạn sử dụng:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.White;
            label4.Location = new Point(457, 152);
            label4.Name = "label4";
            label4.Size = new Size(65, 19);
            label4.TabIndex = 0;
            label4.Text = "Giá bán:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.White;
            label8.Location = new Point(421, 34);
            label8.Name = "label8";
            label8.Size = new Size(101, 19);
            label8.TabIndex = 0;
            label8.Text = "Số lượng tồn:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.White;
            label7.Location = new Point(13, 210);
            label7.Name = "label7";
            label7.Size = new Size(104, 19);
            label7.TabIndex = 0;
            label7.Text = "Nhà cung cấp:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.White;
            label3.Location = new Point(449, 94);
            label3.Name = "label3";
            label3.Size = new Size(73, 19);
            label3.TabIndex = 0;
            label3.Text = "Giá nhập:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.White;
            label6.Location = new Point(27, 150);
            label6.Name = "label6";
            label6.Size = new Size(89, 19);
            label6.TabIndex = 0;
            label6.Text = "Đơn vị tính:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Location = new Point(6, 94);
            label2.Name = "label2";
            label2.Size = new Size(111, 19);
            label2.TabIndex = 0;
            label2.Text = "Loại sản phẩm:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.Location = new Point(11, 39);
            label1.Name = "label1";
            label1.Size = new Size(105, 19);
            label1.TabIndex = 0;
            label1.Text = "Tên sản phẩm:";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.PowderBlue;
            groupBox2.Controls.Add(dgvSanPham);
            groupBox2.Location = new Point(108, 304);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1416, 532);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách sản phẩm";
            // 
            // dgvSanPham
            // 
            dgvSanPham.AllowUserToAddRows = false;
            dgvSanPham.AllowUserToDeleteRows = false;
            dgvSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSanPham.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSanPham.Columns.AddRange(new DataGridViewColumn[] { AnhHienThi, colId, TenSanPham, LoaiSanPham, DonViTinh, SoLuongTon, GiaNhap, GiaBan, NhaCungCap });
            dgvSanPham.Dock = DockStyle.Fill;
            dgvSanPham.Location = new Point(3, 23);
            dgvSanPham.MultiSelect = false;
            dgvSanPham.Name = "dgvSanPham";
            dgvSanPham.RowHeadersWidth = 51;
            dgvSanPham.Size = new Size(1410, 506);
            dgvSanPham.TabIndex = 0;
            dgvSanPham.CellClick += dgvSanPham_CellClick;
            dgvSanPham.RowPostPaint += dgvSanPham_RowPostPaint;
            // 
            // AnhHienThi
            // 
            AnhHienThi.DataPropertyName = "AnhHienThi";
            AnhHienThi.HeaderText = "Ảnh";
            AnhHienThi.ImageLayout = DataGridViewImageCellLayout.Zoom;
            AnhHienThi.MinimumWidth = 6;
            AnhHienThi.Name = "AnhHienThi";
            AnhHienThi.Resizable = DataGridViewTriState.True;
            AnhHienThi.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // colId
            // 
            colId.DataPropertyName = "ID";
            colId.HeaderText = "Mã";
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
            // LoaiSanPham
            // 
            LoaiSanPham.DataPropertyName = "LoaiSanPham";
            LoaiSanPham.HeaderText = "Loại ";
            LoaiSanPham.MinimumWidth = 6;
            LoaiSanPham.Name = "LoaiSanPham";
            // 
            // DonViTinh
            // 
            DonViTinh.DataPropertyName = "DonViTinh";
            DonViTinh.HeaderText = "ĐVT";
            DonViTinh.MinimumWidth = 6;
            DonViTinh.Name = "DonViTinh";
            // 
            // SoLuongTon
            // 
            SoLuongTon.DataPropertyName = "SoLuongTon";
            SoLuongTon.HeaderText = "Tồn";
            SoLuongTon.MinimumWidth = 6;
            SoLuongTon.Name = "SoLuongTon";
            // 
            // GiaNhap
            // 
            GiaNhap.DataPropertyName = "GiaNhap";
            GiaNhap.HeaderText = "Giá nhập";
            GiaNhap.MinimumWidth = 6;
            GiaNhap.Name = "GiaNhap";
            // 
            // GiaBan
            // 
            GiaBan.DataPropertyName = "GiaBan";
            GiaBan.HeaderText = "Giá bán";
            GiaBan.MinimumWidth = 6;
            GiaBan.Name = "GiaBan";
            // 
            // NhaCungCap
            // 
            NhaCungCap.DataPropertyName = "NhaCungCap";
            NhaCungCap.HeaderText = "Nhà cung cấp";
            NhaCungCap.MinimumWidth = 6;
            NhaCungCap.Name = "NhaCungCap";
            // 
            // pcbThem
            // 
            pcbThem.BackColor = Color.PowderBlue;
            pcbThem.BackgroundImageLayout = ImageLayout.None;
            pcbThem.Image = Properties.Resources.add;
            pcbThem.Location = new Point(2, 40);
            pcbThem.Name = "pcbThem";
            pcbThem.Size = new Size(89, 54);
            pcbThem.SizeMode = PictureBoxSizeMode.Zoom;
            pcbThem.TabIndex = 2;
            pcbThem.TabStop = false;
            pcbThem.Click += pcbThem_Click;
            // 
            // pcbXoa
            // 
            pcbXoa.BackColor = Color.PowderBlue;
            pcbXoa.Image = Properties.Resources.delete;
            pcbXoa.Location = new Point(2, 123);
            pcbXoa.Name = "pcbXoa";
            pcbXoa.Size = new Size(89, 58);
            pcbXoa.SizeMode = PictureBoxSizeMode.Zoom;
            pcbXoa.TabIndex = 3;
            pcbXoa.TabStop = false;
            pcbXoa.Click += pcbXoa_Click;
            // 
            // pcbSua
            // 
            pcbSua.BackColor = Color.PowderBlue;
            pcbSua.Image = Properties.Resources.settings;
            pcbSua.Location = new Point(3, 207);
            pcbSua.Name = "pcbSua";
            pcbSua.Size = new Size(88, 61);
            pcbSua.SizeMode = PictureBoxSizeMode.Zoom;
            pcbSua.TabIndex = 4;
            pcbSua.TabStop = false;
            pcbSua.Click += pcbSua_Click;
            // 
            // pcbLuu
            // 
            pcbLuu.BackColor = Color.PowderBlue;
            pcbLuu.Image = Properties.Resources.save;
            pcbLuu.Location = new Point(1, 291);
            pcbLuu.Name = "pcbLuu";
            pcbLuu.Size = new Size(90, 59);
            pcbLuu.SizeMode = PictureBoxSizeMode.Zoom;
            pcbLuu.TabIndex = 5;
            pcbLuu.TabStop = false;
            pcbLuu.Click += pcbLuu_Click;
            // 
            // pcbThoat
            // 
            pcbThoat.BackColor = Color.PowderBlue;
            pcbThoat.Image = Properties.Resources.exit;
            pcbThoat.Location = new Point(2, 382);
            pcbThoat.Name = "pcbThoat";
            pcbThoat.Size = new Size(89, 61);
            pcbThoat.SizeMode = PictureBoxSizeMode.Zoom;
            pcbThoat.TabIndex = 6;
            pcbThoat.TabStop = false;
            pcbThoat.Click += pcbThoat_Click;
            // 
            // pcbTimKiem
            // 
            pcbTimKiem.BackColor = Color.PowderBlue;
            pcbTimKiem.Image = Properties.Resources.search;
            pcbTimKiem.Location = new Point(1, 476);
            pcbTimKiem.Name = "pcbTimKiem";
            pcbTimKiem.Size = new Size(90, 63);
            pcbTimKiem.SizeMode = PictureBoxSizeMode.Zoom;
            pcbTimKiem.TabIndex = 7;
            pcbTimKiem.TabStop = false;
            pcbTimKiem.Click += pcbTimKiem_Click;
            // 
            // pcbNhap
            // 
            pcbNhap.BackColor = Color.PowderBlue;
            pcbNhap.Image = Properties.Resources.import;
            pcbNhap.Location = new Point(0, 564);
            pcbNhap.Name = "pcbNhap";
            pcbNhap.Size = new Size(91, 63);
            pcbNhap.SizeMode = PictureBoxSizeMode.Zoom;
            pcbNhap.TabIndex = 1;
            pcbNhap.TabStop = false;
            pcbNhap.Click += pcbNhap_Click;
            // 
            // pcbXuat
            // 
            pcbXuat.BackColor = Color.PowderBlue;
            pcbXuat.Image = Properties.Resources.export;
            pcbXuat.Location = new Point(1, 656);
            pcbXuat.Name = "pcbXuat";
            pcbXuat.Size = new Size(90, 59);
            pcbXuat.SizeMode = PictureBoxSizeMode.Zoom;
            pcbXuat.TabIndex = 8;
            pcbXuat.TabStop = false;
            pcbXuat.Click += pcbXuat_Click;
            // 
            // SanPhamForm
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MediumTurquoise;
            ClientSize = new Size(1639, 860);
            Controls.Add(pcbXuat);
            Controls.Add(pcbNhap);
            Controls.Add(pcbTimKiem);
            Controls.Add(pcbThoat);
            Controls.Add(pcbLuu);
            Controls.Add(pcbSua);
            Controls.Add(pcbXoa);
            Controls.Add(pcbThem);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "SanPhamForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sản Phẩm";
            Load += SanPhamForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pcbHuyBo).EndInit();
            ((System.ComponentModel.ISupportInitialize)picHinhAnh).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuongTon).EndInit();
            ((System.ComponentModel.ISupportInitialize)numGiaBan).EndInit();
            ((System.ComponentModel.ISupportInitialize)numGiaNhap).EndInit();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSanPham).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbThem).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbXoa).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbSua).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbLuu).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbThoat).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbTimKiem).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbNhap).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbXuat).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private DateTimePicker dtpHanSuDung;
        private NumericUpDown numGiaNhap;
        private ComboBox cboLoaiSanPham;
        private TextBox txtTenSanPham;
        private Label label1;
        private Label label2;
        private TextBox txtDonViTinh;
        private Label label3;
        private NumericUpDown numGiaBan;
        private Label label5;
        private Label label4;
        private Label label6;
        private ComboBox cboNhaCungCap;
        private Label label7;
        private NumericUpDown numSoLuongTon;
        private Label label8;
        private PictureBox picHinhAnh;
        private GroupBox groupBox2;
        private DataGridView dgvSanPham;
        private Button btnDoiAnh;
        private PictureBox pcbThem;
        private PictureBox pcbXoa;
        private PictureBox pcbSua;
        private PictureBox pcbLuu;
        private PictureBox pcbThoat;
        private PictureBox pcbTimKiem;
        private PictureBox pcbNhap;
        private PictureBox pcbXuat;
        private PictureBox pcbHuyBo;
        private DataGridViewImageColumn AnhHienThi;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn TenSanPham;
        private DataGridViewTextBoxColumn LoaiSanPham;
        private DataGridViewTextBoxColumn DonViTinh;
        private DataGridViewTextBoxColumn SoLuongTon;
        private DataGridViewTextBoxColumn GiaNhap;
        private DataGridViewTextBoxColumn GiaBan;
        private DataGridViewTextBoxColumn NhaCungCap;
    }
}