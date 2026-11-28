using BUS_QLSTMN;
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
    public partial class Frm_TonKho : Form
    {
        SanPham_BUS spBUS = new SanPham_BUS();
        public Frm_TonKho()
        {
            InitializeComponent();
        }

        private void Frm_TonKho_Load(object sender, EventArgs e)
        {
            dgv_SPTon.DataSource = spBUS.getSPTon();
            // =======================================================
            // CODE THÊM MỚI: KHÓA BẢNG DATA GRID VIEW TỒN KHO
            // =======================================================
            dgv_SPTon.ReadOnly = true;               // Cấm sửa nội dung các ô
            dgv_SPTon.AllowUserToAddRows = false;    // Tắt dòng trống (dấu *) ở cuối bảng
            dgv_SPTon.AllowUserToDeleteRows = false; // Cấm bấm phím Delete để xóa dòng
                                                                               // =======================================================
                                                                               // ... (Các code load dữ liệu cũ của bạn để đó) ...
            dgv_SPTon.Columns["GiaNhap"].DefaultCellStyle.Format = "N0";
            dgv_SPTon.Columns["GiaBan"].DefaultCellStyle.Format = "N0";
            // Thêm các mục vào ComboBox Trạng Thái
            cbo_TrangThai.Items.Clear();
            cbo_TrangThai.Items.Add("Tất cả");
            cbo_TrangThai.Items.Add("Còn ít");
            cbo_TrangThai.Items.Add("Còn hàng");
            cbo_TrangThai.Items.Add("Dư tồn");
            cbo_TrangThai.Items.Add("Hết hàng");

            // Chọn mặc định là "Tất cả" khi mới mở Form
            cbo_TrangThai.SelectedIndex = 0;
            TinhTongGiaTriTon();
        }
        private void TinhTongGiaTriTon()
        {
            decimal tongGiaTri = 0;

            // Giả sử tên DataGridView của bạn là dgvTonKho (Bạn đổi tên cho đúng thực tế nhé)
            foreach (DataGridViewRow row in dgv_SPTon.Rows)
            {
                // Bỏ qua dòng trống (nếu có)
                if (row.IsNewRow) continue;

                try
                {
                    // Lấy giá trị từ các cột
                    decimal giaNhap = Convert.ToDecimal(row.Cells["GiaNhap"].Value);
                    decimal soLuong = Convert.ToDecimal(row.Cells["SoLuongTon"].Value);

                    // Cộng dồn vào tổng
                    tongGiaTri += (giaNhap * soLuong);
                }
                catch
                {
                    // Nếu dữ liệu bị lỗi hoặc null thì bỏ qua
                    continue;
                }
            }

            // Hiển thị ra Label (Ví dụ Label của bạn tên là lblTongGiaTri)
            // Dùng "N0" để định dạng số có dấu phẩy phân cách hàng nghìn
            label4.Text = "Tổng Giá Trị Tồn: " + tongGiaTri.ToString("N0") + " VNĐ";
        }
        private void LocDuLieu()
        {
            // Kiểm tra xem lưới đã có dữ liệu chưa
            if (dgv_SPTon.DataSource == null) return;

            DataTable dt = (DataTable)dgv_SPTon.DataSource;

            // Tạo một danh sách chứa các điều kiện lọc
            List<string> listDieuKien = new List<string>();

            // 1. Điều kiện từ TextBox (Mã SP)
            string tuKhoa = txt_MaSP.Text.Trim();
            if (!string.IsNullOrEmpty(tuKhoa))
            {
                // Dùng LIKE '%...%' để tìm kiếm gần đúng. 
                // Ví dụ gõ "001" nó sẽ tự tìm ra "SP001"
                listDieuKien.Add(string.Format("MaSP LIKE '%{0}%'", tuKhoa));

                // MẸO: Nếu bạn muốn ô TextBox này tìm được CẢ Mã SP và Tên SP thì đổi dòng trên thành:
                // listDieuKien.Add(string.Format("(MaSP LIKE '%{0}%' OR TenSP LIKE '%{0}%')", tuKhoa));
            }

            // 2. Điều kiện từ ComboBox (Trạng Thái)
            if (cbo_TrangThai.SelectedItem != null)
            {
                string trangThai = cbo_TrangThai.SelectedItem.ToString();
                if (trangThai != "Tất cả")
                {
                    listDieuKien.Add(string.Format("TrangThai = '{0}'", trangThai));
                }
            }

            // 3. Gộp các điều kiện lại và áp dụng lọc
            if (listDieuKien.Count > 0)
            {
                // Nối các điều kiện bằng chữ AND (Vừa thỏa mãn mã, vừa thỏa mãn trạng thái)
                dt.DefaultView.RowFilter = string.Join(" AND ", listDieuKien);
            }
            else
            {
                // Nếu không có điều kiện nào (TextBox rỗng và ComboBox là 'Tất cả') -> Bỏ lọc
                dt.DefaultView.RowFilter = "";
            }
            CapNhatThongKe();
        }
        private void CapNhatThongKe()
        {
            // Đếm số dòng hiện có trên lưới
            int count = dgv_SPTon.Rows.Count;

            // Lưu ý: Nếu DataGridView của bạn cho phép thêm dòng mới (AllowUserToAddRows = true)
            // thì nó sẽ đếm luôn cả dòng trống cuối cùng đó. Ta cần trừ đi 1.
            if (dgv_SPTon.AllowUserToAddRows)
            {
                count = count - 1;
            }

            // Hiển thị lên Label
            label3.Text = "Tổng Số Mặt Hàng: " + count;
        }
        private void DinhDangMauTrangThai(DataGridViewCellFormattingEventArgs e)
        {
            // Kiểm tra đúng cột "TrangThai"
            if (dgv_SPTon.Columns[e.ColumnIndex].Name == "TrangThai" && e.Value != null)
            {
                string status = e.Value.ToString().Trim();

                // Luôn để chữ màu đen cho chuyên nghiệp
                e.CellStyle.ForeColor = Color.Black;

                switch (status)
                {
                    case "Hết hàng":
                        // Đỏ pastel dịu nhẹ
                        e.CellStyle.BackColor = Color.FromArgb(255, 200, 200);
                        break;
                    case "Còn ít":
                        // Vàng cam pastel
                        e.CellStyle.BackColor = Color.FromArgb(255, 245, 180);
                        break;
                    case "Còn hàng":
                        // Xanh lá pastel
                        e.CellStyle.BackColor = Color.FromArgb(200, 255, 200);
                        break;
                    case "Dư tồn":
                        // Xanh dương pastel
                        e.CellStyle.BackColor = Color.FromArgb(130, 175, 205);
                        break;
                }
            }
        }

        private void dgv_SPTon_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            DinhDangMauTrangThai(e);
        }

        private void cbo_TrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {
            LocDuLieu(); // Chỉ gọi hàm dùng chung là xong!
            TinhTongGiaTriTon();
        }

        private void txt_MaSP_TextChanged(object sender, EventArgs e)
        {
            LocDuLieu(); // Chỉ gọi hàm dùng chung là xong!
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frm_NhapKho frmNhap = new frm_NhapKho();
            frmNhap.ShowDialog();
            dgv_SPTon.DataSource = spBUS.getSPTon();
            LocDuLieu();
        }
    }
}
