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
    public class NhanVien_DAL : DBConnect
    {
        public DataTable getNhanVien()
        {
                _conn.Open();
                string sql = "SELECT* FROM NhanVien";
                SqlDataAdapter danv = new SqlDataAdapter(sql, _conn);
                DataTable dtnv = new DataTable();
                danv.Fill(dtnv);
                _conn.Close();
                return dtnv;
            }
        
        public string ThemNhanVien(NhanVien_DTO nv)
        {
            {
                _conn.Open();
                SqlCommand cmd = new SqlCommand("sp_ThemNhanVien", _conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@HoTen", nv.HoTen);
                cmd.Parameters.AddWithValue("@NgaySinh", nv.NgaySinh);
                cmd.Parameters.AddWithValue("@GioiTinh", nv.GioiTinh);
                cmd.Parameters.AddWithValue("@SDT", nv.SDT);
                cmd.Parameters.AddWithValue("@NgayVaoLam", nv.NgayVaoLam);
                cmd.Parameters.AddWithValue("@Email", nv.Email);
                cmd.Parameters.AddWithValue("@MatKhau", nv.MatKhau);
                cmd.Parameters.AddWithValue("@ChucVu", nv.ChucVu);
                try
                {
                    string maNV = (string)cmd.ExecuteScalar();
                    return maNV;
                }
                catch (SqlException ex)
                {
                    throw new Exception("Lỗi thêm nhân viên: " + ex.Message);
                }
                finally
                {
                    _conn.Close();
                }
            }
        }
        public void XoaNhanVien(string maNV)
        {
            {
                _conn.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM NhanVien WHERE MaNV=@MaNV", _conn);
                cmd.Parameters.AddWithValue("@MaNV", maNV);
                cmd.ExecuteNonQuery();
                _conn.Close();
            }
        }
        public void SuaNhanVien(NhanVien_DTO nv)
        {
            {
                _conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "UPDATE NhanVien SET HoTen=@HoTen, NgaySinh=@NgaySinh, GioiTinh=@GioiTinh, " +
                    "SDT=@SDT, NgayVaoLam=@NgayVaoLam, Email=@Email, MatKhau=@MatKhau, ChucVu=@ChucVu " +
                    "WHERE MaNV=@MaNV", _conn);

                cmd.Parameters.AddWithValue("@MaNV", nv.MaNV);
                cmd.Parameters.AddWithValue("@HoTen", nv.HoTen);
                cmd.Parameters.AddWithValue("@NgaySinh", nv.NgaySinh);
                cmd.Parameters.AddWithValue("@GioiTinh", nv.GioiTinh);
                cmd.Parameters.AddWithValue("@SDT", nv.SDT);
                cmd.Parameters.AddWithValue("@NgayVaoLam", nv.NgayVaoLam);
                cmd.Parameters.AddWithValue("@Email", nv.Email);
                cmd.Parameters.AddWithValue("@MatKhau", nv.MatKhau);
                cmd.Parameters.AddWithValue("@ChucVu", nv.ChucVu);
                cmd.ExecuteNonQuery();
                _conn.Close();
            }
        }
        public DataTable TimKiemNhanVien(string tuKhoa)
        {
            DataTable dt = new DataTable();

            try
            {
                // Kiểm tra và mở kết nối an toàn
                if (_conn.State == ConnectionState.Closed)
                {
                    _conn.Open();
                }

                // Tìm kiếm theo Họ Tên hoặc Số điện thoại
                string sql = "SELECT * FROM NhanVien WHERE HoTen LIKE '%' + @tuKhoa + '%' OR SDT LIKE '%' + @tuKhoa + '%'";

                SqlCommand cmd = new SqlCommand(sql, _conn);
                cmd.Parameters.AddWithValue("@tuKhoa", tuKhoa);

                // Lấy dữ liệu
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                // Xử lý lỗi nếu cần
            }
            finally
            {
                // Luôn đảm bảo đóng kết nối
                if (_conn.State == ConnectionState.Open)
                {
                    _conn.Close();
                }
            }

            return dt;
        }
    }
}