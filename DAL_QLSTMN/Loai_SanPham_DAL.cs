using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAO_QLSTMN; // Bạn có thể bỏ dòng này nếu không cần thiết
using DTO_QLSTMN;

namespace DAL_QLSTMN
{
    public class Loai_SanPham_DAL
    {
        // Dùng chung chuỗi kết nối từ DBConnect
        private string connectionString = DBConnect.ConnectionString;

        // Lấy danh sách Loại SP
        public DataTable LayDanhSachLoaiSP()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM LoaiSanPham", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Thêm Loại SP (Sử dụng Stored Procedure đã có)
        public bool ThemLoaiSP(string tenLoai)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_ThemLoaiSanPham", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Thêm tham số truyền vào
                    cmd.Parameters.AddWithValue("@TenLoai", tenLoai);

                    // Chạy lệnh insert
                    cmd.ExecuteNonQuery();
                    return true; // Chạy xong không văng lỗi tức là thành công
                }
                catch (Exception)
                {
                    // Bỏ qua việc show MessageBox ở DAL, chỉ cần trả về false để Form nhận biết
                    return false;
                }
            }
        }

        // Sửa Loại SP
        public bool SuaLoaiSP(Loai_SanPham_DTO loaiSP)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "UPDATE LoaiSanPham SET TenLoai = @TenLoai WHERE MaLoai = @MaLoai";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaLoai", loaiSP.MaLoai);
                    cmd.Parameters.AddWithValue("@TenLoai", loaiSP.TenLoai);

                    return cmd.ExecuteNonQuery() > 0;
                }
                catch { return false; }
            }
        }

        // Xóa Loại SP
        public bool XoaLoaiSP(string maLoai)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "DELETE FROM LoaiSanPham WHERE MaLoai = @MaLoai";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaLoai", maLoai);

                    return cmd.ExecuteNonQuery() > 0;
                }
                catch { return false; } // Sẽ trả về false nếu loại SP này đã được dùng trong bảng SanPham (lỗi khóa ngoại)
            }
        }

        // TÌM KIẾM Loại SP (Hàm mới được thêm)
        public DataTable TimKiemLoaiSP(string tuKhoa)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                // Tìm kiếm theo Tên Loại hoặc Mã Loại chứa từ khóa
                string query = "SELECT * FROM LoaiSanPham WHERE TenLoai LIKE @TuKhoa OR MaLoai LIKE @TuKhoa";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@TuKhoa", "%" + tuKhoa + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}