using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAO_QLSTMN;
using DTO_QLSTMN;

namespace DAL_QLSTMN
{
    public class PhieuNhap_DAL
    {
        // Dùng chung chuỗi kết nối từ DBConnect
        string strConn = DBConnect.ConnectionString;

        // =========================================================================================
        // 1. HÀM CŨ CỦA BẠN: DÙNG CHO FORM "NHẬP HÀNG" (LƯU PHIẾU MỚI) (Giữ nguyên)
        // =========================================================================================
        public bool ThemPhieuNhapVaChiTiet(PhieuNhap_DTO pn, List<ChiTietPhieuNhap_DTO> listCT)
        {
            using (SqlConnection conn = new SqlConnection(strConn))
            {
                conn.Open();
                // Bắt đầu Transaction vì lưu ở 2 bảng
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // 1. Lưu vào bảng PhieuNhap (Phiếu cha)
                    string sqlPN = "INSERT INTO PhieuNhap (MaPN, MaNV, MaNCC, TongTien) VALUES (@MaPN, @MaNV, @MaNCC, @TongTien)";
                    SqlCommand cmdPN = new SqlCommand(sqlPN, conn, transaction);
                    cmdPN.Parameters.AddWithValue("@MaPN", pn.MaPN);
                    cmdPN.Parameters.AddWithValue("@MaNV", pn.MaNV);
                    cmdPN.Parameters.AddWithValue("@MaNCC", pn.MaNCC);
                    cmdPN.Parameters.AddWithValue("@TongTien", pn.TongTien);
                    cmdPN.ExecuteNonQuery();

                    // 2. Lưu danh sách vào bảng ChiTietPhieuNhap (Phiếu con)
                    string sqlCT = "INSERT INTO ChiTietPhieuNhap (MaPN, MaSP, SoLuong, GiaNhap) VALUES (@MaPN, @MaSP, @SoLuong, @GiaNhap)";
                    foreach (var ct in listCT)
                    {
                        SqlCommand cmdCT = new SqlCommand(sqlCT, conn, transaction);
                        cmdCT.Parameters.AddWithValue("@MaPN", ct.MaPN);
                        cmdCT.Parameters.AddWithValue("@MaSP", ct.MaSP);
                        cmdCT.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
                        cmdCT.Parameters.AddWithValue("@GiaNhap", ct.GiaNhap);
                        cmdCT.ExecuteNonQuery();
                    }

                    // Nếu mọi thứ OK -> Lưu thật vào Database
                    transaction.Commit();
                    return true;
                }
                catch (Exception)
                {
                    // Nếu có bất kỳ lỗi gì -> Hủy toàn bộ thao tác thêm
                    transaction.Rollback();
                    return false;
                }
            }
        }

        // =========================================================================================
        // 2. MODIFIED CỰC LỚN: HÀM LOAD DANH SÁCH PHIẾU LÊN BẢNG 1 (HỖ TRỢ LỌC dynamic)
        // Hỗ trợ lọc theo: Trạng thái + Từ Ngày + Đến Ngày
        // Dùng cho Admin load mặc định & khi thay đổi bất kỳ bộ lọc nào: Status, FromDate, ToDate.
        // =========================================================================================
        public DataTable GetPhieuNhapFiltered(string status, DateTime fromDate, DateTime toDate)
        {
            using (SqlConnection conn = new SqlConnection(strConn)) // Dùng strConn chuẩn của bạn
            {
                try
                {
                    conn.Open();

                    // 1. Khởi tạo câu SQL JOIN Master (lấy thông tin chung)
                    string sqlMaster = "SELECT pn.MaPN, pn.NgayNhap, nv.HoTen AS TenNV, ncc.TenNCC, pn.TongTien, pn.TrangThai " +
                                      "FROM PhieuNhap pn " +
                                      "JOIN NhanVien nv ON pn.MaNV = nv.MaNV " +
                                      "JOIN NhaCungCap ncc ON pn.MaNCC = ncc.MaNCC " +
                                      "WHERE 1=1 "; // Mẹo WHERE 1=1 để dễ nối thêm các điều kiện AND dynamic

                    // 2. [CỐT LÕI]: Xây dựng điều kiện WHERE dynamic

                    // Lọc theo Trạng thái (Chỉ lọc nếu KHÔNG PHẢI là "Tất cả")
                    if (status != "Tất cả")
                    {
                        sqlMaster += " AND pn.TrangThai = @Status ";
                    }

                    // Lọc theo Khoảng thời gian: Chắc chắn là sẽ có điều kiện này
                    // [Mẹo QUAN TRỌNG]: Tầng UI sẽ xử lý để fromDate là 00:00:00 và toDate là 23:59:59
                    sqlMaster += " AND pn.NgayNhap >= @FromDate AND pn.NgayNhap <= @ToDate ";

                    // Sắp xếp theo ngày mới nhất lên đầu
                    sqlMaster += " ORDER BY pn.NgayNhap DESC";

                    SqlCommand cmd = new SqlCommand(sqlMaster, conn);

                    // 3. Add các tham số cho câu lệnh dynamic

                    // Chỉ add tham số status khi NOT "Tất cả"
                    if (status != "Tất cả")
                    {
                        cmd.Parameters.AddWithValue("@Status", status);
                    }

                    // Add tham số date chắc chắn
                    cmd.Parameters.AddWithValue("@FromDate", fromDate);
                    cmd.Parameters.AddWithValue("@ToDate", toDate);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dtPN = new DataTable();
                    da.Fill(dtPN);
                    return dtPN;
                }
                catch (Exception) { return null; }
            }
        }

        // =========================================================================================
        // [CŨ] Sửa lại hàm này để tương thích với GUI cũ, nó sẽ gọi hàm dynamic mới
        // Tuy nhiên, GUI mới (Admin) sẽ không dùng hàm này nữa mà gọi hàm Filtered ở trên.
        // Mình giữ lại để đảm bảo Project không bị lỗi compile ở các form khác.
        // =========================================================================================
        public DataTable GetPhieuNhapByStatus(string status)
        {
            // Trả về dữ liệu từ năm 2000 đến hôm nay (coi như là load tất cả thời gian)
            return GetPhieuNhapFiltered(status, new DateTime(2000, 1, 1), DateTime.Today.AddDays(1));
        }

        // =========================================================================================
        // 3. HÀM DÙNG CHO ADMIN: LOAD CHI TIẾT SẢN PHẨM CỦA 1 PHIẾU LÊN BẢNG 2 KHI CLICK DÒNG (Giữ nguyên)
        // =========================================================================================
        public DataTable GetChiTietById(string maPN)
        {
            using (SqlConnection conn = new SqlConnection(strConn))
            {
                try
                {
                    conn.Open();
                    // JOIN với bảng SanPham để lấy Tên SP và Đơn Vị Tính hiển thị lên lưới chi tiết
                    string sqlDetail = "SELECT ctpn.MaSP, sp.TenSP, sp.DonViTinh, ctpn.SoLuong, ctpn.GiaNhap " +
                                      "FROM ChiTietPhieuNhap ctpn " +
                                      "JOIN SanPham sp ON ctpn.MaSP = sp.MaSP " +
                                      "WHERE ctpn.MaPN = @MaPN";

                    SqlCommand cmd = new SqlCommand(sqlDetail, conn);
                    cmd.Parameters.AddWithValue("@MaPN", maPN);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dtCT = new DataTable();
                    da.Fill(dtCT);
                    return dtCT;
                }
                catch (Exception) { return null; }
            }
        }

        // =========================================================================================
        // 4. HÀM CỐT LÕI ADMIN: DUYỆT PHIẾU (CỘNG TỒN KHO + ĐỔI TRẠNG THÁI) (Giữ nguyên)
        // =========================================================================================
        public bool DuyetPhieuKho(string maPN)
        {
            using (SqlConnection conn = new SqlConnection(strConn))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // Bước 1: Cập nhật Kho (Cộng số lượng và gán Giá Nhập mới) trực tiếp bằng SQL JOIN
                    // Cách này bỏ được vòng lặp foreach cũ, code chạy nhanh hơn và chính xác hơn
                    string sqlUpdStock = @"
                        UPDATE sp
                        SET 
                            sp.SoLuongTon = ISNULL(sp.SoLuongTon, 0) + ct.SoLuong,
                            sp.GiaNhap = ct.GiaNhap
                        FROM SanPham sp
                        INNER JOIN ChiTietPhieuNhap ct ON sp.MaSP = ct.MaSP
                        WHERE ct.MaPN = @MaPN";

                    SqlCommand cmdUpdStock = new SqlCommand(sqlUpdStock, conn, transaction);
                    cmdUpdStock.Parameters.AddWithValue("@MaPN", maPN);
                    cmdUpdStock.ExecuteNonQuery();

                    // Bước 2: Cập nhật Trạng thái phiếu cha thành "Đã duyệt"
                    string sqlUpdStatus = "UPDATE PhieuNhap SET TrangThai = N'Đã duyệt' WHERE MaPN = @MaPN";
                    SqlCommand cmdUpdStatus = new SqlCommand(sqlUpdStatus, conn, transaction);
                    cmdUpdStatus.Parameters.AddWithValue("@MaPN", maPN);
                    int rowsPN = cmdUpdStatus.ExecuteNonQuery();

                    if (rowsPN == 0) throw new Exception("Không tìm thấy phiếu để duyệt.");

                    // Nếu thành công tất cả thao tác -> Commit lưu thay đổi vĩnh viễn
                    transaction.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    // Có lỗi -> Rollback hủy bỏ toàn bộ, ném mã lỗi ra ngoài GUI
                    transaction.Rollback();
                    throw new Exception("Lỗi DAL khi duyệt phiếu (Cộng kho và Cập nhật giá): " + ex.Message);
                }
            }
        }

        // =========================================================================================
        // 5. HÀM BỔ SUNG ADMIN: HỦY PHIẾU (Chỉ đổi status cha, KHÔNG cộng kho) (Giữ nguyên)
        // =========================================================================================
        public bool HuyPhieuNhap(string maPN)
        {
            using (SqlConnection conn = new SqlConnection(strConn))
            {
                try
                {
                    conn.Open();
                    // Câu lệnh SQL chỉ cập nhật trạng thái cha thành 'Từ chối'
                    // Thêm điều kiện TrangThai = N'Chờ duyệt' để đảm bảo an toàn nghiệp vụ
                    string sqlHuy = "UPDATE PhieuNhap SET TrangThai = N'Từ chối' WHERE MaPN = @MaPN AND TrangThai = N'Chờ duyệt'";

                    SqlCommand cmd = new SqlCommand(sqlHuy, conn);
                    cmd.Parameters.AddWithValue("@MaPN", maPN);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    // Nếu thành công cập nhật ít nhất 1 dòng cha
                    return rowsAffected > 0;
                }
                catch (Exception ex)
                {
                    // Ném lỗi ra cho BUS bắt
                    throw new Exception("Lỗi DAL khi hủy phiếu: " + ex.Message);
                }
            }
        }
        public void CapNhatGiaBanSauKhiDuyet(string maPN)
        {
            // 1. Câu lệnh SQL giữ nguyên
            string sql = @"
        UPDATE SP
        SET SP.GiaBan = ROUND((CTPN.GiaNhap * 1.2) / 1000, 0) * 1000
        FROM SanPham SP
        INNER JOIN ChiTietPhieuNhap CTPN ON SP.MaSP = CTPN.MaSP
        WHERE CTPN.MaPN = @MaPN";

            SqlParameter[] paras = new SqlParameter[] {
        new SqlParameter("@MaPN", maPN)
    };

            // --- BẮT ĐẦU SỬA Ở ĐÂY ---
            // 2. Khởi tạo đối tượng DBConnect
            DBConnect db = new DBConnect();

            // 3. Gọi hàm thông qua đối tượng 'db' vừa tạo
            db.ExecuteNonQuery(sql, paras);
            // --- KẾT THÚC SỬA ---
        }

        // =========================================================================================
        // 6. HÀM NGUY HIỂM ADMIN: XÓA VĨNH VIỄN PHIẾU (Xóa Con trước Cha sau, dùng Transaction) (Giữ nguyên)
        // =========================================================================================
        public bool XoaVinhVienPhieuNhap(string maPN)
        {
            using (SqlConnection conn = new SqlConnection(strConn))
            {
                conn.Open();
                // Bắt đầu Transaction vì phải xóa vĩnh viễn ở 2 bảng (con và cha)
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // Bước 1: Kiểm tra lại trạng thái phiếu trước khi xóa cho an toàn
                    // Tuyệt đối không xóa phiếu 'Đã duyệt'
                    string sqlCheck = "SELECT TrangThai FROM PhieuNhap WHERE MaPN = @MaPN";
                    SqlCommand cmdCheck = new SqlCommand(sqlCheck, conn, transaction);
                    cmdCheck.Parameters.AddWithValue("@MaPN", maPN);
                    string status = cmdCheck.ExecuteScalar()?.ToString();

                    if (status == "Đã duyệt")
                    {
                        throw new Exception("Không thể xóa phiếu đã được duyệt! Chỉ có thể hủy hoặc lập phiếu trả hàng.");
                    }

                    // Bước 2: Xóa dữ liệu con ở bảng ChiTietPhieuNhap trước để tránh ràng buộc khóa ngoại
                    string sqlDeleteDetail = "DELETE FROM ChiTietPhieuNhap WHERE MaPN = @MaPN";
                    SqlCommand cmdDeleteDetail = new SqlCommand(sqlDeleteDetail, conn, transaction);
                    cmdDeleteDetail.Parameters.AddWithValue("@MaPN", maPN);
                    cmdDeleteDetail.ExecuteNonQuery();

                    // Bước 3: Xóa dữ liệu cha ở bảng PhieuNhap sau
                    string sqlDeleteMaster = "DELETE FROM PhieuNhap WHERE MaPN = @MaPN";
                    SqlCommand cmdDeleteMaster = new SqlCommand(sqlDeleteMaster, conn, transaction);
                    cmdDeleteMaster.Parameters.AddWithValue("@MaPN", maPN);
                    int rowsAffected = cmdDeleteMaster.ExecuteNonQuery();

                    // Nếu xóa thành công phiếu cha
                    if (rowsAffected > 0)
                    {
                        transaction.Commit(); // Lưu thay đổi vĩnh viễn
                        return true;
                    }
                    else
                    {
                        throw new Exception("Không tìm thấy phiếu để xóa vĩnh viễn.");
                    }
                }
                catch (Exception ex)
                {
                    // Có lỗi ở bất kỳ bước nào -> Hủy bỏ toàn bộ thao tác xóa vĩnh viễn
                    transaction.Rollback();
                    // Ném lỗi ra cho BUS bắt
                    throw new Exception("Lỗi DAL khi xóa phiếu vĩnh viễn: " + ex.Message);
                }
            }
        }
        public DateTime GetMinDatePhieuNhap()
        {
            // Sử dụng khối using và strConn giống như các hàm khác trong class của bạn
            using (SqlConnection conn = new SqlConnection(strConn))
            {
                try
                {
                    conn.Open();
                    string sql = "SELECT MIN(NgayNhap) FROM PhieuNhap";
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    object result = cmd.ExecuteScalar(); // Dùng ExecuteScalar cho nhanh vì chỉ lấy 1 giá trị

                    if (result != null && result != DBNull.Value)
                    {
                        return Convert.ToDateTime(result);
                    }
                }
                catch (Exception)
                {
                    // Nếu lỗi kết nối hoặc DB trống, trả về mặc định 7 ngày trước
                    return DateTime.Today.AddDays(-7);
                }
            }
            return DateTime.Today.AddDays(-7);
        }
    }
}