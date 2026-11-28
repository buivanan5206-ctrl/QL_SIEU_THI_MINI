using BUS_QLSTMN;
using DAO_QLSTMN;
using DTO_QLSTMN; // Chỉ cần using BUS và DTO, UI không nên dùng DAO trực tiếp
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace UI_QLSTMN
{
    public partial class frm_NhapKho : Form
    {
        // Khởi tạo các đối tượng BUS dùng chung cho toàn form để tối ưu hóa
        NhaCungCap_BUS busNCC = new NhaCungCap_BUS();
        SanPham_BUS busSP = new SanPham_BUS();

        public frm_NhapKho()
        {
            InitializeComponent();
        }

        private void frm_NhapKho_Load(object sender, EventArgs e)
        {
            // 1. Cấu hình và load dữ liệu cho Bảng 1 (dgv_DSncc)
            dgv_DSncc.AutoGenerateColumns = false; // Ngăn tự sinh cột
            dgv_DSncc.DataSource = busNCC.getNhaCungCap();

            // Map dữ liệu vào cột có sẵn (đảm bảo tên cột trong grid là đúng)
            dgv_DSncc.Columns["MaNCC"].DataPropertyName = "MaNCC";
            dgv_DSncc.Columns["TenNCC"].DataPropertyName = "TenNCC";
            dgv_DSncc.Columns["DiaChi"].DataPropertyName = "DiaChi";
            dgv_DSncc.Columns["SDT"].DataPropertyName = "SDT";

            // KHÓA BẢNG 1: Không cho sửa, không cho thêm dòng trống, không cho xóa
            dgv_DSncc.ReadOnly = true;
            dgv_DSncc.AllowUserToAddRows = false;
            dgv_DSncc.AllowUserToDeleteRows = false;

            // 2. Gán các thông tin tự động khác
            txtMaPhieu.Text = busSP.LayMaMoi();
            txtMaPhieu.ReadOnly = true; // Khóa TextBox lại
            txtNhanVien.ReadOnly = true;

            // Lấy họ tên nhân viên từ DTO đăng nhập
            txtNhanVien.Text = DTO_QLSTMN.DangNhap_DTO.HoTen;

            // 3. Cấu hình cho Bảng 2 (dgv_DSSPNCC)
            dgv_DSSPNCC.AutoGenerateColumns = false; // Cũng không cho tự sinh cột

            // KHÓA BẢNG 2: Không cho sửa, không cho thêm dòng trống, không cho xóa
            dgv_DSSPNCC.ReadOnly = true;
            dgv_DSSPNCC.AllowUserToAddRows = false;
            dgv_DSSPNCC.AllowUserToDeleteRows = false;

            // =========================================================
            // 4. CODE THÊM MỚI: KHÓA CỘT CHO BẢNG 3 (dgv_dsNhap)
            // =========================================================
            // Đồng thời tắt luôn dòng trắng thêm mới thủ công dưới cùng của bảng 3
            dgv_dsNhap.AllowUserToAddRows = false;

            foreach (DataGridViewColumn col in dgv_dsNhap.Columns)
            {
                // Chỉ mở khóa cho cột GiaNhap và SoLuongNhap
                if (col.Name == "GiaNhap" || col.Name == "SoLuongNhap")
                {
                    col.ReadOnly = false; // Cho phép sửa
                }
                else
                {
                    col.ReadOnly = true;  // Khóa lại (Mã SP, Tên SP, Đơn Vị Tính...)
                }
            }
        }

        // =========================================================================
        // LUỒNG TỰ ĐỘNG 1: CLICK BẢNG 1 -> ĐỔ DỮ LIỆU XUỐNG BẢNG 2
        // =========================================================================
        private void dgv_DSncc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Bắt lỗi nếu click vào dòng tiêu đề (Header row)
            if (e.RowIndex < 0) return;

            // Lấy dòng dữ liệu từ lưới NCC
            DataGridViewRow row = dgv_DSncc.Rows[e.RowIndex];

            // 1. Hiển thị thông tin NCC xuống các TextBox/Label
            lblShowTenNCC.Text = row.Cells["TenNCC"].Value.ToString();
            lblshowDiaChiNcc.Text = row.Cells["DiaChi"].Value.ToString();
            lblshowSDTncc.Text = row.Cells["SDT"].Value.ToString();

            // 2. [LỖI ĐÃ SỬA]: Lấy mã NCC để load sản phẩm vào BẢNG 2 (dgv_DSSPNCC), không phải Bảng 3
            string maNCC = row.Cells["MaNCC"].Value.ToString();
            dgv_DSSPNCC.AutoGenerateColumns = true;
            dgv_DSSPNCC.DataSource = busSP.getSanPhamNCC(maNCC); // Đổ dữ liệu vào lưới ở giữa
        }

        // =========================================================================
        // LUỒNG TỰ ĐỘNG 2: NHẤP ĐÚP (DOUBLE CLICK) BẢNG 2 -> COPY XUỐNG BẢNG 3
        // =========================================================================
        private void dgv_DSSPNCC_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Bắt lỗi nếu nhấp đúp vào dòng tiêu đề
            if (e.RowIndex < 0) return;

            try
            {
                // 1. Lấy dữ liệu từ dòng được nhấp đúp ở Bảng 2 (Bảng giữa)
                // [QUAN TRỌNG]: Phải đảm bảo "MaSP", "TenSP", "DonViTinh" là đúng tên cột trong Designer của dgv_DSSPNCC
                DataGridViewRow rowSource = dgv_DSSPNCC.Rows[e.RowIndex];
                string maSP = rowSource.Cells["MaSP"].Value.ToString();
                string tenSP = rowSource.Cells["TenSP"].Value.ToString();
                string donVi = rowSource.Cells["DonViTinh"].Value.ToString();

                // 2. Kiểm tra trùng lặp trong Bảng 3 (Bảng cuối cùng - dgv_dsNhap)
                // Chúng ta so sánh dựa trên Mã SP
                bool daCo = false;
                foreach (DataGridViewRow rowDest in dgv_dsNhap.Rows)
                {
                    // [QUAN TRỌNG]: Phải đảm bảo "colMaSP" là đúng tên cột trong Designer của dgv_dsNhap
                    if (rowDest.Cells["MaSP"].Value != null && rowDest.Cells["MaSP"].Value.ToString() == maSP)
                    {
                        daCo = true;
                        break;
                    }
                }

                // 3. Nếu chưa trùng, thêm một hàng mới vào Bảng 3
                if (!daCo)
                {
                    // Chúng ta truyền vào: Mã SP, Tên SP, Đơn Vị, Giá Nhập=0, Số Lượng=0
                    // [QUAN TRỌNG]: DataGridView 3 (dgv_dsNhap) phải được tạo sẵn các cột trống này trong Designer
                    dgv_dsNhap.Rows.Add(maSP, tenSP, donVi, 0, 0);
                }
                else
                {
                    MessageBox.Show("Sản phẩm này đã có trong danh sách nhập rồi!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // =========================================================================
        // PHẦN CHỈNH SỬA VÀ RÀNG BUỘC CHO BẢNG 3 (DATA ENTRY)
        // =========================================================================

        private void dgv_dsNhap_EditingControlShowing_1(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dgv_dsNhap.CurrentCell == null)
            {
                return;
            }
            string columnName = dgv_dsNhap.CurrentCell.OwningColumn.Name;

            // Thay "GiaNhap" và "SoLuong" bằng đúng TÊN CỘT (Name) của bạn trong Design
            if (columnName == "GiaNhap" || columnName == "SoLuongNhap")
            {
                TextBox txt = e.Control as TextBox;
                if (txt != null)
                {
                    // Gỡ bỏ sự kiện cũ (nếu có) để tránh code chạy trùng lặp nhiều lần
                    txt.KeyPress -= new KeyPressEventHandler(ChiChoPhepNhapSo_KeyPress);

                    // Gắn sự kiện kiểm tra phím bấm vào ô TextBox này
                    txt.KeyPress += new KeyPressEventHandler(ChiChoPhepNhapSo_KeyPress);
                }
            }
        }

        // Hàm kiểm tra phím nhấn có phải là số hay không
        private void ChiChoPhepNhapSo_KeyPress(object sender, KeyPressEventArgs e)
        {
            // char.IsControl: Cho phép dùng các phím điều khiển như Backspace, Delete...
            // char.IsDigit: Cho phép gõ các số từ 0-9
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                // Nếu phím gõ không phải là số và không phải phím điều khiển -> Hủy thao tác (không hiện lên ô)
                e.Handled = true;
            }
        }

        // =========================================================================
        // CÁC SỰ KIỆN NÚT BẤM KHÁC (GIỮ NGUYÊN)
        // =========================================================================
        private void button5_Click(object sender, EventArgs e)
        {
            string maNCCChon = dgv_DSncc.CurrentRow.Cells["MaNCC"].Value.ToString();
            frm_SanPham frmSanPham = new frm_SanPham(maNCCChon);
            frmSanPham.ShowDialog();
            dgv_DSSPNCC.DataSource = busSP.getSanPhamNCC(maNCCChon);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            frm_NCC frmncc = new frm_NCC();
            frmncc.ShowDialog();
        }

        private void txtNhanVien_TextChanged(object sender, EventArgs e)
        {
        }

        private void TinhTongTien()
        {
            double tongCong = 0;

            // Duyệt qua tất cả các dòng để tính tổng
            foreach (DataGridViewRow row in dgv_dsNhap.Rows)
            {
                if (!row.IsNewRow)
                {
                    double gia = 0;
                    double sl = 0;

                    // Đảm bảo tên cột "GiaNhap" và "SoLuongNhap" khớp 100% với Name của cột
                    if (row.Cells["GiaNhap"].Value != null)
                        double.TryParse(row.Cells["GiaNhap"].Value.ToString(), out gia);

                    if (row.Cells["SoLuongNhap"].Value != null)
                        double.TryParse(row.Cells["SoLuongNhap"].Value.ToString(), out sl);

                    tongCong += (gia * sl);
                }
            }

            // Hiển thị ra Label Tổng Cộng (Thay lblTongCong bằng tên Label của bạn, ví dụ lbl_tien)
            lbl_tien.Text = tongCong.ToString("N0") + " VNĐ";
        }
        private void dgv_dsNhap_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            string columnName = dgv_dsNhap.Columns[e.ColumnIndex].Name;
            if (columnName == "GiaNhap" || columnName == "SoLuongNhap")
            {
                TinhTongTien(); // Chỉ cần gọi 1 dòng này là xong!
            }
        }

        private void btnLuuPhieu_Click(object sender, EventArgs e)
        {
            // 1. Tạo DTO Phiếu Nhập
            PhieuNhap_DTO pn = new PhieuNhap_DTO();
            pn.MaPN = txtMaPhieu.Text; // Lấy từ text box mã phiếu
            pn.MaNV = DTO_QLSTMN.DangNhap_DTO.MaNV;    // Lấy từ textbox hoặc biến toàn cục nhân viên đang đăng nhập
            if (dgv_DSncc.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một Nhà Cung Cấp từ danh sách phía trên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Dừng lại, không cho lưu tiếp
            }

            // 2. Lấy Mã NCC từ dòng đang được bôi xanh trên DataGridView
            pn.MaNCC = dgv_DSncc.CurrentRow.Cells["MaNCC"].Value.ToString();
            string chuoiTien = lbl_tien.Text.Replace(" VNĐ", "").Replace(",", "").Trim();
            pn.TongTien = decimal.Parse(chuoiTien);

            // 2. Tạo danh sách Chi Tiết Phiếu Nhập từ DataGridView
            List<ChiTietPhieuNhap_DTO> listCT = new List<ChiTietPhieuNhap_DTO>();

            foreach (DataGridViewRow row in dgv_dsNhap.Rows)
            {
                // Bỏ qua dòng trống cuối cùng của DataGridView
                if (!row.IsNewRow && row.Cells["MaSP"].Value != null)
                {
                    ChiTietPhieuNhap_DTO ct = new ChiTietPhieuNhap_DTO();
                    ct.MaPN = pn.MaPN;
                    ct.MaSP = row.Cells["MaSP"].Value.ToString(); // Lưu ý Name của cột phải đúng
                    ct.SoLuong = Convert.ToInt32(row.Cells["SoLuongNhap"].Value); // Sửa lại tên cột cho đúng với Design của bạn
                    ct.GiaNhap = Convert.ToDecimal(row.Cells["GiaNhap"].Value);

                    listCT.Add(ct);
                }
            }

            // 3. Gọi BLL để lưu
            PhieuNhap_BUS bllPN = new PhieuNhap_BUS();
            if (bllPN.LuuPhieuNhap(pn, listCT))
            {
                MessageBox.Show("Lưu phiếu nhập thành công! Trạng thái đang là Chờ Duyệt.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // Có thể gọi hàm làm mới Form ở đây (Reset DataGridView, Textbox...)
            }
            else
            {
                MessageBox.Show("Lỗi khi lưu phiếu! Vui lòng kiểm tra lại thông tin.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgv_dsNhap_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // 1. Kiểm tra nếu người dùng nhấn vào tiêu đề cột (RowIndex < 0) thì bỏ qua
            if (e.RowIndex < 0) return;

            // 2. Hỏi xác nhận trước khi xóa (Tùy chọn, giúp tránh việc xóa nhầm)
            DialogResult dr = MessageBox.Show("Bạn có muốn xóa sản phẩm này khỏi danh sách nhập không?",
                                              "Xác nhận xóa",
                                              MessageBoxButtons.YesNo,
                                              MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                try
                {
                    // 3. Xóa dòng tại vị trí vừa nhấp đúp
                    // Lưu ý: dgv_dsNhap của bạn đang nạp thủ công bằng Rows.Add nên xóa trực tiếp như thế này
                    dgv_dsNhap.Rows.RemoveAt(e.RowIndex);

                    // 4. CẬP NHẬT LẠI TỔNG TIỀN
                    // Vì sau khi xóa, tổng tiền trên Label sẽ bị sai nếu không tính lại
                    TinhTongTien();

                    MessageBox.Show("Đã xóa sản phẩm khỏi danh sách.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể xóa dòng này: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}