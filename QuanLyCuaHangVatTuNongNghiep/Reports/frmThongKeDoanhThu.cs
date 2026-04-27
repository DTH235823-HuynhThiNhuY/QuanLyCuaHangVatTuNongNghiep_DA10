using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using QuanLyCuaHangVatTuNongNghiep.Data;
using Microsoft.EntityFrameworkCore;
using static QuanLyCuaHangVatTuNongNghiep.Reports.QLCHVTNNDataSet;

namespace QuanLyCuaHangVatTuNongNghiep.Reports
{
    public partial class frmThongKeDoanhThu : Form
    {
        QuanLyVatTuContext context = new QuanLyVatTuContext();
        // Sử dụng đúng DataTable dành cho Hóa Đơn Bán
        QLCHVTNNDataSet.DanhSachHoaDonBanDataTable danhSachHoaDonBanDataTable = new QLCHVTNNDataSet.DanhSachHoaDonBanDataTable();

        // Đường dẫn động đến thư mục Reports
        string reportsFolder = Application.StartupPath.Replace("bin\\Debug\\net9.0-windows", "Reports");

        private NhanVien _user;

        public frmThongKeDoanhThu(NhanVien user)
        {
            InitializeComponent();
            _user = user;
        }

        private void frmThongKeDoanhThu_Load(object sender, EventArgs e)
        {
            // Mặc định load tất cả khi mở Form
            NapDuLieuBaoCao();
        }

        private void NapDuLieuBaoCao(DateTime? tuNgay = null, DateTime? denNgay = null)
        {
            // 1. Tạo Query từ Entity Framework (Chưa thực thi xuống DB)
            var query = context.HoaDonBans.AsQueryable();

            // 2. Lọc theo ngày nếu người dùng có chọn
            if (tuNgay.HasValue && denNgay.HasValue)
            {
                // Đảm bảo lấy đến tận cuối ngày của denNgay (23:59:59)
                DateTime ngayKetThuc = denNgay.Value.Date.AddDays(1).AddTicks(-1);
                query = query.Where(r => r.NgayLap >= tuNgay.Value.Date && r.NgayLap <= ngayKetThuc);
            }

            // 3. Thực thi truy vấn và lấy dữ liệu cần thiết
            var ketQua = query.Select(r => new {
                r.colId,
                r.NgayLap,
                HoVaTenNhanVien = r.NhanVien.HoVaTen,
                HoVaTenKhachHang = r.KhachHang.HoVaTen,
                // Tính doanh thu: Sum (Số lượng * Đơn giá)
                TongTien = r.HoaDonBan_CTs.Sum(ct => (decimal?)ct.SoLuongBan * (decimal?)ct.DonGiaBan) ?? 0,

            }).ToList();

            // 4. Xóa dữ liệu cũ và đổ dữ liệu mới vào DataTable của Dataset
            danhSachHoaDonBanDataTable.Clear();
            foreach (var row in ketQua)
            {
                danhSachHoaDonBanDataTable.Rows.Add(new object[] {
                    row.colId,                          
                    row.HoVaTenNhanVien ?? "Admin",     
                    row.HoVaTenKhachHang ?? "Khách lẻ", 
                    row.NgayLap,                        
                    row.TongTien,                       
                    ""                                  
                });
            }

            // 5. Cấu hình ReportViewer
            ReportDataSource reportDataSource = new ReportDataSource();
            reportDataSource.Name = "DoanhThu"; 
            reportDataSource.Value = danhSachHoaDonBanDataTable;

            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(reportDataSource);
            reportViewer1.LocalReport.ReportPath = Path.Combine(reportsFolder, "rptThongKeDoanhThu.rdlc");

            // 6. Thiết lập tham số hiển thị (Thời gian lọc)
            string moTa = (tuNgay.HasValue && denNgay.HasValue)
                ? $"Từ ngày {tuNgay.Value.ToString("dd/MM/yyyy")} đến ngày {denNgay.Value.ToString("dd/MM/yyyy")}"
                : "(Tất cả thời gian)";

            ReportParameter reportParameter = new ReportParameter("MoTaKetQuaHienThi", moTa);
            reportViewer1.LocalReport.SetParameters(new ReportParameter[] { reportParameter });

            // 7. Định dạng hiển thị
            reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
            reportViewer1.ZoomMode = ZoomMode.Percent;
            reportViewer1.ZoomPercent = 100;

            reportViewer1.RefreshReport();
        }

        private void btnLocKetQua_Click_1(object sender, EventArgs e)
        {
            // Gọi hàm nạp dữ liệu với tham số từ DateTimePicker
            NapDuLieuBaoCao(dtpTuNgay.Value, dtpDenNgay.Value);
        }

        private void btnHienTatCa_Click(object sender, EventArgs e)
        {
            // Gọi hàm không tham số để hiện tất cả
            NapDuLieuBaoCao();
        }
    }
}