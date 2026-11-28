using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_QLSTMN
{
    public class CTHD_DAL : DBConnect
    {
        public bool LuuChiTiet(string maHD, string maSP, int sl, decimal gia)
        {
            string sql = "INSERT INTO CHITIETHOADON(MaHD, MaSP, SoLuong, DonGia) VALUES(@mahd, @masp, @sl, @gia)";
            SqlParameter[] sqlParams = {
                new SqlParameter("@mahd", maHD),
                new SqlParameter("@masp", maSP),
                new SqlParameter("@sl", sl),
                new SqlParameter("@gia", gia)
            };
            return ExecuteNonQuery(sql, sqlParams) > 0;
        }
    }
}