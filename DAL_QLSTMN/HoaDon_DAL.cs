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
    public class HoaDon_DAL:DBConnect
    {
        public bool LuuHoaDon(string maHD, DateTime ngayLap, string maNV, string makh, decimal tongTien)
        {
            // Đảm bảo tên bảng và cột trùng khớp với SQL của bạn
            string sql = "INSERT INTO HoaDon(MaHD, NgayLap, MaNV, MaKH, TongTien ) VALUES(@mahd, @ngay, @manv, @makh, @tong)";

            SqlParameter[] sqlParams = {
        new SqlParameter("@mahd", SqlDbType.VarChar) { Value = maHD },
        new SqlParameter("@ngay", SqlDbType.DateTime) { Value = ngayLap },
        new SqlParameter("@manv", SqlDbType.NVarChar) { Value = maNV },
        new SqlParameter("@makh", SqlDbType.VarChar) { Value = makh },
        new SqlParameter("@tong", SqlDbType.Money) { Value = tongTien }
    };

            return ExecuteNonQuery(sql, sqlParams) > 0;
        }
    }
}
