using BUS_QLSTMN;
using DAO_QLSTMN;
using DTO_QLSTMN;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI_QLSTMN
{
    public partial class frm_NCC : Form
    {
        public frm_NCC()
        {
            InitializeComponent();
        }
        NhaCungCap_BUS bus = new NhaCungCap_BUS();
        private void frm_NCC_Load(object sender, EventArgs e)
        {
            dtgv_ncc.DataSource = bus.getNhaCungCap();

            // =======================================================
            // CODE THÊM MỚI: KHÓA BẢNG DATA GRID VIEW NHÀ CUNG CẤP
            // =======================================================
            dtgv_ncc.ReadOnly = true;               // Cấm sửa nội dung các ô
            dtgv_ncc.AllowUserToAddRows = false;    // Tắt dòng trống (dấu *) ở cuối bảng
            dtgv_ncc.AllowUserToDeleteRows = false; // Cấm bấm phím Delete để xóa dòng
            dtgv_ncc.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // Bôi xanh cả dòng khi click
                                                                              // =======================================================

            txt_tenncc.TabIndex = 0;
            txt_sdt.TabIndex = 2;
            txt_diachi.TabIndex = 1;
            txt_sdt.MaxLength = 10;
            // Map dữ liệu vào cột có sẵn
        }
        public void loadALL()
        {
            txt_tenncc.Clear();
            txt_diachi.Clear();
            txt_sdt.Clear();
        }
        private void btn_them_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra đầu vào (Bắt buộc phải nhập Tên NCC)
            if (string.IsNullOrWhiteSpace(txt_tenncc.Text))
            {
                MessageBox.Show("Vui lòng nhập Tên Nhà Cung Cấp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_tenncc.Focus(); // Đưa con trỏ chuột về ô Tên NCC
                return;
            }

            // 2. Gán dữ liệu vào DTO
            NhaCungCap_DTO ncc = new NhaCungCap_DTO();
            ncc.TenNCC = txt_tenncc.Text;
            ncc.DiaChiNCC = txt_diachi.Text;

            // SỬA LỖI: Gán đúng Textbox chứa số điện thoại
            ncc.SDTNCC = txt_sdt.Text;

            try
            {
                // 3. Gọi hàm từ lớp BUS để lưu vào SQL
                if (bus.ThemNCC(ncc))
                {
                    MessageBox.Show("Thêm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // SỬA LỖI: Load lại DataGridView bằng hàm lấy danh sách, không gọi lại hàm ThemNCC()
                    // Giả sử bạn có hàm HienThiDanhSach() hoặc tương tự để load dữ liệu lên lưới:
                    // HienThiDanhSach(); 
                    dtgv_ncc.DataSource = bus.getNhaCungCap();
                    // Xóa trắng các ô nhập liệu để chuẩn bị nhập người tiếp theo
                  loadALL();
                }
                else
                {
                    MessageBox.Show("Thêm thất bại, vui lòng thử lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txt_sdt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Báo cho hệ thống biết "Đã xử lý xong, đừng in ký tự này ra màn hình"
            }
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            try
            {
                if (dtgv_ncc.CurrentRow == null) return;
                NhaCungCap_DTO ncc = new NhaCungCap_DTO();
                ncc.MaNCC = dtgv_ncc.CurrentRow.Cells["MaNCC"].Value.ToString();
                ncc.TenNCC = dtgv_ncc.CurrentRow.Cells["TenNCC"].Value.ToString();
                ncc.DiaChiNCC = txt_diachi.Text;
                ncc.SDTNCC = txt_sdt.Text;
                if (bus.SuaNCC(ncc))
                {
                    MessageBox.Show("Cập nhật thành công!");
                    dtgv_ncc.DataSource = bus.getNhaCungCap();
                    loadALL();
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi sửa: " + ex.Message); }
        }

        private void dtgv_ncc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dtgv_ncc.Rows[e.RowIndex];
                txt_tenncc.Text = row.Cells["TenNCC"].Value?.ToString();
                txt_diachi.Text = row.Cells["DiaChi"].Value?.ToString();
                txt_sdt.Text = row.Cells["SDT"].Value?.ToString();
            }
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (dtgv_ncc.CurrentRow == null)
                {
                    MessageBox.Show("Hãy chọn nhà cung cấp muốn xóa!");
                    return;
                }

                string maNCC = dtgv_ncc.CurrentRow.Cells["MaNCC"].Value.ToString();
                DialogResult dr = MessageBox.Show("Xóa nhà cung cấp này?", "Xác nhận", MessageBoxButtons.YesNo);

                if (dr == DialogResult.Yes)
                {
                    if (bus.xoaNCC(maNCC))
                    {
                        MessageBox.Show("Xóa thành công!");
                        dtgv_ncc.DataSource = bus.getNhaCungCap();
                        loadALL();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi xóa: " + ex.Message); }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            string tuKhoa = txt_TimKiem.Text.Trim();

            if (string.IsNullOrEmpty(tuKhoa))
            {
                dtgv_ncc.DataSource = bus.getNhaCungCap(); // Trả lại danh sách gốc nếu xóa trắng ô tìm kiếm
            }
            else
            {
                dtgv_ncc.DataSource = bus.TimKiemNhaCungCap(tuKhoa); // Vừa gõ vừa lọc
            }
        }
    }
}
