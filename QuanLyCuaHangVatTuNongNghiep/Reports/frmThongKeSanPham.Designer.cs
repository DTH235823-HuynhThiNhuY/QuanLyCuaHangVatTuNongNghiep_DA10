namespace QuanLyCuaHangVatTuNongNghiep.Reports
{
    partial class frmThongKeSanPham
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
            reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            label1 = new Label();
            cboTenSanPham = new ComboBox();
            label2 = new Label();
            cboLoaiSanPham = new ComboBox();
            btnLocKetQua = new Button();
            SuspendLayout();
            // 
            // reportViewer1
            // 
            reportViewer1.BackColor = Color.PowderBlue;
            reportViewer1.Location = new Point(4, 62);
            reportViewer1.Name = "reportViewer1";
            reportViewer1.ServerReport.BearerToken = null;
            reportViewer1.Size = new Size(1094, 665);
            reportViewer1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(109, 21);
            label1.Name = "label1";
            label1.Size = new Size(103, 20);
            label1.TabIndex = 1;
            label1.Text = "Tên sản phẩm:";
            // 
            // cboTenSanPham
            // 
            cboTenSanPham.FormattingEnabled = true;
            cboTenSanPham.Location = new Point(231, 13);
            cboTenSanPham.Name = "cboTenSanPham";
            cboTenSanPham.Size = new Size(151, 28);
            cboTenSanPham.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(412, 20);
            label2.Name = "label2";
            label2.Size = new Size(108, 20);
            label2.TabIndex = 1;
            label2.Text = "Loại sản phẩm:";
            // 
            // cboLoaiSanPham
            // 
            cboLoaiSanPham.FormattingEnabled = true;
            cboLoaiSanPham.Location = new Point(542, 12);
            cboLoaiSanPham.Name = "cboLoaiSanPham";
            cboLoaiSanPham.Size = new Size(151, 28);
            cboLoaiSanPham.TabIndex = 2;
            // 
            // btnLocKetQua
            // 
            btnLocKetQua.BackColor = Color.DarkGray;
            btnLocKetQua.Location = new Point(732, 12);
            btnLocKetQua.Name = "btnLocKetQua";
            btnLocKetQua.Size = new Size(94, 29);
            btnLocKetQua.TabIndex = 3;
            btnLocKetQua.Text = "Lọc kết quả";
            btnLocKetQua.UseVisualStyleBackColor = false;
            btnLocKetQua.Click += btnLocKetQua_Click_1;
            // 
            // frmThongKeSanPham
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MediumTurquoise;
            ClientSize = new Size(1101, 728);
            Controls.Add(cboTenSanPham);
            Controls.Add(btnLocKetQua);
            Controls.Add(cboLoaiSanPham);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(reportViewer1);
            Name = "frmThongKeSanPham";
            Text = "Thống kê sản phẩm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private Label label1;
        private ComboBox cboTenSanPham;
        private Label label2;
        private ComboBox cboLoaiSanPham;
        private Button btnLocKetQua;
    }
}