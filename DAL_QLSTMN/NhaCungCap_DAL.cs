using DTO_QLSTMN;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAO_QLSTMN;

namespace DAL_QLSTMN
{
    public class NhaCungCap_DAL:DBConnect
    {
        public DataTable getNCC()
        {
            try
            {
                _conn.Open();
                string sql = "SELECT * FROM NhaCungCap";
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
        public bool ThemNCC(NhaCungCap_DTO ncc )
        {
            try
            {
                if (_conn.State == ConnectionState.Closed)
                {
                    _conn.Open();
                }

                SqlCommand cmd = new SqlCommand("sp_ThemNhaCungCap", _conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@TenNCC", ncc.TenNCC.Trim());
                cmd.Parameters.AddWithValue("@DiaChi", ncc.DiaChiNCC.Trim());
                cmd.Parameters.AddWithValue("@SDT", ncc.SDTNCC.Trim());

                // --- ĐOẠN SỬA LẠI Ở ĐÂY ---
                // Dùng ExecuteScalar để hứng kết quả SELECT từ SQL trả về
                object result = cmd.ExecuteScalar();

                // Nếu result không null tức là SQL đã Insert thành công và trả về mã mới
                if (result != null)
                {
                    return true;
                }
                // ---------------------------
            }
            catch (Exception ex)
            {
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
        public bool SuaNCC(NhaCungCap_DTO ncc)
        {
            try
            {
                if (_conn.State == ConnectionState.Closed) _conn.Open();

                // Sử dụng Parameters (@TenNCC, @MaNCC...) thay vì string.Format
                string sql = "UPDATE NhaCungCap SET TenNCC = @TenNCC, DiaChi = @DiaChi, SDT = @SDT WHERE MaNCC = @MaNCC";

                SqlCommand cmd = new SqlCommand(sql, _conn);

                // Truyền giá trị vào Parameters
                cmd.Parameters.AddWithValue("@MaNCC", ncc.MaNCC);
                cmd.Parameters.AddWithValue("@TenNCC", ncc.TenNCC.Trim());
                cmd.Parameters.AddWithValue("@DiaChi", ncc.DiaChiNCC.Trim());
                cmd.Parameters.AddWithValue("@SDT", ncc.SDTNCC.Trim());

                // Nếu update thành công ít nhất 1 dòng
                if (cmd.ExecuteNonQuery() > 0)
                    return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi sửa tại DAL: " + ex.Message);
            }
            finally
            {
                if (_conn.State == ConnectionState.Open) _conn.Close();
            }
            return false;
        }
        public bool XoaNCC(string maNCC)
        {
            try
            {
                // Mở kết nối
                _conn.Open();
                // Câu lệnh SQL xóa theo Mã SP
                string sql = "DELETE FROM NhaCungCap WHERE MaNCC = '" + maNCC + "'";
                SqlCommand cmd = new SqlCommand(sql, _conn);

                if (cmd.ExecuteNonQuery() > 0) return true;
            }
            catch { return false; }
            finally { _conn.Close(); }

            return false;
        }
        public DataTable TimKiemNhaCungCap(string tuKhoa)
        {
            DataTable dt = new DataTable();

            try
            {
                // Kiểm tra và mở kết nối
                if (_conn.State == ConnectionState.Closed)
                {
                    _conn.Open();
                }

                // Câu lệnh SQL tìm kiếm chứa chuỗi trên cả Tên NCC hoặc Số điện thoại
                string sql = "SELECT * FROM NhaCungCap WHERE TenNCC LIKE '%' + @tuKhoa + '%' OR SDT LIKE '%' + @tuKhoa + '%'";

                SqlCommand cmd = new SqlCommand(sql, _conn);
                cmd.Parameters.AddWithValue("@tuKhoa", tuKhoa);

                // Đổ dữ liệu vào DataTable
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                // Có thể throw lỗi ra nếu cần: throw new Exception("Lỗi tìm kiếm DAL: " + ex.Message);
            }
            finally
            {
                // Luôn đóng kết nối
                if (_conn.State == ConnectionState.Open)
                {
                    _conn.Close();
                }
            }

            return dt;
        }
    }
}
