namespace QuanLyCuaHangVatTuNongNghiep
{
    partial class LichSuKhoForm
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
            numSoLuong = new NumericUpDown();
            dtpNgayGiaoDich = new DateTimePicker();
            groupBox1 = new GroupBox();
            txtTimKiem = new TextBox();
            pcbXuat = new PictureBox();
            pcbHuyBo = new PictureBox();
            pcbTimKiem = new PictureBox();
            pcbXoa = new PictureBox();
            pcbThoat = new PictureBox();
            pcbThem = new PictureBox();
            pcbLuu = new PictureBox();
            pcbNhap = new PictureBox();
            pcbSua = new PictureBox();
            cboLoaiGiaoDich = new ComboBox();
            label6 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            groupBox2 = new GroupBox();
            dgvLichSuKho = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            SanPham = new DataGridViewTextBoxColumn();
            LoaiGiaoDich = new DataGridViewTextBoxColumn();
            SoLuong = new DataGridViewTextBoxColumn();
            NgayGiaoDich = new DataGridViewTextBoxColumn();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pcbXuat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbHuyBo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbTimKiem).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbXoa).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbThoat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbThem).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbLuu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbNhap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbSua).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLichSuKho).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.Location = new Point(73, 46);
            label1.Name = "label1";
            label1.Size = new Size(78, 19);
            label1.TabIndex = 0;
            label1.Text = "Sản phẩm:";
            // 
            // cboSanPham
            // 
            cboSanPham.FormattingEnabled = true;
            cboSanPham.Location = new Point(161, 40);
            cboSanPham.Name = "cboSanPham";
            cboSanPham.Size = new Size(255, 27);
            cboSanPham.TabIndex = 1;
            // 
            // numSoLuong
            // 
            numSoLuong.Location = new Point(161, 88);
            numSoLuong.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numSoLuong.Name = "numSoLuong";
            numSoLuong.Size = new Size(255, 27);
            numSoLuong.TabIndex = 2;
            // 
            // dtpNgayGiaoDich
            // 
            dtpNgayGiaoDich.Format = DateTimePickerFormat.Short;
            dtpNgayGiaoDich.Location = new Point(161, 131);
            dtpNgayGiaoDich.Name = "dtpNgayGiaoDich";
            dtpNgayGiaoDich.Size = new Size(154, 27);
            dtpNgayGiaoDich.TabIndex = 3;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.PowderBlue;
            groupBox1.Controls.Add(txtTimKiem);
            groupBox1.Controls.Add(pcbXuat);
            groupBox1.Controls.Add(pcbHuyBo);
            groupBox1.Controls.Add(pcbTimKiem);
            groupBox1.Controls.Add(pcbXoa);
            groupBox1.Controls.Add(pcbThoat);
            groupBox1.Controls.Add(pcbThem);
            groupBox1.Controls.Add(pcbLuu);
            groupBox1.Controls.Add(pcbNhap);
            groupBox1.Controls.Add(pcbSua);
            groupBox1.Controls.Add(cboLoaiGiaoDich);
            groupBox1.Controls.Add(cboSanPham);
            groupBox1.Controls.Add(dtpNgayGiaoDich);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(numSoLuong);
            groupBox1.Location = new Point(991, 136);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(427, 513);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin giao dịch";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(165, 224);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(251, 27);
            txtTimKiem.TabIndex = 17;
            // 
            // pcbXuat
            // 
            pcbXuat.BackColor = Color.PowderBlue;
            pcbXuat.Image = Properties.Resources.export;
            pcbXuat.Location = new Point(298, 438);
            pcbXuat.Name = "pcbXuat";
            pcbXuat.Size = new Size(88, 43);
            pcbXuat.SizeMode = PictureBoxSizeMode.Zoom;
            pcbXuat.TabIndex = 16;
            pcbXuat.TabStop = false;
            pcbXuat.Click += pcbXuat_Click;
            // 
            // pcbHuyBo
            // 
            pcbHuyBo.Image = Properties.Resources.huyTimKiem;
            pcbHuyBo.Location = new Point(173, 359);
            pcbHuyBo.Name = "pcbHuyBo";
            pcbHuyBo.Size = new Size(88, 46);
            pcbHuyBo.SizeMode = PictureBoxSizeMode.Zoom;
            pcbHuyBo.TabIndex = 10;
            pcbHuyBo.TabStop = false;
            pcbHuyBo.Click += pcbHuyBo_Click;
            // 
            // pcbTimKiem
            // 
            pcbTimKiem.BackColor = Color.PowderBlue;
            pcbTimKiem.Image = Properties.Resources.search;
            pcbTimKiem.Location = new Point(298, 362);
            pcbTimKiem.Name = "pcbTimKiem";
            pcbTimKiem.Size = new Size(88, 43);
            pcbTimKiem.SizeMode = PictureBoxSizeMode.Zoom;
            pcbTimKiem.TabIndex = 15;
            pcbTimKiem.TabStop = false;
            pcbTimKiem.Click += pcbTimKiem_Click;
            // 
            // pcbXoa
            // 
            pcbXoa.BackColor = Color.PowderBlue;
            pcbXoa.Image = Properties.Resources.delete;
            pcbXoa.Location = new Point(298, 298);
            pcbXoa.Name = "pcbXoa";
            pcbXoa.Size = new Size(88, 43);
            pcbXoa.SizeMode = PictureBoxSizeMode.Zoom;
            pcbXoa.TabIndex = 11;
            pcbXoa.TabStop = false;
            pcbXoa.Click += pcbXoa_Click;
            // 
            // pcbThoat
            // 
            pcbThoat.BackColor = Color.PowderBlue;
            pcbThoat.Image = Properties.Resources.exit;
            pcbThoat.Location = new Point(61, 438);
            pcbThoat.Name = "pcbThoat";
            pcbThoat.Size = new Size(88, 50);
            pcbThoat.SizeMode = PictureBoxSizeMode.Zoom;
            pcbThoat.TabIndex = 14;
            pcbThoat.TabStop = false;
            pcbThoat.Click += pcbThoat_Click;
            // 
            // pcbThem
            // 
            pcbThem.BackColor = Color.PowderBlue;
            pcbThem.BackgroundImageLayout = ImageLayout.None;
            pcbThem.Image = Properties.Resources.add;
            pcbThem.Location = new Point(61, 298);
            pcbThem.Name = "pcbThem";
            pcbThem.Size = new Size(88, 43);
            pcbThem.SizeMode = PictureBoxSizeMode.Zoom;
            pcbThem.TabIndex = 10;
            pcbThem.TabStop = false;
            pcbThem.Click += pcbThem_Click;
            // 
            // pcbLuu
            // 
            pcbLuu.BackColor = Color.PowderBlue;
            pcbLuu.Image = Properties.Resources.save;
            pcbLuu.Location = new Point(61, 362);
            pcbLuu.Name = "pcbLuu";
            pcbLuu.Size = new Size(88, 43);
            pcbLuu.SizeMode = PictureBoxSizeMode.Zoom;
            pcbLuu.TabIndex = 13;
            pcbLuu.TabStop = false;
            pcbLuu.Click += pcbLuu_Click;
            // 
            // pcbNhap
            // 
            pcbNhap.BackColor = Color.PowderBlue;
            pcbNhap.Image = Properties.Resources.import;
            pcbNhap.Location = new Point(173, 438);
            pcbNhap.Name = "pcbNhap";
            pcbNhap.Size = new Size(88, 43);
            pcbNhap.SizeMode = PictureBoxSizeMode.Zoom;
            pcbNhap.TabIndex = 9;
            pcbNhap.TabStop = false;
            pcbNhap.Click += pcbNhap_Click;
            // 
            // pcbSua
            // 
            pcbSua.BackColor = Color.PowderBlue;
            pcbSua.Image = Properties.Resources.settings;
            pcbSua.Location = new Point(173, 298);
            pcbSua.Name = "pcbSua";
            pcbSua.Size = new Size(88, 43);
            pcbSua.SizeMode = PictureBoxSizeMode.Zoom;
            pcbSua.TabIndex = 12;
            pcbSua.TabStop = false;
            pcbSua.Click += pcbSua_Click;
            // 
            // cboLoaiGiaoDich
            // 
            cboLoaiGiaoDich.FormattingEnabled = true;
            cboLoaiGiaoDich.Location = new Point(161, 176);
            cboLoaiGiaoDich.Name = "cboLoaiGiaoDich";
            cboLoaiGiaoDich.Size = new Size(255, 27);
            cboLoaiGiaoDich.TabIndex = 1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.White;
            label6.Location = new Point(72, 227);
            label6.Name = "label6";
            label6.Size = new Size(79, 19);
            label6.TabIndex = 0;
            label6.Text = "Tìm kiếm:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.White;
            label4.Location = new Point(40, 184);
            label4.Name = "label4";
            label4.Size = new Size(111, 19);
            label4.TabIndex = 0;
            label4.Text = "Loại giao dịch:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.White;
            label3.Location = new Point(36, 137);
            label3.Name = "label3";
            label3.Size = new Size(115, 19);
            label3.TabIndex = 0;
            label3.Text = "Ngày giao dịch:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Location = new Point(76, 92);
            label2.Name = "label2";
            label2.Size = new Size(75, 19);
            label2.TabIndex = 0;
            label2.Text = "Số lượng:";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.PowderBlue;
            groupBox2.Controls.Add(dgvLichSuKho);
            groupBox2.Location = new Point(12, 136);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(973, 513);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách giao dịch";
            // 
            // dgvLichSuKho
            // 
            dgvLichSuKho.AllowUserToAddRows = false;
            dgvLichSuKho.AllowUserToDeleteRows = false;
            dgvLichSuKho.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLichSuKho.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLichSuKho.Columns.AddRange(new DataGridViewColumn[] { colId, SanPham, LoaiGiaoDich, SoLuong, NgayGiaoDich });
            dgvLichSuKho.Dock = DockStyle.Fill;
            dgvLichSuKho.Location = new Point(3, 23);
            dgvLichSuKho.MultiSelect = false;
            dgvLichSuKho.Name = "dgvLichSuKho";
            dgvLichSuKho.RowHeadersWidth = 51;
            dgvLichSuKho.Size = new Size(967, 487);
            dgvLichSuKho.TabIndex = 0;
            dgvLichSuKho.CellClick += dgvLichSuKho_CellClick;
            dgvLichSuKho.CellFormatting += dgvLichSuKho_CellFormatting;
            dgvLichSuKho.RowPostPaint += dgvLichSuKho_RowPostPaint;
            // 
            // colId
            // 
            colId.DataPropertyName = "Id";
            colId.HeaderText = "Mã LS";
            colId.MinimumWidth = 6;
            colId.Name = "colId";
            // 
            // SanPham
            // 
            SanPham.HeaderText = "Tên sản phẩm";
            SanPham.MinimumWidth = 6;
            SanPham.Name = "SanPham";
            // 
            // LoaiGiaoDich
            // 
            LoaiGiaoDich.HeaderText = "Loại GD";
            LoaiGiaoDich.MinimumWidth = 6;
            LoaiGiaoDich.Name = "LoaiGiaoDich";
            // 
            // SoLuong
            // 
            SoLuong.HeaderText = "Số lượng";
            SoLuong.MinimumWidth = 6;
            SoLuong.Name = "SoLuong";
            // 
            // NgayGiaoDich
            // 
            NgayGiaoDich.HeaderText = "Thời gian";
            NgayGiaoDich.MinimumWidth = 6;
            NgayGiaoDich.Name = "NgayGiaoDich";
            // 
            // label5
            // 
            label5.BackColor = Color.PowderBlue;
            label5.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(550, 26);
            label5.Name = "label5";
            label5.Size = new Size(406, 43);
            label5.TabIndex = 6;
            label5.Text = "QUẢN LÝ LỊCH SỬ KHO";
            // 
            // LichSuKhoForm
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MediumTurquoise;
            ClientSize = new Size(1502, 698);
            Controls.Add(label5);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "LichSuKhoForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Lịch sử kho";
            Load += LichSuKhoForm_Load;
            ((System.ComponentModel.ISupportInitialize)numSoLuong).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pcbXuat).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbHuyBo).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbTimKiem).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbXoa).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbThoat).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbThem).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbLuu).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbNhap).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbSua).EndInit();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLichSuKho).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private ComboBox cboSanPham;
        private NumericUpDown numSoLuong;
        private DateTimePicker dtpNgayGiaoDich;
        private GroupBox groupBox1;
        private Label label4;
        private Label label3;
        private Label label2;
        private ComboBox cboLoaiGiaoDich;
        private GroupBox groupBox2;
        private DataGridView dgvLichSuKho;
        private PictureBox pcbXuat;
        private PictureBox pcbNhap;
        private PictureBox pcbTimKiem;
        private PictureBox pcbThoat;
        private PictureBox pcbLuu;
        private PictureBox pcbSua;
        private PictureBox pcbXoa;
        private PictureBox pcbThem;
        private PictureBox pcbHuyBo;
        private Label label5;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn SanPham;
        private DataGridViewTextBoxColumn LoaiGiaoDich;
        private DataGridViewTextBoxColumn SoLuong;
        private DataGridViewTextBoxColumn NgayGiaoDich;
        private TextBox txtTimKiem;
        private Label label6;
    }
}