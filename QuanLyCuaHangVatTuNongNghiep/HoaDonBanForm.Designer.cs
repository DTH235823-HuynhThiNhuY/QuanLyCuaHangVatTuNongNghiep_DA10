namespace QuanLyCuaHangVatTuNongNghiep
{
    partial class HoaDonBanForm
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
            dgvHoaDonBan = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            NgayLap = new DataGridViewTextBoxColumn();
            HoVaTenKhachHang = new DataGridViewTextBoxColumn();
            HoVaTenNhanVien = new DataGridViewTextBoxColumn();
            TongTienHoaDon = new DataGridViewTextBoxColumn();
            XemChiTiet = new DataGridViewLinkColumn();
            pcbInHoaDon = new PictureBox();
            pcbLapHoaDon = new PictureBox();
            pcbSua = new PictureBox();
            pcbXoa = new PictureBox();
            pcbThoat = new PictureBox();
            pcbXuat = new PictureBox();
            pcbNhap = new PictureBox();
            pcbTimKiem = new PictureBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDonBan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbInHoaDon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbLapHoaDon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbSua).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbXoa).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbThoat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbXuat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbNhap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbTimKiem).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.PowderBlue;
            groupBox1.Controls.Add(dgvHoaDonBan);
            groupBox1.Location = new Point(188, 119);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1074, 484);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Danh sách hóa đơn";
            // 
            // dgvHoaDonBan
            // 
            dgvHoaDonBan.AllowUserToAddRows = false;
            dgvHoaDonBan.AllowUserToDeleteRows = false;
            dgvHoaDonBan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHoaDonBan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHoaDonBan.Columns.AddRange(new DataGridViewColumn[] { colId, NgayLap, HoVaTenKhachHang, HoVaTenNhanVien, TongTienHoaDon, XemChiTiet });
            dgvHoaDonBan.Dock = DockStyle.Fill;
            dgvHoaDonBan.Location = new Point(3, 23);
            dgvHoaDonBan.MultiSelect = false;
            dgvHoaDonBan.Name = "dgvHoaDonBan";
            dgvHoaDonBan.RowHeadersWidth = 51;
            dgvHoaDonBan.Size = new Size(1068, 458);
            dgvHoaDonBan.TabIndex = 0;
            dgvHoaDonBan.RowPostPaint += dgvHoaDonBan_RowPostPaint;
            // 
            // colId
            // 
            colId.DataPropertyName = "colId";
            colId.HeaderText = "Số HD";
            colId.MinimumWidth = 6;
            colId.Name = "colId";
            // 
            // NgayLap
            // 
            NgayLap.DataPropertyName = "NgayLap";
            NgayLap.HeaderText = "Ngày lập";
            NgayLap.MinimumWidth = 6;
            NgayLap.Name = "NgayLap";
            // 
            // HoVaTenKhachHang
            // 
            HoVaTenKhachHang.DataPropertyName = "HoVaTenKhachHang";
            HoVaTenKhachHang.HeaderText = "Khách hàng";
            HoVaTenKhachHang.MinimumWidth = 6;
            HoVaTenKhachHang.Name = "HoVaTenKhachHang";
            // 
            // HoVaTenNhanVien
            // 
            HoVaTenNhanVien.DataPropertyName = "HoVaTenNhanVien";
            HoVaTenNhanVien.HeaderText = "Người lập";
            HoVaTenNhanVien.MinimumWidth = 6;
            HoVaTenNhanVien.Name = "HoVaTenNhanVien";
            // 
            // TongTienHoaDon
            // 
            TongTienHoaDon.DataPropertyName = "TongTienHoaDon";
            TongTienHoaDon.HeaderText = "Tổng tiền";
            TongTienHoaDon.MinimumWidth = 6;
            TongTienHoaDon.Name = "TongTienHoaDon";
            // 
            // XemChiTiet
            // 
            XemChiTiet.DataPropertyName = "XemChiTiet";
            XemChiTiet.HeaderText = "Chi tiết";
            XemChiTiet.MinimumWidth = 6;
            XemChiTiet.Name = "XemChiTiet";
            XemChiTiet.Resizable = DataGridViewTriState.True;
            XemChiTiet.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // pcbInHoaDon
            // 
            pcbInHoaDon.BackColor = Color.PowderBlue;
            pcbInHoaDon.Image = Properties.Resources.invoiec;
            pcbInHoaDon.Location = new Point(37, 267);
            pcbInHoaDon.Name = "pcbInHoaDon";
            pcbInHoaDon.Size = new Size(112, 86);
            pcbInHoaDon.SizeMode = PictureBoxSizeMode.Zoom;
            pcbInHoaDon.TabIndex = 22;
            pcbInHoaDon.TabStop = false;
            pcbInHoaDon.Click += pcbInHoaDon_Click;
            // 
            // pcbLapHoaDon
            // 
            pcbLapHoaDon.BackColor = Color.PowderBlue;
            pcbLapHoaDon.Image = Properties.Resources.invoice;
            pcbLapHoaDon.Location = new Point(37, 136);
            pcbLapHoaDon.Name = "pcbLapHoaDon";
            pcbLapHoaDon.Size = new Size(112, 78);
            pcbLapHoaDon.SizeMode = PictureBoxSizeMode.Zoom;
            pcbLapHoaDon.TabIndex = 21;
            pcbLapHoaDon.TabStop = false;
            pcbLapHoaDon.Click += pcbLapHoaDon_Click;
            // 
            // pcbSua
            // 
            pcbSua.BackColor = Color.PowderBlue;
            pcbSua.Image = Properties.Resources.settings;
            pcbSua.Location = new Point(380, 13);
            pcbSua.Name = "pcbSua";
            pcbSua.Size = new Size(118, 85);
            pcbSua.SizeMode = PictureBoxSizeMode.Zoom;
            pcbSua.TabIndex = 24;
            pcbSua.TabStop = false;
            pcbSua.Click += pcbSua_Click;
            // 
            // pcbXoa
            // 
            pcbXoa.BackColor = Color.PowderBlue;
            pcbXoa.Image = Properties.Resources.delete;
            pcbXoa.Location = new Point(556, 12);
            pcbXoa.Name = "pcbXoa";
            pcbXoa.Size = new Size(118, 86);
            pcbXoa.SizeMode = PictureBoxSizeMode.Zoom;
            pcbXoa.TabIndex = 23;
            pcbXoa.TabStop = false;
            pcbXoa.Click += pcbXoa_Click;
            // 
            // pcbThoat
            // 
            pcbThoat.BackColor = Color.PowderBlue;
            pcbThoat.Image = Properties.Resources.exit;
            pcbThoat.Location = new Point(732, 13);
            pcbThoat.Name = "pcbThoat";
            pcbThoat.Size = new Size(121, 86);
            pcbThoat.SizeMode = PictureBoxSizeMode.Zoom;
            pcbThoat.TabIndex = 25;
            pcbThoat.TabStop = false;
            pcbThoat.Click += pcbThoat_Click;
            // 
            // pcbXuat
            // 
            pcbXuat.BackColor = Color.PowderBlue;
            pcbXuat.Image = Properties.Resources.export;
            pcbXuat.Location = new Point(35, 526);
            pcbXuat.Name = "pcbXuat";
            pcbXuat.Size = new Size(114, 77);
            pcbXuat.SizeMode = PictureBoxSizeMode.Zoom;
            pcbXuat.TabIndex = 27;
            pcbXuat.TabStop = false;
            pcbXuat.Click += pcbXuat_Click;
            // 
            // pcbNhap
            // 
            pcbNhap.BackColor = Color.PowderBlue;
            pcbNhap.Image = Properties.Resources.import;
            pcbNhap.Location = new Point(35, 403);
            pcbNhap.Name = "pcbNhap";
            pcbNhap.Size = new Size(114, 77);
            pcbNhap.SizeMode = PictureBoxSizeMode.Zoom;
            pcbNhap.TabIndex = 26;
            pcbNhap.TabStop = false;
            pcbNhap.Click += pcbNhap_Click;
            // 
            // pcbTimKiem
            // 
            pcbTimKiem.BackColor = Color.PowderBlue;
            pcbTimKiem.Image = Properties.Resources.search;
            pcbTimKiem.Location = new Point(921, 12);
            pcbTimKiem.Name = "pcbTimKiem";
            pcbTimKiem.Size = new Size(118, 86);
            pcbTimKiem.SizeMode = PictureBoxSizeMode.Zoom;
            pcbTimKiem.TabIndex = 28;
            pcbTimKiem.TabStop = false;
            pcbTimKiem.Click += pcbTimKiem_Click;
            // 
            // HoaDonBanForm
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MediumTurquoise;
            ClientSize = new Size(1283, 686);
            Controls.Add(pcbTimKiem);
            Controls.Add(pcbXuat);
            Controls.Add(pcbNhap);
            Controls.Add(pcbThoat);
            Controls.Add(pcbSua);
            Controls.Add(pcbXoa);
            Controls.Add(pcbInHoaDon);
            Controls.Add(pcbLapHoaDon);
            Controls.Add(groupBox1);
            Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "HoaDonBanForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hóa Đơn Bán";
            Load += HoaDonBanForm_Load;
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHoaDonBan).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbInHoaDon).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbLapHoaDon).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbSua).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbXoa).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbThoat).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbXuat).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbNhap).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbTimKiem).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private DataGridView dgvHoaDonBan;
        private PictureBox pcbInHoaDon;
        private PictureBox pcbLapHoaDon;
        private PictureBox pcbSua;
        private PictureBox pcbXoa;
        private PictureBox pcbThoat;
        private PictureBox pcbXuat;
        private PictureBox pcbNhap;
        private PictureBox pcbTimKiem;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn NgayLap;
        private DataGridViewTextBoxColumn HoVaTenKhachHang;
        private DataGridViewTextBoxColumn HoVaTenNhanVien;
        private DataGridViewTextBoxColumn TongTienHoaDon;
        private DataGridViewLinkColumn XemChiTiet;
    }
}