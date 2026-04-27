namespace QuanLyCuaHangVatTuNongNghiep
{
    partial class CongNoForm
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
            pcbSua = new PictureBox();
            pcbTimKiem = new PictureBox();
            pcbXoa = new PictureBox();
            pcbHuyBo = new PictureBox();
            dtpNgayPhatSinh = new DateTimePicker();
            pcbXuat = new PictureBox();
            pcbThoat = new PictureBox();
            txtGhiChu = new TextBox();
            pcbLuu = new PictureBox();
            pcbNhap = new PictureBox();
            txtConNo = new TextBox();
            txtDaThanhToan = new TextBox();
            pcbThem = new PictureBox();
            txtTongTien = new TextBox();
            cboHoaDon = new ComboBox();
            label3 = new Label();
            label5 = new Label();
            label4 = new Label();
            label6 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            dgvCongNo = new DataGridView();
            Id = new DataGridViewTextBoxColumn();
            HoaDonID = new DataGridViewTextBoxColumn();
            TongTien = new DataGridViewTextBoxColumn();
            DaThanhToan = new DataGridViewTextBoxColumn();
            ConNo = new DataGridViewTextBoxColumn();
            NgayPhatSinh = new DataGridViewTextBoxColumn();
            GhiChu = new DataGridViewTextBoxColumn();
            label7 = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pcbSua).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbTimKiem).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbXoa).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbHuyBo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbXuat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbThoat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbLuu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbNhap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbThem).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCongNo).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.PowderBlue;
            groupBox1.Controls.Add(pcbSua);
            groupBox1.Controls.Add(pcbTimKiem);
            groupBox1.Controls.Add(pcbXoa);
            groupBox1.Controls.Add(pcbHuyBo);
            groupBox1.Controls.Add(dtpNgayPhatSinh);
            groupBox1.Controls.Add(pcbXuat);
            groupBox1.Controls.Add(pcbThoat);
            groupBox1.Controls.Add(txtGhiChu);
            groupBox1.Controls.Add(pcbLuu);
            groupBox1.Controls.Add(pcbNhap);
            groupBox1.Controls.Add(txtConNo);
            groupBox1.Controls.Add(txtDaThanhToan);
            groupBox1.Controls.Add(pcbThem);
            groupBox1.Controls.Add(txtTongTien);
            groupBox1.Controls.Add(cboHoaDon);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(1009, 115);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(482, 629);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin công nợ";
            // 
            // pcbSua
            // 
            pcbSua.BackColor = Color.PowderBlue;
            pcbSua.Image = Properties.Resources.settings;
            pcbSua.Location = new Point(0, 239);
            pcbSua.Name = "pcbSua";
            pcbSua.Size = new Size(87, 48);
            pcbSua.SizeMode = PictureBoxSizeMode.Zoom;
            pcbSua.TabIndex = 20;
            pcbSua.TabStop = false;
            pcbSua.Click += pcbSua_Click;
            // 
            // pcbTimKiem
            // 
            pcbTimKiem.BackColor = Color.PowderBlue;
            pcbTimKiem.Image = Properties.Resources.search;
            pcbTimKiem.Location = new Point(0, 319);
            pcbTimKiem.Name = "pcbTimKiem";
            pcbTimKiem.Size = new Size(87, 49);
            pcbTimKiem.SizeMode = PictureBoxSizeMode.Zoom;
            pcbTimKiem.TabIndex = 23;
            pcbTimKiem.TabStop = false;
            pcbTimKiem.Click += pcbTimKiem_Click;
            // 
            // pcbXoa
            // 
            pcbXoa.BackColor = Color.PowderBlue;
            pcbXoa.Image = Properties.Resources.delete;
            pcbXoa.Location = new Point(0, 400);
            pcbXoa.Name = "pcbXoa";
            pcbXoa.Size = new Size(87, 50);
            pcbXoa.SizeMode = PictureBoxSizeMode.Zoom;
            pcbXoa.TabIndex = 19;
            pcbXoa.TabStop = false;
            pcbXoa.Click += pcbXoa_Click;
            // 
            // pcbHuyBo
            // 
            pcbHuyBo.BackColor = Color.PowderBlue;
            pcbHuyBo.Image = Properties.Resources.huyTimKiem;
            pcbHuyBo.Location = new Point(0, 485);
            pcbHuyBo.Name = "pcbHuyBo";
            pcbHuyBo.Size = new Size(87, 48);
            pcbHuyBo.SizeMode = PictureBoxSizeMode.Zoom;
            pcbHuyBo.TabIndex = 10;
            pcbHuyBo.TabStop = false;
            pcbHuyBo.Click += pcbHuyBo_Click;
            // 
            // dtpNgayPhatSinh
            // 
            dtpNgayPhatSinh.Format = DateTimePickerFormat.Short;
            dtpNgayPhatSinh.Location = new Point(200, 285);
            dtpNgayPhatSinh.Name = "dtpNgayPhatSinh";
            dtpNgayPhatSinh.Size = new Size(255, 27);
            dtpNgayPhatSinh.TabIndex = 3;
            // 
            // pcbXuat
            // 
            pcbXuat.BackColor = Color.PowderBlue;
            pcbXuat.Image = Properties.Resources.export;
            pcbXuat.Location = new Point(351, 485);
            pcbXuat.Name = "pcbXuat";
            pcbXuat.Size = new Size(97, 48);
            pcbXuat.SizeMode = PictureBoxSizeMode.Zoom;
            pcbXuat.TabIndex = 24;
            pcbXuat.TabStop = false;
            pcbXuat.Click += pcbXuat_Click;
            // 
            // pcbThoat
            // 
            pcbThoat.BackColor = Color.PowderBlue;
            pcbThoat.Image = Properties.Resources.exit;
            pcbThoat.Location = new Point(109, 485);
            pcbThoat.Name = "pcbThoat";
            pcbThoat.Size = new Size(87, 48);
            pcbThoat.SizeMode = PictureBoxSizeMode.Zoom;
            pcbThoat.TabIndex = 22;
            pcbThoat.TabStop = false;
            pcbThoat.Click += pcbThoat_Click;
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(200, 392);
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(255, 27);
            txtGhiChu.TabIndex = 2;
            // 
            // pcbLuu
            // 
            pcbLuu.BackColor = Color.PowderBlue;
            pcbLuu.Image = Properties.Resources.save;
            pcbLuu.Location = new Point(0, 160);
            pcbLuu.Name = "pcbLuu";
            pcbLuu.Size = new Size(87, 48);
            pcbLuu.SizeMode = PictureBoxSizeMode.Zoom;
            pcbLuu.TabIndex = 21;
            pcbLuu.TabStop = false;
            pcbLuu.Click += pcbLuu_Click;
            // 
            // pcbNhap
            // 
            pcbNhap.BackColor = Color.PowderBlue;
            pcbNhap.Image = Properties.Resources.import;
            pcbNhap.Location = new Point(243, 485);
            pcbNhap.Name = "pcbNhap";
            pcbNhap.Size = new Size(87, 48);
            pcbNhap.SizeMode = PictureBoxSizeMode.Zoom;
            pcbNhap.TabIndex = 17;
            pcbNhap.TabStop = false;
            pcbNhap.Click += pcbNhap_Click;
            // 
            // txtConNo
            // 
            txtConNo.Location = new Point(200, 339);
            txtConNo.Name = "txtConNo";
            txtConNo.ReadOnly = true;
            txtConNo.Size = new Size(255, 27);
            txtConNo.TabIndex = 2;
            // 
            // txtDaThanhToan
            // 
            txtDaThanhToan.Location = new Point(200, 225);
            txtDaThanhToan.Name = "txtDaThanhToan";
            txtDaThanhToan.Size = new Size(255, 27);
            txtDaThanhToan.TabIndex = 2;
            // 
            // pcbThem
            // 
            pcbThem.BackColor = Color.PowderBlue;
            pcbThem.BackgroundImageLayout = ImageLayout.None;
            pcbThem.Image = Properties.Resources.add;
            pcbThem.Location = new Point(0, 82);
            pcbThem.Name = "pcbThem";
            pcbThem.Size = new Size(87, 48);
            pcbThem.SizeMode = PictureBoxSizeMode.Zoom;
            pcbThem.TabIndex = 18;
            pcbThem.TabStop = false;
            pcbThem.Click += pcbThem_Click;
            // 
            // txtTongTien
            // 
            txtTongTien.Location = new Point(200, 170);
            txtTongTien.Name = "txtTongTien";
            txtTongTien.Size = new Size(255, 27);
            txtTongTien.TabIndex = 2;
            // 
            // cboHoaDon
            // 
            cboHoaDon.FormattingEnabled = true;
            cboHoaDon.Location = new Point(200, 119);
            cboHoaDon.Name = "cboHoaDon";
            cboHoaDon.Size = new Size(255, 27);
            cboHoaDon.TabIndex = 1;
            cboHoaDon.SelectedIndexChanged += cboHoaDon_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.White;
            label3.Location = new Point(76, 291);
            label3.Name = "label3";
            label3.Size = new Size(113, 19);
            label3.TabIndex = 0;
            label3.Text = "Ngày phát sinh:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.White;
            label5.Location = new Point(122, 400);
            label5.Name = "label5";
            label5.Size = new Size(67, 19);
            label5.TabIndex = 0;
            label5.Text = "Ghi chú:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.White;
            label4.Location = new Point(126, 342);
            label4.Name = "label4";
            label4.Size = new Size(63, 19);
            label4.TabIndex = 0;
            label4.Text = "Còn nợ:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.White;
            label6.Location = new Point(88, 233);
            label6.Name = "label6";
            label6.Size = new Size(106, 19);
            label6.TabIndex = 0;
            label6.Text = "Đã thanh toán:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Location = new Point(116, 178);
            label2.Name = "label2";
            label2.Size = new Size(78, 19);
            label2.TabIndex = 0;
            label2.Text = "Tổng tiền:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.Location = new Point(122, 127);
            label1.Name = "label1";
            label1.Size = new Size(72, 19);
            label1.TabIndex = 0;
            label1.Text = "Hóa đơn:";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.PowderBlue;
            groupBox2.Controls.Add(dgvCongNo);
            groupBox2.Location = new Point(2, 115);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1004, 632);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách công nợ";
            // 
            // dgvCongNo
            // 
            dgvCongNo.AllowUserToAddRows = false;
            dgvCongNo.AllowUserToDeleteRows = false;
            dgvCongNo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCongNo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCongNo.Columns.AddRange(new DataGridViewColumn[] { Id, HoaDonID, TongTien, DaThanhToan, ConNo, NgayPhatSinh, GhiChu });
            dgvCongNo.Dock = DockStyle.Fill;
            dgvCongNo.GridColor = SystemColors.ButtonShadow;
            dgvCongNo.Location = new Point(3, 23);
            dgvCongNo.MultiSelect = false;
            dgvCongNo.Name = "dgvCongNo";
            dgvCongNo.RowHeadersWidth = 51;
            dgvCongNo.Size = new Size(998, 606);
            dgvCongNo.TabIndex = 0;
            dgvCongNo.CellClick += dgvCongNo_CellClick;
            // 
            // Id
            // 
            Id.DataPropertyName = "Id";
            Id.HeaderText = "Mã CN";
            Id.MinimumWidth = 6;
            Id.Name = "Id";
            // 
            // HoaDonID
            // 
            HoaDonID.DataPropertyName = "HoaDonID";
            HoaDonID.HeaderText = "Mã HD";
            HoaDonID.MinimumWidth = 6;
            HoaDonID.Name = "HoaDonID";
            // 
            // TongTien
            // 
            TongTien.DataPropertyName = "TongTien";
            TongTien.HeaderText = "Tổng tiền";
            TongTien.MinimumWidth = 6;
            TongTien.Name = "TongTien";
            // 
            // DaThanhToan
            // 
            DaThanhToan.DataPropertyName = "DaThanhToan";
            DaThanhToan.HeaderText = "Đã trả";
            DaThanhToan.MinimumWidth = 6;
            DaThanhToan.Name = "DaThanhToan";
            // 
            // ConNo
            // 
            ConNo.DataPropertyName = "ConNo";
            ConNo.HeaderText = "Còn nợ";
            ConNo.MinimumWidth = 6;
            ConNo.Name = "ConNo";
            // 
            // NgayPhatSinh
            // 
            NgayPhatSinh.DataPropertyName = "NgayPhatSinh";
            NgayPhatSinh.HeaderText = "Ngày ghi";
            NgayPhatSinh.MinimumWidth = 6;
            NgayPhatSinh.Name = "NgayPhatSinh";
            // 
            // GhiChu
            // 
            GhiChu.DataPropertyName = "GhiChu";
            GhiChu.HeaderText = "Ghi chú";
            GhiChu.MinimumWidth = 6;
            GhiChu.Name = "GhiChu";
            // 
            // label7
            // 
            label7.BackColor = Color.PowderBlue;
            label7.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(564, 28);
            label7.Name = "label7";
            label7.Size = new Size(346, 43);
            label7.TabIndex = 2;
            label7.Text = "QUẢN LÝ CÔNG NỢ";
            // 
            // CongNoForm
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MediumTurquoise;
            ClientSize = new Size(1546, 759);
            Controls.Add(label7);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "CongNoForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Công nợ";
            Load += CongNoForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pcbSua).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbTimKiem).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbXoa).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbHuyBo).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbXuat).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbThoat).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbLuu).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbNhap).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbThem).EndInit();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCongNo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private DateTimePicker dtpNgayPhatSinh;
        private TextBox txtDaThanhToan;
        private TextBox txtTongTien;
        private ComboBox cboHoaDon;
        private Label label3;
        private Label label5;
        private Label label4;
        private Label label2;
        private Label label1;
        private TextBox txtGhiChu;
        private TextBox txtConNo;
        private Label label6;
        private GroupBox groupBox2;
        private DataGridView dgvCongNo;
        private PictureBox pcbXuat;
        private PictureBox pcbNhap;
        private PictureBox pcbTimKiem;
        private PictureBox pcbThoat;
        private PictureBox pcbLuu;
        private PictureBox pcbSua;
        private PictureBox pcbXoa;
        private PictureBox pcbThem;
        private PictureBox pcbHuyBo;
        private Label label7;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn HoaDonID;
        private DataGridViewTextBoxColumn TongTien;
        private DataGridViewTextBoxColumn DaThanhToan;
        private DataGridViewTextBoxColumn ConNo;
        private DataGridViewTextBoxColumn NgayPhatSinh;
        private DataGridViewTextBoxColumn GhiChu;
    }
}