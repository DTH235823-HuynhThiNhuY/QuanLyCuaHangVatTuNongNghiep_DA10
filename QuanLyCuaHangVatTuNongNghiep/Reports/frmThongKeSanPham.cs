using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangVatTuNongNghiep.Data;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace QuanLyCuaHangVatTuNongNghiep.Reports
{
    public partial class frmThongKeSanPham : Form
    {
        QuanLyVatTuContext context = new QuanLyVatTuContext();
        // Đảm bảo tên DataSet trong Project là QLCHVTNNDataSet
        QLCHVTNNDataSet.DanhSachSanPhamDataTable danhSachSanPhamDataTable = new QLCHVTNNDataSet.DanhSachSanPhamDataTable();
        string reportsFolder = Application.StartupPath.Replace("bin\\Debug\\net9.0-windows", "Reports");
        private NhanVien currentUser;

        public frmThongKeSanPham(NhanVien user)
        {
            InitializeComponent();
            currentUser = user;
        }

        private void frmThongKeSanPham_Load(object sender, EventArgs e)
        {
            LayLoaiSanPhamVaoComboBox();
            LayTenSanPhamVaoComboBox();
            var danhSachSanPham = context.SanPhams.Select(r => new DanhSachSanPham
            {
                ID = r.colId,
                TenSanPham = r.TenSanPham,
                LoaiSanPham = r.LoaiSanPham.TenLoai,
                DonViTinh = r.DonViTinh,
                NhaCungCap = r.NhaCungCap.TenNhaCungCap,
                SoLuongTon = r.SoLuongTon,
                GiaNhap = r.GiaNhap,
                GiaBan = r.GiaBan,
                
            }).ToList();
            danhSachSanPhamDataTable.Clear();
            foreach (var item in danhSachSanPham)
            {
               danhSachSanPhamDataTable.Rows.Add(
               item.ID,
               item.TenSanPham ?? "",
               item.LoaiSanPham ?? "",
               item.DonViTinh ?? "",
               item.NhaCungCap ?? "",
               item.SoLuongTon,
               (currentUser.QuyenHan == "QuanLy") ? item.GiaNhap : 0,
               item.GiaBan,
               item.HanSuDung ?? DateTime.Now,
               "" // Bỏ qua hình ảnh để không bị lỗi định dạng
                );
            }
            ReportDataSource reportDataSource = new ReportDataSource();
            reportDataSource.Name = "DanhSachSanPham";
            reportDataSource.Value = danhSachSanPhamDataTable;

            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(reportDataSource);
            reportViewer1.LocalReport.ReportPath = Path.Combine(reportsFolder, "rptThongKeSanPham.rdlc");

            ReportParameter reportParameter = new ReportParameter("MoTaKetQuaHienThi", "(Tất cả sản phẩm)");
            reportViewer1.LocalReport.SetParameters(new ReportParameter[] { reportParameter });


            reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
            reportViewer1.ZoomMode = ZoomMode.Percent;
            reportViewer1.ZoomPercent = 100;

            reportViewer1.RefreshReport();
        }

        public void LayLoaiSanPhamVaoComboBox()
        {
            // Dùng AsNoTracking để load nhanh và tránh cache
            var listLoai = context.LoaiSanPhams.AsNoTracking().ToList();

            cboLoaiSanPham.DataSource = listLoai;
            cboLoaiSanPham.DisplayMember = "TenLoai";
            cboLoaiSanPham.ValueMember = "colId"; // Kiểm tra kĩ tên này trong Class LoaiSanPham của bạn

            cboLoaiSanPham.SelectedIndex = -1; // Để trống lúc đầu
            MessageBox.Show("Số lượng loại tìm thấy: " + listLoai.Count);
        }

        public void LayTenSanPhamVaoComboBox()
        {
            try
            {
                var listSP = context.SanPhams.AsNoTracking()
                                    .Select(x => x.TenSanPham)
                                    .Distinct()
                                    .ToList();

                cboTenSanPham.DataSource = null; 
                cboTenSanPham.Items.Clear();      

                if (listSP.Count > 0)
                {
                    // Cách đổ thủ công này cực kỳ an toàn
                    foreach (var ten in listSP)
                    {
                        cboTenSanPham.Items.Add(ten);
                    }
                }

                cboTenSanPham.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cbo TenSP: " + ex.Message);
            }
        }



        private void btnLocKetQua_Click_1(object sender, EventArgs e)
        {
            if (cboLoaiSanPham.Text == "" && cboTenSanPham.Text == "")
            {
                // Trống cả 2 thì hiển thị tất cả
                frmThongKeSanPham_Load(sender, e);
            }
            else
            {
                // Giữ nguyên logic khởi tạo IQueryable của ông
                var danhSachSanPham = context.SanPhams.Select(r => new DanhSachSanPham
                {
                    ID = r.colId,
                    TenSanPham = r.TenSanPham,
                    LoaiSanPham = r.LoaiSanPham.TenLoai,
                    DonViTinh = r.DonViTinh,
                    NhaCungCap = r.NhaCungCap.TenNhaCungCap,
                    SoLuongTon = r.SoLuongTon,
                    GiaNhap = r.GiaNhap,
                    GiaBan = r.GiaBan,
                    HanSuDung = r.HanSuDung
                });

                string moTaTen = ""; // Sửa từ null thành chuỗi rỗng
                string moTaLoai = "";

                if (cboTenSanPham.Text != "")
                {

                    string tenTimKiem = cboTenSanPham.Text;
                    moTaTen = "Tên sản phẩm: " + tenTimKiem;
                    danhSachSanPham = danhSachSanPham.Where(r => r.TenSanPham.Contains(tenTimKiem));
                }

                if (cboLoaiSanPham.Text != "" && cboLoaiSanPham.SelectedValue != null)
                {

                    int loaiSanPhamID = Convert.ToInt32(cboLoaiSanPham.SelectedValue);
                    moTaLoai = "Phân loại: " + cboLoaiSanPham.Text;

                    // Lưu ý: Đảm bảo trong class DanhSachSanPham của ông có trường LoaiSanPhamID ẩn hoặc lọc theo ID gốc
                    var ids = context.SanPhams.Where(x => x.LoaiSanPhamID == loaiSanPhamID).Select(x => x.colId).ToList();
                    danhSachSanPham = danhSachSanPham.Where(r => ids.Contains(r.ID));
                }

                danhSachSanPhamDataTable.Clear();
                foreach (var item in danhSachSanPham)
                {
                    danhSachSanPhamDataTable.Rows.Add(
                        item.ID,
                        item.TenSanPham ?? "",
                        item.LoaiSanPham ?? "",
                        item.DonViTinh ?? "",
                        item.NhaCungCap ?? "",
                        item.SoLuongTon,
                        (currentUser.QuyenHan == "QuanLy") ? item.GiaNhap : 0,
                        item.GiaBan,
                        item.HanSuDung ?? DateTime.Now,
                        ""
                    );
                }

                ReportDataSource reportDataSource = new ReportDataSource();
                reportDataSource.Name = "DanhSachSanPham";
                reportDataSource.Value = danhSachSanPhamDataTable;

                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(reportDataSource);
                reportViewer1.LocalReport.ReportPath = Path.Combine(reportsFolder, "rptThongKeSanPham.rdlc");

                string moTaChung = "(" + moTaTen + (moTaTen != "" && moTaLoai != "" ? " - " : "") + moTaLoai + ")";
                ReportParameter reportParameter = new ReportParameter("MoTaKetQuaHienThi", moTaChung);
                reportViewer1.LocalReport.SetParameters(new ReportParameter[] { reportParameter });

                reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                reportViewer1.ZoomMode = ZoomMode.Percent;
                reportViewer1.ZoomPercent = 100;

                reportViewer1.RefreshReport();
            }
        }

       
    }
}