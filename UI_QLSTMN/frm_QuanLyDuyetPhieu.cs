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
    public partial class frm_QuanLyDuyetPhieu : Form
    {
        // 1. Khởi tạo BUS giữ nguyên của bạn
        PhieuNhap_BUS bllPN = new PhieuNhap_BUS();

        // Biến toàn cục cực kỳ quan trọng để lưu mã phiếu Admin đang click chọn
        string maPNSelected = "";

        public frm_QuanLyDuyetPhieu()
        {
            InitializeComponent();
        }

        // =========================================================================================
        // LUỒNG 1: LOAD DỮ LIỆU BAN ĐẦU CHO ADMIN KHI MỞ FORM
        // =========================================================================================
        private void frm_QuanLyDuyetPhieu_Load(object sender, EventArgs e)
        {
            // 1. Cấu hình lưới trước
            ConfigureMasterGrid();
            ConfigureDetailGrid();

            // 2. Load Item cho ComboBox (chưa set SelectedIndex vội)
            cbb_TrangThai.Items.Clear();
            cbb_TrangThai.Items.AddRange(new string[] { "Tất cả", "Chờ duyệt", "Đã duyệt", "Từ chối" });

            // 3. Gán giá trị ngày tháng (Lúc này dtp_TuNgay_ValueChanged sẽ chạy ngầm nhưng Visible đang false)
            dtp_TuNgay.Value = bllPN.GetMinDatePhieuNhap();
            dtp_DenNgay.Value = DateTime.Today;

            // 4. CUỐI CÙNG mới chọn Index cho ComboBox
            // Bước này sẽ kích hoạt LoadDataMasterWithFilters() và đổ dữ liệu lên lưới 1 lần duy nhất
            cbb_TrangThai.SelectedIndex = 1;
        }

        // [HÀM CŨ CỦA BẠN]: Mình giữ lại nhưng đổi tên thành private vì giờ code load phụ thuộc ComboBox
        // Hàm này giờ không còn fix cứng load 'Chờ duyệt' nữa, mà phụ thuộc status truyền vào.
        private void LoadDataMasterByStatus(string status)
        {
            // Luôn xóa lưới Detail và reset mã phiếu chọn khi load lại Master
            dgv_ChiTietPhieuNhap.DataSource = null;
            maPNSelected = "";
            label8.Text = "Chi Tiết Phiếu chọn"; // Reset tiêu đề detail
            label10.Text = "0 VNĐ"; // Label hiển thị tổng tiền

            // [LÕI SỬA ĐỔI]: Gọi hàm BUS MỚI (`GetListReceiptsByFilter`) truyền status vào
            // Chứ không gọi fix cứng GetAllPhieuChoDuyet() như cũ nữa.
            DataTable dtPN = bllPN.GetListReceiptsByFilter(status);

            if (dtPN != null && dtPN.Rows.Count > 0)
            {
                dgv_dsPhieuNhap.DataSource = dtPN;
                // Tùy chọn tô màu Trạng Thái cho dễ nhìn (phòng Designer chưa tô màu)
                HighlightStatusRows(); // Gọi hàm tô màu mới thông minh hơn
            }
            else
            {
                dgv_dsPhieuNhap.DataSource = null; // Nếu không có phiếu nào theo bộ lọc
                //MessageBox.Show("Hiện không có phiếu nhập nào ở trạng thái " + status, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // =========================================================================================
        // [MỚI BỔ SUNG]: LUỒNG LỌC DỮ LIỆU - SỰ KIỆN COMBOBOX CHỌN TRẠNG THÁI
        // =========================================================================================
        // Bạn hãy vào designer, click đúp vào ComboBox cbb_TrangThai để tạo sự kiện này, sau đó dán code vào
        private void cbb_TrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDataMasterWithFilters();
        }

        // =========================================================================================
        // CẤU HÌNH LƯỚI VÀ TÔ MÀU (Giữ nguyên cấu hình lưới của bạn)
        // =========================================================================================
        private void ConfigureMasterGrid()
        {
            dgv_dsPhieuNhap.AutoGenerateColumns = false;
            // Đảm bảo tên Cột Design ("MaPN", "NgayNhap"...) khớp với tên DataPropertyName ("MaPN", "NgayNhap"...) trong SQL
            dgv_dsPhieuNhap.Columns["MaPN"].DataPropertyName = "MaPN";
            dgv_dsPhieuNhap.Columns["NgayNhap"].DataPropertyName = "NgayNhap";
            dgv_dsPhieuNhap.Columns["TenNCC"].DataPropertyName = "TenNCC";
            dgv_dsPhieuNhap.Columns["TenNV"].DataPropertyName = "TenNV";
            dgv_dsPhieuNhap.Columns["TongTien"].DataPropertyName = "TongTien";
            dgv_dsPhieuNhap.Columns["TrangThai"].DataPropertyName = "TrangThai";

            // [MỚI BỔ SUNG]: Định dạng cột Tổng Tiền ở bảng 1 cho đẹp luôn
            if (dgv_dsPhieuNhap.Columns.Contains("TongTien"))
            {
                dgv_dsPhieuNhap.Columns["TongTien"].DefaultCellStyle.Format = "N0"; // Định dạng số có dấu phân cách
                dgv_dsPhieuNhap.Columns["TongTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight; // Căn phải
            }
        }

        // =========================================================================================
        // [SỬA TẠI ĐÂY]: CẤU HÌNH LƯỚI CHI TIẾT - THÊM CỘT THÀNH TIỀN ĐẸP
        // =========================================================================================
        private void ConfigureDetailGrid()
        {
            dgv_ChiTietPhieuNhap.AutoGenerateColumns = false;
            // Mapping các cột cũ của bạn
            try { dgv_ChiTietPhieuNhap.Columns["MaSP"].DataPropertyName = "MaSP"; } catch { }
            try { dgv_ChiTietPhieuNhap.Columns["TenSP"].DataPropertyName = "TenSP"; } catch { }
            try { dgv_ChiTietPhieuNhap.Columns["DonViTinh"].DataPropertyName = "DonViTinh"; } catch { }
            try { dgv_ChiTietPhieuNhap.Columns["SoLuong"].DataPropertyName = "SoLuong"; } catch { }

            // Mapping và định dạng cột Giá Nhập cho đẹp luôn
            if (dgv_ChiTietPhieuNhap.Columns.Contains("GiaNhap"))
            {
                dgv_ChiTietPhieuNhap.Columns["GiaNhap"].DataPropertyName = "GiaNhap";
                dgv_ChiTietPhieuNhap.Columns["GiaNhap"].DefaultCellStyle.Format = "N0"; // Định dạng dấu phân cách
                dgv_ChiTietPhieuNhap.Columns["GiaNhap"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight; // Căn phải
            }

            // --- [CỐT LÕI YÊU CẦU]: TỰ ĐỘNG TẠO CỘT "THÀNH TIỀN" TRÊN LƯỚI NẾU CHƯA CÓ ---
            // Code này đảm bảo cho dù bạn chưa kéo cột trong Designer thì nó vẫn hiện ra đẹp
            string colThanhTienName = "ThanhTienGrid"; // Tên cột code
            if (!dgv_ChiTietPhieuNhap.Columns.Contains(colThanhTienName))
            {
                // Tạo một cột text box mới
                DataGridViewTextBoxColumn colThanhTien = new DataGridViewTextBoxColumn();
                colThanhTien.Name = colThanhTienName;            // Tên code
                colThanhTien.HeaderText = "Thành tiền";     // Tiêu đề hiển thị trên lưới

                // Cần map đúng với tên cột ta sẽ tính toán trong DataTable (ở Luồng 2 bên dưới)
                colThanhTien.DataPropertyName = "ThanhTienCalculated";

                // Căn lề phải cho cột tiền
                colThanhTien.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                // [QUAN TRỌNG NHẤT]: ĐỊNH DẠNG SỐ CÓ DẤU PHÂN CÁCH HÀNG NGHÌN (Chuẩn VN)
                // "N0" nghĩa là định dạng số, 0 số thập phân sau dấu phẩy.
                // Dấu phân cách (`,` hoặc `.`) phụ thuộc vào cài đặt Region của Windows bạn đang dùng.
                colThanhTien.DefaultCellStyle.Format = "N0";

                // Chỉnh độ rộng cột nếu cần
                colThanhTien.Width = 120;

                // Thêm cột vào cuối lưới
                dgv_ChiTietPhieuNhap.Columns.Add(colThanhTien);
            }
        }

        // =========================================================================================
        // [SỬA TẠI ĐÂY]: Cập nhật hàm Tô Màu trạng thái thông minh hơn (màu vàng Chờ, xanh Đã, xanh teal Hủy)
        // =========================================================================================
        private void HighlightStatusRows()
        {
            foreach (DataGridViewRow row in dgv_dsPhieuNhap.Rows)
            {
                if (row.Cells["TrangThai"].Value != null)
                {
                    string status = row.Cells["TrangThai"].Value.ToString();
                    switch (status)
                    {
                        case "Chờ duyệt":
                            row.Cells["TrangThai"].Style.BackColor = Color.Yellow;
                            break;
                        case "Đã duyệt":
                            row.Cells["TrangThai"].Style.BackColor = Color.Green; // Màu xanh lá cây nhạt cho phiếu Đã duyệt
                            break;
                        case "Từ chối":
                            // [CỐT LÕI]: Sửa màu đỏ coral cũ thành xanh teal nhạt để giống hình ví dụ
                            row.Cells["TrangThai"].Style.BackColor = Color.Red; // Màu xanh ngọc/teal nhạt cho phiếu Từ chối
                            break;
                        default:
                            break;
                    }
                }
            }
        }

        // =========================================================================================
        // [SỬA TẠI ĐÂY]: MASTER-DETAIL CLICK -> TÍNH TOÁN THÀNH TIỀN TRƯỚC KHI HIỂN THỊ
        // =========================================================================================
        private void dgv_dsPhieuNhap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // 1. [SỬA TẠI ĐÂY]: Bắt lỗi nếu click vào header (dòng tiêu đề) hoặc NewRow (dòng trống cuối cùng)
            if (e.RowIndex < 0 || dgv_dsPhieuNhap.Rows[e.RowIndex].IsNewRow) return;

            // 2. Lấy dòng dữ liệu từ lưới Master
            DataGridViewRow rowPN = dgv_dsPhieuNhap.Rows[e.RowIndex];

            // 3. Lấy dữ liệu phiếu
            maPNSelected = rowPN.Cells["MaPN"].Value.ToString();
            decimal tongTienValue = decimal.Parse(rowPN.Cells["TongTien"].Value.ToString());

            // 4. Hiển thị thông tin detail
            label8.Text = "Chi Tiết Phiếu " + maPNSelected;
            label9.Text = "Tổng Tiền Phiếu " + maPNSelected + ":";

            // Hiển thị tổng tiền dưới Details grid (Dùng hàmToString("N0") cũ của bạn)
            label10.Text = tongTienValue.ToString("N0") + " VNĐ";

            // 5. [LÕI SỬA ĐỔI]: Gọi BUS để load dữ liệu Detail
            DataTable dtDetail = bllPN.GetListDetailById(maPNSelected);
            if (dtDetail != null)
            {
                // --- [CỐT LÕI YÊU CẦU]: TÍNH TOÁN THÀNH TIỀN CHO TỪNG DÒNG ---
                // Code này sẽ thêm một cột dynamic vào DataTable để tự tính Số lượng * Giá nhập
                // Code giữ nguyên phong cách 3 lớp: Tầng UI tự tính toán hiển thị cho đẹp, không sửa DAL.

                // Chỉ thêm cột nếu chưa tồn tại (tránh lỗi khi click lại dòng cũ)
                if (!dtDetail.Columns.Contains("ThanhTienCalculated"))
                {
                    // Thêm một cột tên là "ThanhTienCalculated", kiểu dữ liệu decimal,
                    // với biểu thức tính toán là [SoLuong] nhân [GiaNhap]
                    dtDetail.Columns.Add("ThanhTienCalculated", typeof(decimal), "SoLuong * GiaNhap");
                }

                // Gán nguồn dữ liệu cho lưới (lúc này DataGridView ở Bước trên sẽ tự map theo DataPropertyName)
                dgv_ChiTietPhieuNhap.DataSource = dtDetail;
            }
            HighlightStatusRows();
        }

        // =========================================================================================
        // LUỒNG 3: ADMIN DUYỆT PHIẾU KHO (Sửa logic tải lại dữ liệu)
        // =========================================================================================
        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra Admin đã chọn phiếu
            if (string.IsNullOrEmpty(maPNSelected))
            {
                MessageBox.Show("Vui lòng click chọn một Phiếu Nhập từ danh sách phía trên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Hỏi xác nhận
            DialogResult confirm = MessageBox.Show("Bạn có CHẮC CHẮN muốn duyệt Phiếu Nhập " + maPNSelected + " không?\nSố lượng sản phẩm sẽ được cộng vào tồn kho vĩnh viễn.", "Xác nhận Duyệt", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

            if (confirm == DialogResult.Cancel) return; // Thoát nếu hủy

            try
            {
                // 3. Gọi BUS thực hiện Duyệt (Giao dịch thật: Cộng kho + Đổi trạng thái)
                if (bllPN.ApproveReceipt(maPNSelected))
                {
                    MessageBox.Show("Duyệt phiếu nhập " + maPNSelected + " thành công!\nSố lượng tồn kho sản phẩm đã được cập nhật.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 4. [LÕI SỬA ĐỔI]: Tải lại Master Grid nhưng giữ nguyên bộ lọc hiện tại
                    string currentFilter = cbb_TrangThai.SelectedItem.ToString();
                    LoadDataMasterByStatus(currentFilter);
                    dgv_ChiTietPhieuNhap.DataSource = null;
                }
                else
                {
                    MessageBox.Show("Duyệt phiếu thất bại! Vui lòng kiểm tra lại nghiệp vụ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Duyệt phiếu thất bại! Lỗi nghiệp vụ (cộng kho): " + ex.Message, "Lỗi Nghiệp Vụ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =========================================================================================
        // LUỒNG 4: ADMIN HỦY PHIẾU (TỪ CHỐI) (Sửa logic tải lại dữ liệu)
        // =========================================================================================
        private void button2_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra chọn phiếu
            if (string.IsNullOrEmpty(maPNSelected))
            {
                MessageBox.Show("Vui lòng click chọn một Phiếu Nhập vần hủy từ danh sách phía trên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Hỏi xác nhận
            DialogResult confirm = MessageBox.Show("Bạn có CHẮC CHẮN muốn TỪ CHỐI phiếu nhập " + maPNSelected + " không?", "Xác nhận Hủy", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

            if (confirm == DialogResult.Cancel) return;

            try
            {
                // 3. Gọi BUS thực hiện hủy (chỉ đổi status)
                if (bllPN.RejectReceipt(maPNSelected))
                {
                    MessageBox.Show("Đã từ chối phiếu nhập " + maPNSelected + " thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 4. [LÕI SỬA ĐỔI]: Tải lại master nhưng giữ nguyên bộ lọc
                    string currentFilter = cbb_TrangThai.SelectedItem.ToString();
                    LoadDataMasterByStatus(currentFilter);
                }
                else
                {
                    MessageBox.Show("Hủy phiếu thất bại! Vui lòng kiểm tra lại nghiệp vụ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi hủy phiếu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =========================================================================================
        // LUỒNG 5: ADMIN XÓA PHIẾU VĨNH VIỄN (Sửa logic tải lại dữ liệu)
        // =========================================================================================
        private void button4_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra chọn phiếu
            if (string.IsNullOrEmpty(maPNSelected))
            {
                MessageBox.Show("Vui lòng click chọn một Phiếu Nhập vần xóa từ danh sách phía trên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Cảnh báo vĩnh viễn và hỏi xác nhận
            DialogResult confirm = MessageBox.Show(
                "CẢNH BÁO NGUY HIỂM!\n\nBạn có chắc chắn muốn XÓA VĨNH VIỄN phiếu nhập " + maPNSelected + " và tất cả chi tiết của nó không?\n\nThao tác này KHÔNG THỂ khôi phục lại dữ liệu!",
                "Xác nhận Xóa Vĩnh Viễn",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Error,
                MessageBoxDefaultButton.Button2 // Mặc định chọn nút 'No' cho an toàn
            );

            if (confirm == DialogResult.No) return; // Thoát nếu chọn No

            try
            {
                // 3. Gọi BUS thực hiện xóa
                if (bllPN.DeleteReceiptPermanently(maPNSelected))
                {
                    MessageBox.Show("Đã xóa vĩnh viễn phiếu nhập " + maPNSelected + " thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 4. [LÕI SỬA ĐỔI]: Tải lại master nhưng giữ nguyên bộ lọc
                    string currentFilter = cbb_TrangThai.SelectedItem.ToString();
                    LoadDataMasterByStatus(currentFilter);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xóa phiếu thất bại! " + ex.Message, "Lỗi Nghiệp Vụ", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        // =========================================================================================
        // [MỚI BỔ SUNG]: LUỒNG TÌM KIẾM - SỰ KIỆN TEXTBOX TÌM MÃ PHIẾU THAY ĐỔI
        // =========================================================================================
        // Bạn tạo sự kiện này trong designer cho TextBox txt_TimPhieu, sau đó dán code vào nhé
        private void txt_TimPhieu_TextChanged(object sender, EventArgs e)
        {
            // 1. Lấy nội dung Admin gõ, Trim() xóa khoảng trắng thừa
            string keyword = txt_TimPhieu.Text.Trim();

            // 2. Lấy nguồn dữ liệu (DataTable) đang bind trên lưới Master
            DataTable dtSource = dgv_dsPhieuNhap.DataSource as DataTable;

            // 3. Bắt lỗi phòng hờ: Nếu lưới chưa có dữ liệu thì không lọc
            if (dtSource == null) return;

            // --- LUỒNG XỬ LÝ LỌC MASTER ---
            DataView dv = dtSource.DefaultView;

            // 4. [LÕI TÌM KIẾM]: Viết biểu thức lọc
            if (string.IsNullOrEmpty(keyword))
            {
                // Nếu textbox trống -> Hiển thị lại "Tất cả" phiếu trong nguồn
                dv.RowFilter = "";
            }
            else
            {
                // Nếu có từ khóa -> Lọc cột "MaPN"
                string escapedKeyword = keyword.Replace("'", "''");
                dv.RowFilter = $"MaPN LIKE '%{escapedKeyword}%'";
            }

            // --- [CỐT LÕI YÊU CẦU]: GỌI LẠI HÀM TÔ MÀU TRẠNG THÁI ---
            // Vì sau khi lọc, số lượng dòng trên lưới thay đổi, ta cần hệ thống tô màu lại cho đúng.
            // visual Studio không tự tô màu khi DataView thay đổi, nên ta gọi hàm này thủ công ở đây.
            HighlightStatusRows();

            // --- CẬP NHẬT UI SAU KHI LỌC ---
            // 5. Xóa dữ liệu detail khi lọc master thay đổi
            dgv_ChiTietPhieuNhap.DataSource = null;
            maPNSelected = "";
            label10.Text = "0 VNĐ"; // Label hiển thị tổng tiền detail
        }

        private void dtp_TuNgay_ValueChanged(object sender, EventArgs e)
        {
            LoadDataMasterWithFilters();
        }

        // =========================================================================================
        // [QUAN TRỌNG]: LUỒNG LỌC Dynamic - THU THẬP TẤT CẢ BỘ LỌC ĐỂ LOAD DỮ LIỆU
        // =========================================================================================
        private void LoadDataMasterWithFilters()
        {
            // 1. [SỬA]: Bắt lỗi phòng hờ: Nếu GUI chưa mở xong thì không load
            // Vì khi set SelectedIndex ở Load, các control ngày tháng có thể chưa render xong.
            if (this.Visible == false) return; // Chỉ load khi form đã mở lên

            // 2. Thu thập dữ liệu từ tất cả các bộ lọc
            string selectedStatus = cbb_TrangThai.SelectedItem?.ToString() ?? "Tất cả";
            DateTime tuNgay = dtp_TuNgay.Value;
            DateTime denNgay = dtp_DenNgay.Value;

            // [Mẹo QUAN TRỌNG]: Xử lý time để lọc trọn vẹn cả ngày
            // fromDate lấy 00:00:00:000 của ngày được chọn
            tuNgay = tuNgay.Date;
            // toDate lấy 23:59:59:999 của ngày được chọn (cách chuẩn nhất là lấy 0h ngày hôm sau rồi dùng `<`)
            denNgay = denNgay.Date.AddDays(1); // Trỏ đến 0h sáng ngày hôm sau

            // --- CẬP NHẬT UI TRƯỚC KHI LOAD ---
            // Luôn xóa lưới Detail và reset mã phiếu chọn khi load lại Master
            dgv_ChiTietPhieuNhap.DataSource = null;
            maPNSelected = "";
            label10.Text = "0 VNĐ"; // Label hiển thị tổng tiền

            // 3. [QUAN TRỌNG NHẤT]: Gọi hàm BUS dynamic (hàm số 8 ta vừa bổ sung)
            DataTable dtPN = bllPN.GetListReceiptsWithDynamicFilters(selectedStatus, tuNgay, denNgay);

            if (dtPN != null && dtPN.Rows.Count > 0)
            {
                dgv_dsPhieuNhap.DataSource = dtPN;

                // =========================================================================================
                // [CỐT LÕI YÊU CẦU]: BỎ CHÚ THÍCH DÒNG NÀY ĐỂ MÀU SẮC HIỆN RA
                // Visual Studio không tự tô màu khi bind dữ liệu, nên ta gọi hàm này thủ công ở đây.
                // =========================================================================================
                HighlightStatusRows(); // Gọi hàm tô màu mới thông minh hơn
            }
            else
            {
                dgv_dsPhieuNhap.DataSource = null; // Nếu không có phiếu nào theo bộ lọc
            }
        }

        private void dtp_DenNgay_ValueChanged(object sender, EventArgs e)
        {
            LoadDataMasterWithFilters();
        }

        private void dgv_dsPhieuNhap_Sorted(object sender, EventArgs e)
        {
            LoadDataMasterWithFilters();
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}