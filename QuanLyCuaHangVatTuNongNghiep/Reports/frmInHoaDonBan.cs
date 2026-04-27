using Microsoft.EntityFrameworkCore;
using Microsoft.Reporting.WinForms;
using QuanLyCuaHangVatTuNongNghiep.Data; 
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using static QuanLyCuaHangVatTuNongNghiep.Data.HoaDonBan_CT;

namespace QuanLyCuaHangVatTuNongNghiep.Reports
{
    public partial class frmInHoaDonBan : Form
    {
        // Khởi tạo ngữ cảnh dữ liệu
        QuanLyVatTuContext context = new QuanLyVatTuContext();

        // Khởi tạo DataTable từ DataSet 
        QLCHVTNNDataSet.DanhSachHoaDonBan_CTDataTable danhSachHoaDonBan_ChiTietDataTable = new QLCHVTNNDataSet.DanhSachHoaDonBan_CTDataTable();

        // Đường dẫn thư mục Reports
        string reportsFolder = Application.StartupPath.Replace("bin\\Debug\\net9.0-windows", "Reports");
        int id; // Mã hóa đơn cần in

        public frmInHoaDonBan(int maHoaDon)
        {
            InitializeComponent();
            this.id = maHoaDon; // Gán mã vào biến toàn cục của Form in để dùng lúc Load dữ liệu
        }

        private void frmInHoaDon_Load(object sender, EventArgs e)
        {
            var hoaDonBan = context.HoaDonBans.Include(r => r.KhachHang).Include(r => r.HoaDonBan_CTs)
.Where(r => r.colId == id).SingleOrDefault();
            if (hoaDonBan != null)
            {
                var hoaDonBanChiTiet = context.HoaDonBan_CTs.Where(r => r.HoaDonID == id).Select(r => new DanhSachHoaDon_ChiTiet
                {
                    colId = r.colId,
                    HoaDonID = r.HoaDonID,
                    SanPhamID = r.SanPhamID,
                    TenSanPham = r.SanPham != null ? r.SanPham.TenSanPham : "Sản phẩm đã xóa",
                    SoLuongBan = r.SoLuongBan,
                    DonGiaBan = r.DonGiaBan,
                    ThanhTien = Convert.ToInt32(r.SoLuongBan * r.DonGiaBan)
                }).ToList();
                danhSachHoaDonBan_ChiTietDataTable.Clear();
                foreach (var row in hoaDonBanChiTiet)
                {
                    danhSachHoaDonBan_ChiTietDataTable.AddDanhSachHoaDonBan_CTRow(
                        row.colId,
                        row.HoaDonID,
                        row.SanPhamID,
                        row.TenSanPham,
                        row.SoLuongBan,
                        row.DonGiaBan,
                        row.ThanhTien
                     );
                }
                ReportDataSource reportDataSource = new ReportDataSource();
                reportDataSource.Name = "DanhSachHoaDon_CT";
                reportDataSource.Value = danhSachHoaDonBan_ChiTietDataTable;
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(reportDataSource); reportViewer1.LocalReport.ReportPath = Path.Combine(reportsFolder, "rptInHoaDonBan.rdlc");
                IList<ReportParameter> param = new List<ReportParameter>
{
                        new ReportParameter("NgayLap", string.Format("Ngày {0} Tháng {1} Năm {2}",
                        hoaDonBan.NgayLap.Day,
                        hoaDonBan.NgayLap.Month,
                        hoaDonBan.NgayLap.Year)),
                        new ReportParameter("NguoiBan_Ten", "CỬA HÀNG VẬT TƯ 🌿 AGRI STORE "),
                        new ReportParameter("NguoiBan_DiaChi", "Mỹ Thới, TP. Long Xuyên, An Giang"),
                        new ReportParameter("NguoiBan_MaSoThue", "1602162070"),
                        new ReportParameter("NguoiMua_Ten", hoaDonBan.KhachHang.HoVaTen),
                        new ReportParameter("NguoiMua_DiaChi", hoaDonBan.KhachHang.DiaChi),
                        new ReportParameter("NguoiMua_MaSoThue", ""),
                        new ReportParameter("TongTien", hoaDonBan.HoaDonBan_CTs.Sum(r => r.SoLuongBan * r.DonGiaBan).ToString("#,##0"))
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