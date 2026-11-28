using System;
using System.Collections.Generic;
using System.Data; // Thêm cái này
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_QLSTMN
{
    public class DBConnect
    {
        // Chuỗi kết nối dùng chung cho toàn bộ tầng DAL (mặc định trỏ về SQL Server local ".")
        public static readonly string ConnectionString = @"Data Source=.;Initial Catalog=QL_SieuThiMini;Integrated Security=True;TrustServerCertificate=True";
        public SqlConnection _conn = new SqlConnection(ConnectionString);

        // HÀM QUAN TRỌNG: Dùng để lấy dữ liệu đổ vào bảng (DataTable)
        public DataTable getDatatable(string sql, SqlParameter[] parameters = null)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(sql, _conn);
                if (parameters != null)
                {
                    da.SelectCommand.Parameters.AddRange(parameters);
                }
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                // Nếu lỗi thì có thể in ra để kiểm tra
                Console.WriteLine("Lỗi: " + ex.Message);
            }
            return dt;
        }
        public object getScalar(string sql)
        {
            object res = null;
            try
            {
                _conn.Open();
                SqlCommand cmd = new SqlCommand(sql, _conn);
                res = cmd.ExecuteScalar();
            }
            catch { /* Xử lý lỗi */ }
            finally { _conn.Close(); }
            return res;
        }

        // Hàm này dùng cho các câu lệnh Insert, Update, Delete (nếu cần sau này)
        public int ExecuteNonQuery(string sql, SqlParameter[] parameters = null)
        {
            int res = 0;
            SqlCommand cmd = new SqlCommand(sql, _conn);
            try
            {
                if (_conn.State == ConnectionState.Closed) _conn.Open();
                if (parameters != null)
                {
                    // Tránh lỗi parameters đã được sử dụng ở lệnh trước
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddRange(parameters);
                }
                res = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                // Ghi lại lỗi thực sự để bạn biết tại sao lưu thất bại
                throw new Exception("Lỗi Database: " + ex.Message);
            }
            finally
            {
                if (_conn.State == ConnectionState.Open) _conn.Close();
            }
            return res;
        }
    }
}