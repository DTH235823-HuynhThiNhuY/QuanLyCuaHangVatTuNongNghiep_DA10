namespace QuanLyCuaHangVatTuNongNghiep
{
    partial class KhoHangForm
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
            cboSanPham = new ComboBox();
            label2 = new Label();
            numSoLuong = new NumericUpDown();
            label3 = new Label();
            label4 = new Label();
            groupBox1 = new GroupBox();
            pcbHuyBo = new PictureBox();
            pcbXuat = new PictureBox();
            pcbNhap = new PictureBox();
            txtTimKiem = new TextBox();
            pcbTimKiem = new PictureBox();
            dtpNgayCapNhat = new DateTimePicker();
            pcbThoat = new PictureBox();
            pcbLuu = new PictureBox();
            pcbSua = new PictureBox();
            pcbXoa = new PictureBox();
            pcbThem = new PictureBox();
            groupBox2 = new GroupBox();
            dgvKhoHang = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            TenSanPham = new DataGridViewTextBoxColumn();
            SoLuongTon = new DataGridViewTextBoxColumn();
            NgayCapNhat = new DataGridViewTextBoxColumn();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pcbHuyBo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbXuat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbNhap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbTimKiem).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbThoat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbLuu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbSua).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbXoa).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbThem).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhoHang).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.Location = new Point(43, 51);
            label1.Name = "label1";
            label1.Size = new Size(78, 19);
            label1.TabIndex = 0;
            label1.Text = "Sản phẩm:";
            // 
            // cboSanPham
            // 
            cboSanPham.BackColor = Color.White;
            cboSanPham.FormattingEnabled = true;
            cboSanPham.Location = new Point(133, 48);
            cboSanPham.Name = "cboSanPham";
            cboSanPham.Size = new Size(328, 27);
            cboSanPham.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Location = new Point(20, 92);
            label2.Name = "label2";
            label2.Size = new Size(101, 19);
            label2.TabIndex = 0;
            label2.Text = "Số lượng tồn:";
            // 
            // numSoLuong
            // 
            numSoLuong.BackColor = Color.White;
            numSoLuong.Location = new Point(133, 88);
            numSoLuong.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numSoLuong.Name = "numSoLuong";
            numSoLuong.Size = new Size(328, 27);
            numSoLuong.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.White;
            label3.Location = new Point(13, 174);
            label3.Name = "label3";
            label3.Size = new Size(108, 19);
            label3.TabIndex = 0;
            label3.Text = "Ngày cập nhật:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.White;
            label4.Location = new Point(42, 133);
            label4.Name = "label4";
            label4.Size = new Size(78, 19);
            label4.TabIndex = 0;
            label4.Text = "Tim kiếm:";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.PowderBlue;
            groupBox1.Controls.Add(pcbHuyBo);
            groupBox1.Controls.Add(pcbXuat);
            groupBox1.Controls.Add(pcbNhap);
            groupBox1.Controls.Add(txtTimKiem);
            groupBox1.Controls.Add(pcbTimKiem);
            groupBox1.Controls.Add(dtpNgayCapNhat);
            groupBox1.Controls.Add(pcbThoat);
            groupBox1.Controls.Add(cboSanPham);
            groupBox1.Controls.Add(pcbLuu);
            groupBox1.Controls.Add(numSoLuong);
            groupBox1.Controls.Add(pcbSua);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(pcbXoa);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(pcbThem);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(916, 119);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(475, 499);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin kho hàng";
            // 
            // pcbHuyBo
            // 
            pcbHuyBo.Image = Properties.Resources.huyTimKiem;
            pcbHuyBo.Location = new Point(194, 368);
            pcbHuyBo.Name = "pcbHuyBo";
            pcbHuyBo.Size = new Size(90, 75);
            pcbHuyBo.SizeMode = PictureBoxSizeMode.Zoom;
            pcbHuyBo.TabIndex = 19;
            pcbHuyBo.TabStop = false;
            pcbHuyBo.Click += pcbHuybo_Click_1;
            // 
            // pcbXuat
            // 
            pcbXuat.BackColor = Color.PowderBlue;
            pcbXuat.Image = Properties.Resources.export;
            pcbXuat.Location = new Point(365, 295);
            pcbXuat.Name = "pcbXuat";
            pcbXuat.Size = new Size(96, 51);
            pcbXuat.SizeMode = PictureBoxSizeMode.Zoom;
            pcbXuat.TabIndex = 16;
            pcbXuat.TabStop = false;
            pcbXuat.Click += pcbXuat_Click;
            // 
            // pcbNhap
            // 
            pcbNhap.BackColor = Color.PowderBlue;
            pcbNhap.Image = Properties.Resources.import;
            pcbNhap.Location = new Point(249, 293);
            pcbNhap.Name = "pcbNhap";
            pcbNhap.Size = new Size(97, 53);
            pcbNhap.SizeMode = PictureBoxSizeMode.Zoom;
            pcbNhap.TabIndex = 9;
            pcbNhap.TabStop = false;
            pcbNhap.Click += pcbNhap_Click;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(133, 130);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(322, 27);
            txtTimKiem.TabIndex = 4;
            // 
            // pcbTimKiem
            // 
            pcbTimKiem.BackColor = Color.PowderBlue;
            pcbTimKiem.Image = Properties.Resources.search;
            pcbTimKiem.Location = new Point(0, 293);
            pcbTimKiem.Name = "pcbTimKiem";
            pcbTimKiem.Size = new Size(96, 51);
            pcbTimKiem.SizeMode = PictureBoxSizeMode.Zoom;
            pcbTimKiem.TabIndex = 15;
            pcbTimKiem.TabStop = false;
            pcbTimKiem.Click += pcbTimKiem_Click;
            // 
            // dtpNgayCapNhat
            // 
            dtpNgayCapNhat.Format = DateTimePickerFormat.Short;
            dtpNgayCapNhat.Location = new Point(133, 174);
            dtpNgayCapNhat.Name = "dtpNgayCapNhat";
            dtpNgayCapNhat.Size = new Size(139, 27);
            dtpNgayCapNhat.TabIndex = 3;
            // 
            // pcbThoat
            // 
            pcbThoat.BackColor = Color.PowderBlue;
            pcbThoat.Image = Properties.Resources.exit;
            pcbThoat.Location = new Point(123, 293);
            pcbThoat.Name = "pcbThoat";
            pcbThoat.Size = new Size(96, 53);
            pcbThoat.SizeMode = PictureBoxSizeMode.Zoom;
            pcbThoat.TabIndex = 14;
            pcbThoat.TabStop = false;
            pcbThoat.Click += pcbThoat_Click;
            // 
            // pcbLuu
            // 
            pcbLuu.BackColor = Color.PowderBlue;
            pcbLuu.Image = Properties.Resources.save;
            pcbLuu.Location = new Point(123, 220);
            pcbLuu.Name = "pcbLuu";
            pcbLuu.Size = new Size(97, 53);
            pcbLuu.SizeMode = PictureBoxSizeMode.Zoom;
            pcbLuu.TabIndex = 13;
            pcbLuu.TabStop = false;
            pcbLuu.Click += pcbLuu_Click;
            // 
            // pcbSua
            // 
            pcbSua.BackColor = Color.PowderBlue;
            pcbSua.Image = Properties.Resources.settings;
            pcbSua.Location = new Point(250, 220);
            pcbSua.Name = "pcbSua";
            pcbSua.Size = new Size(96, 53);
            pcbSua.SizeMode = PictureBoxSizeMode.Zoom;
            pcbSua.TabIndex = 12;
            pcbSua.TabStop = false;
            pcbSua.Click += pcbSua_Click;
            // 
            // pcbXoa
            // 
            pcbXoa.BackColor = Color.PowderBlue;
            pcbXoa.Image = Properties.Resources.delete;
            pcbXoa.Location = new Point(365, 220);
            pcbXoa.Name = "pcbXoa";
            pcbXoa.Size = new Size(96, 53);
            pcbXoa.SizeMode = PictureBoxSizeMode.Zoom;
            pcbXoa.TabIndex = 11;
            pcbXoa.TabStop = false;
            pcbXoa.Click += pcbXoa_Click;
            // 
            // pcbThem
            // 
            pcbThem.BackColor = Color.PowderBlue;
            pcbThem.BackgroundImageLayout = ImageLayout.None;
            pcbThem.Image = Properties.Resources.add;
            pcbThem.Location = new Point(0, 220);
            pcbThem.Name = "pcbThem";
            pcbThem.Size = new Size(96, 53);
            pcbThem.SizeMode = PictureBoxSizeMode.Zoom;
            pcbThem.TabIndex = 10;
            pcbThem.TabStop = false;
            pcbThem.Click += pcbThem_Click;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.PowderBlue;
            groupBox2.Controls.Add(dgvKhoHang);
            groupBox2.Location = new Point(2, 116);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(908, 502);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách kho hàng";
            // 
            // dgvKhoHang
            // 
            dgvKhoHang.AllowUserToAddRows = false;
            dgvKhoHang.AllowUserToDeleteRows = false;
            dgvKhoHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhoHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKhoHang.Columns.AddRange(new DataGridViewColumn[] { colId, TenSanPham, SoLuongTon, NgayCapNhat });
            dgvKhoHang.Dock = DockStyle.Fill;
            dgvKhoHang.Location = new Point(3, 23);
            dgvKhoHang.MultiSelect = false;
            dgvKhoHang.Name = "dgvKhoHang";
            dgvKhoHang.RowHeadersWidth = 51;
            dgvKhoHang.Size = new Size(902, 476);
            dgvKhoHang.TabIndex = 0;
            dgvKhoHang.CellClick += dgvKhoHang_CellClick;
            dgvKhoHang.RowPostPaint += dgvKhoHang_RowPostPaint;
            // 
            // colId
            // 
            colId.DataPropertyName = "Id";
            colId.HeaderText = "Mã kho";
            colId.MinimumWidth = 6;
            colId.Name = "colId";
            // 
            // TenSanPham
            // 
            TenSanPham.HeaderText = "Tên sản phẩm";
            TenSanPham.MinimumWidth = 6;
            TenSanPham.Name = "TenSanPham";
            // 
            // SoLuongTon
            // 
            SoLuongTon.HeaderText = "Số lượng";
            SoLuongTon.MinimumWidth = 6;
            SoLuongTon.Name = "SoLuongTon";
            // 
            // NgayCapNhat
            // 
            NgayCapNhat.HeaderText = "Ngày cập nhật";
            NgayCapNhat.MinimumWidth = 6;
            NgayCapNhat.Name = "NgayCapNhat";
            // 
            // label5
            // 
            label5.BackColor = Color.PowderBlue;
            label5.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(534, 18);
            label5.Name = "label5";
            label5.Size = new Size(373, 45);
            label5.TabIndex = 5;
            label5.Text = "QUẢN LÝ KHO HÀNG";
            // 
            // KhoHangForm
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MediumTurquoise;
            ClientSize = new Size(1453, 705);
            Controls.Add(label5);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "KhoHangForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kho Hàng";
            Load += KhoHang_Load;
            Click += pcbHuybo_Click_1;
            ((System.ComponentModel.ISupportInitialize)numSoLuong).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pcbHuyBo).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbXuat).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbNhap).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbTimKiem).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbThoat).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbLuu).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbSua).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbXoa).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbThem).EndInit();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvKhoHang).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private ComboBox cboSanPham;
        private Label label2;
        private NumericUpDown numSoLuong;
        private Label label3;
        private Label label4;
        private GroupBox groupBox1;
        private TextBox txtTimKiem;
        private DateTimePicker dtpNgayCapNhat;
        private GroupBox groupBox2;
        private DataGridView dgvKhoHang;
        private PictureBox pcbXuat;
        private PictureBox pcbNhap;
        private PictureBox pcbTimKiem;
        private PictureBox pcbThoat;
        private PictureBox pcbLuu;
        private PictureBox pcbSua;
        private PictureBox pcbXoa;
        private PictureBox pcbThem;
       // private PictureBox pcbHuyBo;
        //private PictureBox pictureBox1;
        private Label label5;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn TenSanPham;
        private DataGridViewTextBoxColumn SoLuongTon;
        private DataGridViewTextBoxColumn NgayCapNhat;
        private PictureBox pcbHuyBo;
    }
}