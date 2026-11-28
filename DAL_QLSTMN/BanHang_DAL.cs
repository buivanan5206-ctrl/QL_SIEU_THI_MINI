using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_QLSTMN
{
    public class BanHang_DAL : DBConnect
    {

        public DataTable LayDanhSachMatHang()
        {
           
                string sql = "SELECT MaSP, TenSP, DonViTinh, GiaBan, SoLuongTon, MaLoai FROM SanPham";
                SqlDataAdapter da = new SqlDataAdapter(sql, _conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        
        public DataTable LayDanhSachLoai()
        {
            string sql = "SELECT MaLoai, TenLoai FROM LoaiSanPham";
            SqlDataAdapter da = new SqlDataAdapter(sql, _conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
        // Trong file BanHang_DAL.cs
        public DataTable LocMatHangTheoLoai(string maLoai)
        {
           
                // Sử dụng Parameter (@maLoai) để chống tấn công SQL Injection
                string sql = "SELECT*FROM SanPham WHERE MaLoai = @ml";
                SqlDataAdapter da = new SqlDataAdapter(sql, _conn);
                da.SelectCommand.Parameters.AddWithValue("@ml", maLoai);

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            
        }
    }
}
