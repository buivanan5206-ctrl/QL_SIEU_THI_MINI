using DTO_QLSTMN;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_QLSTMN
{
    public class DangNhap_DAL : DBConnect
    {
        public DataTable KiemTraDangNhap(string user, string pass)
        {
            string sql = "SELECT MaNV, HoTen, ChucVu FROM NhanVien WHERE MaNV = @user AND MatKhau = @pass";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@user", SqlDbType.VarChar) { Value = user },
                new SqlParameter("@pass", SqlDbType.VarChar) { Value = pass }
            };
            return getDatatable(sql, parameters);
        }

        public int LayTrangThaiHienTai(string maNV)
        {
            string sql = "SELECT TrangThai FROM NhanVien WHERE MaNV = @maNV";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@maNV", SqlDbType.VarChar) { Value = maNV }
            };
            DataTable dt = getDatatable(sql, parameters);

            if (dt != null && dt.Rows.Count > 0 && dt.Rows[0]["TrangThai"] != DBNull.Value)
            {
                return Convert.ToInt32(dt.Rows[0]["TrangThai"]);
            }
            return 0;
        }

        public void CapNhatTrangThai(string maNV, int trangThai)
        {
            if (_conn.State == ConnectionState.Closed)
            {
                _conn.Open();
            }
            try
            {
                SqlCommand cmd = new SqlCommand("sp_CapNhatTrangThai", _conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaNV", maNV);
                cmd.Parameters.AddWithValue("@TrangThai", trangThai);
                cmd.ExecuteNonQuery();
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                {
                    _conn.Close();
                }
            }
        }
    }
}