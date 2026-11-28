using DTO_QLSTMN;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
namespace DAL_QLSTMN
{
    public class SanPham_DAL : DBConnect
    {
        public DataTable getSanPham()
        {
            try
            {
                _conn.Open();
                string sql = "SELECT MaSP, TenSP, DonViTinh, GiaBan, SoLuongTon, MaLoai FROM SanPham";
                SqlDataAdapter da = new SqlDataAdapter(sql, _conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
            
               catch (Exception ex)
            {
                // Thay vì hiện MessageBox ở đây, ta ném lỗi ra ngoài
                throw new Exception("Lỗi tại DAL: " + ex.Message);
            
            }
            finally
            {
                _conn.Close();
            }
        }
        public DataTable getLoaiSanPham()
        {
            try
            {
                _conn.Open();
                string sql = "SELECT * FROM LoaiSanPham";
                SqlDataAdapter da = new SqlDataAdapter(sql, _conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }

            catch (Exception ex)
            {
                // Thay vì hiện MessageBox ở đây, ta ném lỗi ra ngoài
                throw new Exception("Lỗi tại DAL: " + ex.Message);

            }
            finally
            {
                _conn.Close();
            }
        }
        public DataTable getSPTon()
        {
            try
            {
                _conn.Open();
                string sql = "SELECT MaSP, TenSP, DonViTinh, GiaNhap, GiaBan, SoLuongTon, CASE WHEN SoLuongTon = 0 THEN N'Hết hàng' WHEN SoLuongTon < 20 THEN N'Còn ít' WHEN SoLuongTon BETWEEN 20 AND 100 THEN N'Còn hàng' WHEN SoLuongTon > 100 THEN N'Dư tồn' ELSE N'Cảnh báo' END AS TrangThai FROM dbo.SanPham;";
                SqlDataAdapter da = new SqlDataAdapter(sql, _conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }

            catch (Exception ex)
            {
                // Thay vì hiện MessageBox ở đây, ta ném lỗi ra ngoài
                throw new Exception("Lỗi tại DAL: " + ex.Message);

            }
            finally
            {
                _conn.Close();
            }
        }
        public string LayMaPhieuNhapMoi()
        {
            // Gọi thủ tục vừa tạo trong SQL
            // Giả sử hàm getScalar trả về 1 object là kết quả đầu tiên của truy vấn
            object result = getScalar("EXEC sp_TuDongTaoMaPhieuNhap");
            return result != null ? result.ToString() : "PN001";
        }
        public DataTable getSanPhamNCC(string mancc)
        {
            try
            {
                _conn.Open();
                string sql = "SELECT MaSP, TenSP,DonViTinh, MaLoai FROM SanPham sp join NhaCungCap ncc on sp.MaNCC = ncc.MaNCC where sp.MaNCC = @MaNCC";
                SqlCommand cmd = new SqlCommand(sql, _conn);
                cmd.Parameters.AddWithValue("@MaNCC", mancc);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }

            catch (Exception ex)
            {
                // Thay vì hiện MessageBox ở đây, ta ném lỗi ra ngoài
                throw new Exception("Lỗi tại DAL: " + ex.Message);

            }
            finally
            {
                _conn.Close();
            }
        }
        // Hàm thêm sản phẩm mới
        public bool ThemSanPham(SanPham_DTO sp)
        {
            try
            {
                _conn.Open();

                SqlCommand cmd = new SqlCommand("sp_ThemSanPham", _conn);
                cmd.CommandType = CommandType.StoredProcedure;

                // Truyền tham số (Tên biến đã khớp 100% với SQL của bạn)
                cmd.Parameters.AddWithValue("@TenSP", sp.TenSP);
                cmd.Parameters.AddWithValue("@DonViTinh", sp.DonViTinh);
                cmd.Parameters.AddWithValue("@GiaBan", sp.GiaBan);
                cmd.Parameters.AddWithValue("@SoLuongTon", sp.SoLuongTon);
                cmd.Parameters.AddWithValue("@MaLoai", sp.MaLoai);
                cmd.Parameters.AddWithValue("@MaNCC", sp.MaNCC);

                // QUAN TRỌNG: Dùng ExecuteScalar thay vì ExecuteNonQuery
                // Lệnh này sẽ hứng giá trị @NewMaSP mà SQL SELECT ra ở cuối thủ tục
                object result = cmd.ExecuteScalar();

                // Nếu result khác null nghĩa là thủ tục đã chạy và trả về mã SP mới thành công
                if (result != null)
                {
                    // (Tuỳ chọn) Nếu bạn muốn lấy mã mới tạo ra để làm gì đó, có thể dùng: 
                    // string maSPMoiTao = result.ToString(); 
                    return true;
                }
            }
            catch (Exception ex)
            {
                // Hiển thị lỗi rõ ràng để dễ sửa (nếu có)
                throw new Exception("Lỗi khi thêm tại DAL: " + ex.Message);
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                {
                    _conn.Close();
                }
            }
            return false;
        }

        public class Database
        {
            private static string connectionString = DBConnect.ConnectionString;

            public static int ExecuteNonQuery(string query, SqlParameter[] parameters)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddRange(parameters);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static bool UpdateSoLuong(string maSP, int soLuongBan)
        {
            string query = "UPDATE SanPham SET SoLuongTon = SoLuongTon - @SoLuongBan WHERE MaSP = @MaSP";
            SqlParameter[] parameters = {
            new SqlParameter("@SoLuongBan", soLuongBan),
            new SqlParameter("@MaSP", maSP)
        };
            return Database.ExecuteNonQuery(query, parameters) > 0;
        }
        public bool XoaSanPham(string maSP)
        {
            try
            {
                _conn.Open();
                // Dùng Parameter để an toàn và chính xác
                string sql = "DELETE FROM SanPham WHERE MaSP = @MaSP";
                SqlCommand cmd = new SqlCommand(sql, _conn);
                cmd.Parameters.AddWithValue("@MaSP", maSP);

                int result = cmd.ExecuteNonQuery();
                return result > 0;
            }
            catch (Exception ex)
            {
                // Đừng chỉ return false, hãy quăng lỗi ra để biết tại sao xóa ko được
                // Ví dụ: Lỗi vi phạm khóa ngoại (sản phẩm đã có trong hóa đơn)
                throw new Exception("Không thể xóa sản phẩm này vì đã có dữ liệu liên quan trong hệ thống! " + ex.Message);
            }
            finally { _conn.Close(); }
        }
        public bool SuaSanPham(SanPham_DTO sp)
        {
            try
            {
                _conn.Open();

                // Câu lệnh UPDATE đã bỏ MaLoai và MaNCC
                string sql = string.Format(
                    "UPDATE SanPham SET TenSP = N'{0}', DonViTinh = N'{1}', GiaBan = {2} WHERE MaSP = '{3}'",
                    sp.TenSP, sp.DonViTinh, sp.GiaBan, sp.MaSP);

                SqlCommand cmd = new SqlCommand(sql, _conn);

                if (cmd.ExecuteNonQuery() > 0)
                    return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi sửa tại DAL: " + ex.Message);
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                {
                    _conn.Close();
                }
            }
            return false;
        }
        public DataTable TimKiemSanPhamTheoMaVaLoai(string tuKhoa, string maLoai, string maNCC)
        {
            DataTable dt = new DataTable();
            try
            {
                if (_conn.State == ConnectionState.Closed) _conn.Open();

                // Mặc định luôn tìm theo Mã SP hoặc Tên SP và thuộc Nhà cung cấp hiện tại
                string sql = "SELECT * FROM SanPham WHERE MaNCC = @maNCC AND (TenSP LIKE '%' + @tuKhoa + '%' OR MaSP LIKE '%' + @tuKhoa + '%')";

                // Nếu người dùng có chọn 1 Mã loại cụ thể (không để trống) thì nối thêm lệnh lọc theo loại
                if (!string.IsNullOrEmpty(maLoai))
                {
                    sql += " AND MaLoai = @maLoai";
                }

                SqlCommand cmd = new SqlCommand(sql, _conn);
                cmd.Parameters.AddWithValue("@maNCC", maNCC);
                cmd.Parameters.AddWithValue("@tuKhoa", tuKhoa);

                if (!string.IsNullOrEmpty(maLoai))
                {
                    cmd.Parameters.AddWithValue("@maLoai", maLoai);
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                // Có thể throw lỗi hoặc ghi log
            }
            finally
            {
                if (_conn.State == ConnectionState.Open) _conn.Close();
            }
            return dt;
        }
    }
}
