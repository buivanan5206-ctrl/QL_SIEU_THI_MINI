using BUS_QLSTMN;
using DTO_QLSTMN;
using Microsoft.Reporting.WinForms;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace UI_QLSTMN
{
    public partial class frm_DoanhThu : Form
    {
        DoanhThu_BUS busDT = new DoanhThu_BUS();
        HoaDon_BUS busHD = new HoaDon_BUS();

        public frm_DoanhThu()
        {
            InitializeComponent();
            SetupFinalUI(); // Gọi hàm cấu hình giao diện
        }

        private void SetupFinalUI()
        {
            // 1. Làm đẹp các bảng (DataGrid)
            ApplyGridStyle(dtgv_infosp);
            ApplyGridStyle(dtgv_chitiet);
            // 2. Cấu hình nhãn tiền CỰC KỲ QUAN TRỌNG để không rớt dòng
            lbl_tien.AutoSize = true; // Cho phép nhãn tự giãn rộng theo chiều ngang
            lbl_tien.MaximumSize = new Size(500, 0); // Giới hạn chiều ngang tối đa nếu cần
            lbl_tien.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lbl_tien.ForeColor = Color.FromArgb(46, 204, 113); // Màu xanh lục hiện đại
        }
        private void loadHD()
        {
            try
            {
                DateTime tuNgay = dtpk_tungay.Value.Date;
                DateTime denNgay = dtpk_denngay.Value.Date.AddDays(1).AddSeconds(-1);
                string maSP = txt_MaHD.Text.Trim();

                DataTable dt = busDT.LayBaoCaoDoanhThu(tuNgay, denNgay, maSP);
                dtgv_infosp.DataSource = dt;

                if (dt != null && dt.Rows.Count > 0)
                {
                    ConfigGridColumns(maSP);
                    decimal tongCong = dt.AsEnumerable().Sum(r => Convert.ToDecimal(r["TongTien"]));

                    // Hiển thị chuẩn hóa số tiền
                    lbl_tien.Text = string.Format("{0:N0} VNĐ", tongCong);
                }
                else
                {
                    lbl_tien.Text = "0 VNĐ";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
        private void ApplyGridStyle(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowHeadersVisible = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // =======================================================
            // CODE THÊM MỚI: KHÓA BẢNG (Áp dụng cho mọi bảng gọi hàm này)
            // =======================================================
            dgv.ReadOnly = true;               // Cấm sửa nội dung các ô
            dgv.AllowUserToAddRows = false;    // Tắt dòng trống (dấu *) ở cuối bảng
            dgv.AllowUserToDeleteRows = false; // Cấm bấm phím Delete để xóa dòng
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // Bôi xanh cả dòng khi click
                                                                         // =======================================================

            // Header phẳng (Flat Design)
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 128, 185);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 40;

            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgv.RowTemplate.Height = 32;
        }

        private void btn_xembaocao_Click(object sender, EventArgs e)
        {
            // 1. Lấy ngày từ DateTimePicker
            DateTime tuNgay = dtpk_tungay.Value.Date;
            DateTime denNgay = dtpk_denngay.Value.Date.AddDays(1).AddSeconds(-1);

            // 2. Lấy dữ liệu: Truyền chuỗi rỗng "" vào tham số mã HD 
            // Điều này bắt buộc hàm LayBaoCaoDoanhThu chạy vào phần lọc theo ngày (phần IF)
            DataTable dt = busDT.LayBaoCaoDoanhThu(tuNgay, denNgay, "");

            // 3. Định dạng ngày tháng hiển thị trên tiêu đề báo cáo
            string strTuNgay = dtpk_tungay.Value.ToString("dd/MM/yyyy");
            string strDenNgay = dtpk_denngay.Value.ToString("dd/MM/yyyy");

            // 4. Mở Form Báo Cáo
            frm_BaoCao baocao = new frm_BaoCao(dt, strTuNgay, strDenNgay);
            baocao.ShowDialog();
        }

        private void ConfigGridColumns(string maSP)
        {
            if (dtgv_infosp.Columns["TongTien"] != null)
            {
                dtgv_infosp.Columns["TongTien"].DefaultCellStyle.Format = "N0";
                dtgv_infosp.Columns["TongTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dtgv_infosp.Columns["TongTien"].DefaultCellStyle.ForeColor = Color.Blue;
            }

            if (string.IsNullOrEmpty(maSP))
            {
                dtgv_infosp.Columns["MaHD"].HeaderText = "Mã Hóa Đơn";
                dtgv_infosp.Columns["NgayLap"].HeaderText = "Thời Gian";
                dtgv_infosp.Columns["MaNV"].HeaderText = "Nhân Viên";
                dtgv_infosp.Columns["TongTien"].HeaderText = "Số Tiền (VNĐ)";
            }
        }

        private void dtgv_infosp_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra nếu click vào hàng hợp lệ
            if (e.RowIndex < 0) return;

            try
            {
                // 1. Lấy MaHD từ hàng vừa click (Quan trọng: Phải có cột MaHD trong DataGridView)
                if (dtgv_infosp.Columns.Contains("MaHD"))
                {
                    string maHD = dtgv_infosp.Rows[e.RowIndex].Cells["MaHD"].Value.ToString();

                    // 2. Gọi BUS để lấy dữ liệu chi tiết
                    // Bỏ điều kiện string.IsNullOrEmpty(txt_MaHD.Text) để click luôn chạy
                    dtgv_chitiet.DataSource = busDT.LayChiTietSanPham(maHD);

                    // 3. Định dạng lại các cột tiền cho bảng chi tiết
                    if (dtgv_chitiet.Columns.Contains("DonGia"))
                    {
                        dtgv_chitiet.Columns["DonGia"].DefaultCellStyle.Format = "N0";
                        dtgv_chitiet.Columns["DonGia"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }

                    // Lưu ý: Kiểm tra tên cột trong DAL là "ThanhTien" hay "TongTien" để định dạng đúng
                    if (dtgv_chitiet.Columns.Contains("ThanhTien"))
                    {
                        dtgv_chitiet.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
                        dtgv_chitiet.Columns["ThanhTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                }

                // 4. Hiển thị mã nhân viên lên textbox (nếu cần)
                if (dtgv_infosp.Columns.Contains("MaNV"))
                {
                    txt_manv.Text = dtgv_infosp.Rows[e.RowIndex].Cells["MaNV"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị chi tiết: " + ex.Message);
            }
        }

        private void frm_DoanhThu_Load(object sender, EventArgs e)
        {
            txt_manv.Text = DangNhap_DTO.MaNV;
            txt_manv.ReadOnly = true;

            // --- BẮT ĐẦU ĐOẠN CODE THÊM MỚI ---

            // Tạm thời ngắt sự kiện ValueChanged để tránh form bị load dữ liệu 2 lần gây giật lag
            dtpk_tungay.ValueChanged -= dtpk_tungay_ValueChanged;

            // Gán ngày cũ nhất lấy từ Database vào DateTimePicker "Từ Ngày"
            dtpk_tungay.Value = busDT.LayNgayHoaDonCuNhat();

            // Bật lại sự kiện ValueChanged sau khi gán xong
            dtpk_tungay.ValueChanged += dtpk_tungay_ValueChanged;

            // --- KẾT THÚC ĐOẠN CODE THÊM MỚI ---

            // Load dữ liệu lên bảng
            loadHD();
        }

        private void dtpk_tungay_ValueChanged(object sender, EventArgs e)
        {
            loadHD();
        }

        private void dtpk_denngay_ValueChanged(object sender, EventArgs e)
        {
            loadHD();
        }

        private void txt_MaHD_TextChanged(object sender, EventArgs e)
        {
            loadHD();
        }
    }
}