using BUS_QLSTMN;
using DAO_QLSTMN;
using DTO_QLSTMN;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace UI_QLSTMN
{
    public partial class frm_ThanhToan : Form
    {
        HoaDon_BUS busHD = new HoaDon_BUS();
        CTHD_BUS busCT = new CTHD_BUS();
        SanPham_BUS busSP = new SanPham_BUS();
        KhachHang_BUS busKH = new KhachHang_BUS();
        CultureInfo cul = new CultureInfo("en-US");

        public frm_ThanhToan()
        {
            InitializeComponent();
        }

        private void frm_ThanhToan_Load(object sender, EventArgs e)
        {
            try
            {
                txt_KhachDua.TabIndex = 0;
                var list = HoaDonThanhToan_Bus.GetHoaDonThanhToan_DTOs();
                dgv_dshanghoa.Rows.Clear();

                foreach (var item in list)
                {
                    decimal thanhTien = item.GiaBan * item.SoLuong;
                    dgv_dshanghoa.Rows.Add(item.MaSP, item.TenSP, item.GiaBan, item.SoLuong, thanhTien);
                }

                if (dgv_dshanghoa.Columns.Contains("GiaBan"))
                {
                    dgv_dshanghoa.Columns["GiaBan"].DefaultCellStyle.Format = "N0";
                    dgv_dshanghoa.Columns["GiaBan"].DefaultCellStyle.FormatProvider = cul;
                    dgv_dshanghoa.Columns["GiaBan"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (dgv_dshanghoa.Columns.Contains("thanhTien"))
                {
                    dgv_dshanghoa.Columns["thanhTien"].DefaultCellStyle.Format = "N0";
                    dgv_dshanghoa.Columns["thanhTien"].DefaultCellStyle.FormatProvider = cul;
                    dgv_dshanghoa.Columns["thanhTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }

                CapNhatChiTietThanhToan();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ThanhToanVaLuuData(isInHoaDon: false);
        }

        private void btn_HoaDon_Click(object sender, EventArgs e)
        {
            ThanhToanVaLuuData(isInHoaDon: true);
        }

        private void ThanhToanVaLuuData(bool isInHoaDon)
        {
            string sdt = txtsdtKH.Text.Trim();
            string maNV = DTO_QLSTMN.DangNhap_DTO.MaNV ?? "AD001";
            string tenNV = DTO_QLSTMN.DangNhap_DTO.HoTen ?? "Quản trị viên";
            string makh_final = "KH000";
            string tenKH_final = "Khách vãng lai";
            string hangkh = "";

            try
            {
                if (!string.IsNullOrEmpty(sdt))
                {
                    string maTimThay = busKH.LayMaKHTheoSDT(sdt);
                    if (!string.IsNullOrEmpty(maTimThay) && maTimThay.Trim().ToUpper() != "KH000")
                    {
                        makh_final = maTimThay.Trim();
                        hangkh = busKH.GetHangKH(makh_final);

                        // 1. SỬA Ở ĐÂY: Truy vấn lấy tên khách hàng từ BUS thay vì gán bằng sdt
                        // LƯU Ý: Đổi chữ "LayTenKH" thành tên hàm lấy tên khách mà bạn đã viết trong KhachHang_BUS nhé!
                        tenKH_final = busKH.LayTenKH(makh_final);
                    }
                    else
                    {
                        DialogResult kq = MessageBox.Show("Số điện thoại chưa có hội viên. Tạo mới?", "Thông báo", MessageBoxButtons.YesNo);
                        if (kq == DialogResult.Yes)
                        {
                            new frm_KhachHang().ShowDialog();
                        }
                        return;
                    }
                }

                decimal phanTramGiam = 0;
                if (hangkh == "Vàng") phanTramGiam = 0.05m;
                else if (hangkh == "Bạc") phanTramGiam = 0.03m;
                else if (hangkh == "Đồng") phanTramGiam = 0.01m;

                decimal tongGoc = 0;
                string cleanTong = lbl_TongTien.Text.Replace("VNĐ", "").Trim();
                decimal.TryParse(cleanTong, NumberStyles.Any, cul, out tongGoc);

                decimal tongSauGiam = tongGoc * (1 - phanTramGiam);
                decimal sotiengiam = tongGoc - tongSauGiam;
                decimal khachDua = 0;
                decimal.TryParse(txt_KhachDua.Text, NumberStyles.Any, cul, out khachDua);

                if (khachDua < tongSauGiam)
                {
                    MessageBox.Show("Khách chưa đưa đủ tiền!", "Thông báo");
                    return;
                }

                string maHD_Moi = "HD" + DateTime.Now.ToString("ddHHmmss");
                if (busHD.LuuHoaDon(maHD_Moi, DateTime.Now, maNV, makh_final, tongSauGiam))
                {
                    foreach (DataGridViewRow row in dgv_dshanghoa.Rows)
                    {
                        if (row.IsNewRow || row.Cells["MaSP"].Value == null) continue;
                        string maSP = row.Cells["MaSP"].Value.ToString();
                        int slBan = Convert.ToInt32(row.Cells["SoLuong"].Value);
                        decimal giaGoc = Convert.ToDecimal(row.Cells["GiaBan"].Value);
                        decimal giaSauGiam = giaGoc * (1 - phanTramGiam);
                        busCT.LuuChiTiet(maHD_Moi, maSP, slBan, giaSauGiam);
                        SanPham_BUS.CapNhatTonKho(maSP, slBan);
                    }

                    int diemVuaCong = 0;
                    if (makh_final != "KH000")
                    {
                        diemVuaCong = busKH.XuLyTichDiemSauThanhToan(makh_final, tongSauGiam);
                    }

                    if (isInHoaDon)
                    {
                        decimal tienThua = khachDua - tongSauGiam;

                        // 2. SỬA Ở ĐÂY: Tạo chuỗi "Tên khách - Số điện thoại" để in lên hóa đơn
                        string thongTinInHoaDon = (makh_final == "KH000") ? "Khách vãng lai" : $"{tenKH_final} - {sdt}";

                        ThucHienInHoaDon(maHD_Moi, tongSauGiam, khachDua, tienThua, sotiengiam, tenNV, thongTinInHoaDon, phanTramGiam);
                    }

                    // Xử lý hiển thị thông báo
                    if (diemVuaCong > 0)
                    {
                        // Lúc này tenKH_final đã chứa Tên Thật chứ không phải sdt nữa
                        MessageBox.Show($"Thanh toán thành công!\nKhách hàng: {tenKH_final}\nĐược cộng: +{diemVuaCong} điểm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Thanh toán thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void ThucHienInHoaDon(string maHD, decimal tongSauGiam, decimal khachDua, decimal tienThua, decimal giamGia, string tenNV, string tenKH, decimal phanTramGiam)
        {
            try
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("TenSP", typeof(string));

                // 1. SỬA LỖI: Tên cột phải là "DonGia" để khớp với DataSet của file RDLC
                dt.Columns.Add("DonGia", typeof(decimal));

                dt.Columns.Add("SoLuong", typeof(int));
                dt.Columns.Add("ThanhTien", typeof(decimal));

                // Tính tiền gốc (trước khi giảm giá) để truyền vào parameter
                decimal tongGoc = tongSauGiam + giamGia;

                foreach (DataGridViewRow row in dgv_dshanghoa.Rows)
                {
                    if (row.IsNewRow || row.Cells["MaSP"].Value == null) continue;

                    decimal giaGoc = Convert.ToDecimal(row.Cells["GiaBan"].Value);
                    int sl = Convert.ToInt32(row.Cells["SoLuong"].Value);
                    decimal thanhTienSauGiam = (giaGoc * sl) * (1 - phanTramGiam);

                    dt.Rows.Add(
                        row.Cells["TenSP"].Value.ToString(),
                        giaGoc, // Dữ liệu này sẽ đẩy vào cột DonGia
                        sl,
                        thanhTienSauGiam
                    );
                }

                frm_InHoaDon frmIn = new frm_InHoaDon();
                ReportDataSource rds = new ReportDataSource("DataSet_HoaDon", dt);

                frmIn.reportViewer1.LocalReport.DataSources.Clear();
                frmIn.reportViewer1.LocalReport.DataSources.Add(rds);
                frmIn.reportViewer1.LocalReport.ReportPath = "HoaDon_Report.rdlc";

                // 2. SỬA LỖI: Sửa "paTongTien" thành "paTongCong" và thêm "paThanhTien" cho khớp RDLC
                ReportParameter[] rptParams = new ReportParameter[] {
            new ReportParameter("paMaHD", maHD),
            new ReportParameter("paNgay", DateTime.Now.ToString("dd/MM/yyyy HH:mm")),
            new ReportParameter("paNhanVien", tenNV),
            new ReportParameter("paKhachHang", tenKH),

            new ReportParameter("paTongCong", tongSauGiam.ToString("N0", cul)), // Số tiền cuối cùng phải trả
            new ReportParameter("paThanhTien", tongGoc.ToString("N0", cul)),    // Số tiền lúc chưa giảm
            
            new ReportParameter("paKhachDua", khachDua.ToString("N0", cul)),
            new ReportParameter("paTienThua", tienThua.ToString("N0", cul)),
            new ReportParameter("paGiamGia", giamGia.ToString("N0", cul))
        };

                frmIn.reportViewer1.LocalReport.SetParameters(rptParams);
                frmIn.reportViewer1.RefreshReport();
                frmIn.ShowDialog();
            }
            catch (Microsoft.Reporting.WinForms.LocalProcessingException ex)
            {
                // 3. Hiển thị lỗi sâu bên trong nếu ReportViewer vẫn crash
                string detailError = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show("Lỗi chi tiết của Report: " + detailError);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi in: " + ex.Message);
            }
        }

        private void CapNhatChiTietThanhToan()
        {
            decimal tongGoc = 0;
            foreach (DataGridViewRow row in dgv_dshanghoa.Rows)
            {
                if (!row.IsNewRow && row.Cells["GiaBan"].Value != null)
                    tongGoc += (Convert.ToDecimal(row.Cells["GiaBan"].Value) * Convert.ToInt32(row.Cells["SoLuong"].Value));
            }
            lbl_TongTien.Text = tongGoc.ToString("N0", cul) + " VNĐ";

            decimal phanTramGiam = 0;
            string sdt = txtsdtKH.Text.Trim();
            if (!string.IsNullOrEmpty(sdt))
            {
                string maKH = busKH.LayMaKHTheoSDT(sdt);
                if (!string.IsNullOrEmpty(maKH) && maKH != "KH000")
                {
                    string hangkh = busKH.GetHangKH(maKH.Trim());
                    if (hangkh == "Vàng") phanTramGiam = 0.05m;
                    else if (hangkh == "Bạc") phanTramGiam = 0.03m;
                    else if (hangkh == "Đồng") phanTramGiam = 0.01m;
                }
            }

            decimal soTienGiam = tongGoc * phanTramGiam;
            decimal tongSauGiam = tongGoc - soTienGiam;

            txt_KhuyenMai.Text = soTienGiam.ToString("N0", cul) + " VNĐ";
            lbl_TongCongCuoi.Text = tongSauGiam.ToString("N0", cul) + " VNĐ";

            decimal khachDua = 0;
            decimal.TryParse(txt_KhachDua.Text, NumberStyles.Any, cul, out khachDua);
            lblTienThua.Text = (khachDua < tongSauGiam) ? "0 VNĐ" : (khachDua - tongSauGiam).ToString("N0", cul) + " VNĐ";
            lblTienThua.ForeColor = (khachDua < tongSauGiam) ? Color.Red : Color.Green;
        }

        private void txt_KhachDua_TextChanged(object sender, EventArgs e)
        {
            string rawText = txt_KhachDua.Text.Replace(",", "").Replace(".", "");
            if (decimal.TryParse(rawText, out decimal value))
            {
                txt_KhachDua.Text = value.ToString("N0", cul);
                txt_KhachDua.SelectionStart = txt_KhachDua.Text.Length;
            }
            CapNhatChiTietThanhToan();
        }

        private void txt_KhachDua_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true;
        }

        private void txtsdtKH_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar)) e.Handled = true;
            txtsdtKH.MaxLength = 10;
        }

        private void txtsdtKH_TextChanged(object sender, EventArgs e) => CapNhatChiTietThanhToan();
        private void btn_themhoivien_Click(object sender, EventArgs e) { new frm_KhachHang().ShowDialog(); }
        private void button3_Click(object sender, EventArgs e) => this.Close();
    }
}