using BUS_QLSTMN;
using DAO_QLSTMN;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq; // THƯ VIỆN BẮT BUỘC để sử dụng Skip và Take
using System.Windows.Forms;

namespace UI_QLSTMN
{
    public partial class frm_BanHang : Form
    {
        public frm_BanHang()
        {
            InitializeComponent();
        }

        BanHang_BUS busLoai = new BanHang_BUS();
        CultureInfo cul = new CultureInfo("vi-VN");

        // ==========================================
        // KHAI BÁO BIẾN PHÂN TRANG
        // ==========================================
        int currentPage = 1;      // Trang hiện tại
        int pageSize = 12;        // Số dòng mỗi trang (Có thể chỉnh thành 10, 15 tùy ý)
        int totalPages = 1;       // Tổng số trang
        DataTable dtGoc;          // Lưu toàn bộ dữ liệu đang xem để phân trang trên RAM
        // ==========================================

        private void frm_BanHang_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            this.Text = "Phần mềm Quản lý Siêu thị Mini";

            DataTable dtloai = busLoai.LayTatCaLoai();

            flpn_danhmuc.Controls.Clear();
            Button btnTatCa = new Button();
            btnTatCa.Text = "TẤT CẢ";
            btnTatCa.Tag = "ALL";
            btnTatCa.Size = new Size(180, 60);
            btnTatCa.FlatStyle = FlatStyle.Flat;
            btnTatCa.BackColor = Color.LightSkyBlue;
            btnTatCa.Font = new Font(btnTatCa.Font, FontStyle.Bold);
            btnTatCa.Click += Btn_Click;
            flpn_danhmuc.Controls.Add(btnTatCa);

            foreach (DataRow row in dtloai.Rows)
            {
                Button btnLoai = new Button();
                btnLoai.Text = row["TenLoai"].ToString();
                btnLoai.Tag = row["MaLoai"].ToString();
                btnLoai.Size = new Size(180, 60);
                btnLoai.FlatStyle = FlatStyle.Flat;
                btnLoai.BackColor = Color.White;
                btnLoai.Click += Btn_Click;
                flpn_danhmuc.Controls.Add(btnLoai);
            }

            DinhDangLuoiHoaDon();

            // Tự động kích hoạt hiển thị trang đầu tiên của mục TẤT CẢ
            btnTatCa.PerformClick();
        }

        private void Btn_Click(object sender, EventArgs e)
        {
            Button btnLoai = (Button)sender;
            string maLoaiDaChon = btnLoai.Tag.ToString();

            // 1. Tải toàn bộ dữ liệu theo loại vào biến trung gian dtGoc
            if (maLoaiDaChon == "ALL")
                dtGoc = busLoai.LayTatCaMatHang();
            else
                dtGoc = busLoai.LocSanPham(maLoaiDaChon);

            // 2. Reset trạng thái phân trang
            currentPage = 1;
            txt_TimKiem.Text = "";

            // 3. Hiển thị dữ liệu lên lưới theo trang
            HienThiDuLieuPhanTrang();
        }

        // HÀM XỬ LÝ CHÍNH CHO VIỆC PHÂN TRANG
        private void HienThiDuLieuPhanTrang()
        {
            if (dtGoc == null || dtGoc.Rows.Count == 0)
            {
                dtgv_dssp.DataSource = null;
                lbl_PageNumber.Text = "0 / 0";
                btn_Prev.Enabled = btn_Next.Enabled = false;
                return;
            }

            // Tính tổng số trang
            totalPages = (int)Math.Ceiling((double)dtGoc.Rows.Count / pageSize);

            // Trích xuất dữ liệu của trang hiện tại bằng LINQ
            var query = dtGoc.AsEnumerable()
                             .Skip((currentPage - 1) * pageSize)
                             .Take(pageSize);

            if (query.Any())
            {
                dtgv_dssp.DataSource = query.CopyToDataTable();
            }
            else
            {
                dtgv_dssp.DataSource = null;
            }

            // Cập nhật giao diện điều hướng
            lbl_PageNumber.Text = $"{currentPage} / {totalPages}";
            btn_Prev.Enabled = (currentPage > 1);
            btn_Next.Enabled = (currentPage < totalPages);

            DinhDangLuoiDanhSach();
        }

  

        private void DinhDangLuoiDanhSach()
        {
            dtgv_dssp.ReadOnly = true;
            if (dtgv_dssp.Columns.Contains("GiaBan"))
            {
                dtgv_dssp.Columns["GiaBan"].DefaultCellStyle.Format = "N0";
                dtgv_dssp.Columns["GiaBan"].DefaultCellStyle.FormatProvider = cul;
                dtgv_dssp.Columns["GiaBan"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            dtgv_dssp.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void DinhDangLuoiHoaDon()
        {
            if (dgv_hoadon.Columns.Contains("GiaBan"))
            {
                dgv_hoadon.Columns["GiaBan"].DefaultCellStyle.Format = "N0";
                dgv_hoadon.Columns["GiaBan"].DefaultCellStyle.FormatProvider = cul;
                dgv_hoadon.Columns["GiaBan"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            foreach (DataGridViewColumn col in dgv_hoadon.Columns)
            {
                col.ReadOnly = (col.Name != "SoLuong");
            }
        }

        private void btn_themhd_Click(object sender, EventArgs e)
        {
            if (dtgv_dssp.CurrentRow != null)
            {
                int soLuongTon = Convert.ToInt32(dtgv_dssp.CurrentRow.Cells["SoLuongTon"].Value);
                if (soLuongTon == 0)
                {
                    MessageBox.Show("Sản phẩm này đã hết hàng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maSP = dtgv_dssp.CurrentRow.Cells["MaSP"].Value.ToString();
                string tenSP = dtgv_dssp.CurrentRow.Cells["TenSP"].Value.ToString();
                decimal giaBan = Convert.ToDecimal(dtgv_dssp.CurrentRow.Cells["GiaBan"].Value);

                bool daTonTai = false;
                int rowSuaIndex = -1;

                foreach (DataGridViewRow row in dgv_hoadon.Rows)
                {
                    if (!row.IsNewRow && row.Cells["MaSP"].Value?.ToString() == maSP)
                    {
                        int soLuongCu = Convert.ToInt32(row.Cells["SoLuong"].Value);
                        if (soLuongCu + 1 > soLuongTon)
                        {
                            MessageBox.Show($"Số lượng vượt quá tồn kho!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        row.Cells["SoLuong"].Value = soLuongCu + 1;
                        daTonTai = true;
                        rowSuaIndex = row.Index;
                        break;
                    }
                }

                if (!daTonTai)
                {
                    rowSuaIndex = dgv_hoadon.Rows.Add(maSP, tenSP, giaBan, 1);
                }

                CapNhatTongTien();
                if (rowSuaIndex != -1)
                {
                    dgv_hoadon.Focus();
                    dgv_hoadon.CurrentCell = dgv_hoadon.Rows[rowSuaIndex].Cells["SoLuong"];
                    dgv_hoadon.BeginEdit(true);
                }
            }
        }

        private void CapNhatTongTien()
        {
            decimal tongCong = 0;
            foreach (DataGridViewRow row in dgv_hoadon.Rows)
            {
                if (!row.IsNewRow && row.Cells["GiaBan"].Value != null)
                {
                    decimal giaBan = Convert.ToDecimal(row.Cells["GiaBan"].Value);
                    int soLuong = Convert.ToInt32(row.Cells["SoLuong"].Value);
                    tongCong += (giaBan * soLuong);
                }
            }
            lbl_tonggia.Text = tongCong.ToString("N0", cul) + " VNĐ";
        }

        private void txt_TimKiem_TextChanged(object sender, EventArgs e)
        {
            if (dtGoc != null)
            {
                string tuKhoa = txt_TimKiem.Text.Trim();

                // Lọc trên View của dtGoc
                dtGoc.DefaultView.RowFilter = string.Format("TenSP LIKE '%{0}%' OR MaSP LIKE '%{0}%'", tuKhoa);

                // Khi tìm kiếm, hiển thị trực tiếp kết quả (không phân trang để dễ tìm)
                dtgv_dssp.DataSource = dtGoc.DefaultView.ToTable();

                // Vô hiệu hóa phân trang tạm thời khi đang tìm kiếm
                btn_Prev.Enabled = btn_Next.Enabled = false;
                lbl_PageNumber.Text = "...";

                if (string.IsNullOrEmpty(tuKhoa)) HienThiDuLieuPhanTrang();
            }
        }

        private void btn_xoahd_Click(object sender, EventArgs e)
        {
            if (dgv_hoadon.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Xóa sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    foreach (DataGridViewRow row in dgv_hoadon.SelectedRows)
                    {
                        if (!row.IsNewRow) dgv_hoadon.Rows.Remove(row);
                    }
                    CapNhatTongTien();
                }
            }
        }

        private int LaySoLuongTon(string maSP)
        {
            // Tìm trong bảng gốc dtGoc để lấy tồn kho chính xác nhất
            DataRow[] rows = dtGoc.Select($"MaSP = '{maSP}'");
            if (rows.Length > 0) return Convert.ToInt32(rows[0]["SoLuongTon"]);
            return 0;
        }

        private void dgv_hoadon_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (dgv_hoadon.Columns[e.ColumnIndex].Name == "SoLuong")
            {
                DataGridViewRow row = dgv_hoadon.Rows[e.RowIndex];
                if (row.IsNewRow) return;

                string maSP = row.Cells["MaSP"].Value.ToString();
                int soLuongMoi;
                if (!int.TryParse(row.Cells["SoLuong"].Value?.ToString(), out soLuongMoi) || soLuongMoi <= 0)
                {
                    MessageBox.Show("Số lượng không hợp lệ!");
                    row.Cells["SoLuong"].Value = 1;
                }
                else
                {
                    int tonKho = LaySoLuongTon(maSP);
                    if (soLuongMoi > tonKho)
                    {
                        MessageBox.Show($"Chỉ còn {tonKho} sản phẩm!");
                        row.Cells["SoLuong"].Value = tonKho;
                    }
                }
                CapNhatTongTien();
            }
        }

        private void btn_thanhtoan_Click(object sender, EventArgs e)
        {
            List<HoaDonThanhToan_DTO> list = new List<HoaDonThanhToan_DTO>();
            foreach (DataGridViewRow row in dgv_hoadon.Rows)
            {
                if (!row.IsNewRow)
                {
                    list.Add(new HoaDonThanhToan_DTO
                    {
                        MaSP = row.Cells["MaSP"].Value.ToString(),
                        TenSP = row.Cells["TenSP"].Value.ToString(),
                        GiaBan = Convert.ToDecimal(row.Cells["GiaBan"].Value),
                        SoLuong = Convert.ToInt32(row.Cells["SoLuong"].Value),
                    });
                }
            }
            dgv_hoadon.Rows.Clear();
            lbl_tonggia.Text = "";
            HoaDonThanhToan_Bus.SetHoaDonThanhToan_DTOs(list);
            frm_ThanhToan frmThanhToan = new frm_ThanhToan();
            frmThanhToan.ShowDialog();
        }

        private void btn_Prev_Click_1(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                HienThiDuLieuPhanTrang();
            }
        }

        private void btn_Next_Click(object sender, EventArgs e)
        {
            if (currentPage < totalPages)
            {
                currentPage++;
                HienThiDuLieuPhanTrang();
            }
        }
    }
}