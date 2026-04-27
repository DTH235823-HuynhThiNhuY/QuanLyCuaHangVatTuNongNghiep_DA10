using Microsoft.EntityFrameworkCore;
using Microsoft.Reporting.WinForms;
using QuanLyCuaHangVatTuNongNghiep.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using static QuanLyCuaHangVatTuNongNghiep.Data.HoaDonMua_CT;

namespace QuanLyCuaHangVatTuNongNghiep.Reports
{
    public partial class frmInHoaDonMua : Form
    {
        QuanLyVatTuContext context = new QuanLyVatTuContext();

        // Khởi tạo đúng DataTable từ DataSet dành cho Hóa Đơn Mua
        QLCHVTNNDataSet.DanhSachHoaDonMua_CTDataTable danhSachHoaDonMua_ChiTietDataTable = new QLCHVTNNDataSet.DanhSachHoaDonMua_CTDataTable();

        string reportsFolder = Application.StartupPath.Replace("bin\\Debug\\net9.0-windows", "Reports");
        int id;

        public frmInHoaDonMua(int maHoaDon)
        {
            InitializeComponent();
            this.id = maHoaDon;
        }

        private void frmInHoaDonMua_Load(object sender, EventArgs e)
        {
            // 1. Truy vấn hóa đơn mua (Lọc theo colId vì ông dùng nó làm khóa chính)
            // 1. Lấy dữ liệu từ Database (Tìm theo mã colId)
            var hoaDonMua = context.HoaDonMuas
                .Include(r => r.NhaCungCap)
                .Include(r => r.HoaDonMua_CTs)
                    .ThenInclude(ct => ct.SanPham)
                .Where(r => r.HoaDonMuaID == this.id).FirstOrDefault();

            if (hoaDonMua != null)
            {
                // 2. Chuẩn bị dữ liệu cho bảng chi tiết
                danhSachHoaDonMua_ChiTietDataTable.Clear();
                int stt = 1; // Tạo STT tự thân cho báo cáo đẹp

                foreach (var ct in hoaDonMua.HoaDonMua_CTs)
                {
                    // Thêm vào DataTable của DataSet
                    // Lưu ý: Thứ tự các tham số phải khớp với cấu trúc DataTable trong DataSet của ông
                    danhSachHoaDonMua_ChiTietDataTable.Rows.Add(
                        stt++, // colId: ông dùng làm STT cho báo cáo
                        ct.HoaDonMuaID,
                        ct.SanPhamID,
                        ct.SanPham != null ? ct.SanPham.TenSanPham : "Sản phẩm đã xóa",
                        ct.SoLuongMua,
                        ct.DonGiaMua,
                        ct.SoLuongMua * ct.DonGiaMua // ThanhTien
                    );
                }
                // 4. Thiết lập nguồn dữ liệu cho báo cáo
                ReportDataSource reportDataSource = new ReportDataSource();
                reportDataSource.Name = "DanhSachHoaDonMua_CT"; // Tên này phải khớp với DataSet trong RDLC
                reportDataSource.Value = danhSachHoaDonMua_ChiTietDataTable;

                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(reportDataSource);
                reportViewer1.LocalReport.ReportPath = Path.Combine(reportsFolder, "rptInHoaDonMua.rdlc");

                // 5. Thiết lập Parameter cho Hóa đơn mua
                IList<ReportParameter> param = new List<ReportParameter>
                {
                    new ReportParameter("NgayLap", string.Format("Ngày {0} Tháng {1} Năm {2}",
                        hoaDonMua.NgayLap.Day,
                        hoaDonMua.NgayLap.Month,
                        hoaDonMua.NgayLap.Year)),
                    
                    // Thông tin cửa hàng mình (Người mua)
                    new ReportParameter("NguoiMua_Ten", "CỬA HÀNG VẬT TƯ 🌿 AGRI STORE"),
                    new ReportParameter("NguoiMua_DiaChi", "Mỹ Thới, TP. Long Xuyên, An Giang"),
                    new ReportParameter("NguoiMua_MaSoThue", "1602162070"),

                    // Thông tin nhà cung cấp (Người bán)
                    new ReportParameter("NhaCC_Ten", hoaDonMua.NhaCungCap?.TenNhaCungCap.ToUpper() ?? "N/A"),
                    new ReportParameter("NhaCC_DiaChi", hoaDonMua.NhaCungCap?.DiaChi ?? ""),
                    new ReportParameter("NhaCC_MaSoThue", ""), // Nếu có cột MST trong NCC thì điền vào đây

                    new ReportParameter("TongTien", hoaDonMua.HoaDonMua_CTs.Sum(r => r.SoLuongMua * r.DonGiaMua).ToString("#,##0"))
                };

                reportViewer1.LocalReport.SetParameters(param);
                reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                reportViewer1.ZoomMode = ZoomMode.Percent;
                reportViewer1.ZoomPercent = 100;
                reportViewer1.RefreshReport();
            }
        }
    }
}