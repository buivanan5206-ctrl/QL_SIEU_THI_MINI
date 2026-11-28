using DAO_QLSTMN;
using DTO_QLSTMN;
using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL_QLSTMN
{
    public class KhachHang_DAL : DBConnect
    {
        public DataTable getKhachHang()
        {
            try
            {
                if (_conn.State == ConnectionState.Closed) _conn.Open();
                string sql = "SELECT * FROM KhachHang";
                SqlDataAdapter dakh = new SqlDataAdapter(sql, _conn);
                DataTable dtkh = new DataTable();
                dakh.Fill(dtkh);
                return dtkh;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi tại DAL (Get): " + ex.Message);
            }
            finally { _conn.Close(); }
        }

        public bool insertKhachHang(KhachHang_DTO kh)
        {
            try
            {
                if (_conn.State == ConnectionState.Closed) _conn.Open();
                SqlCommand cmd = new SqlCommand("sp_InsertKhachHang", _conn);
                cmd.CommandType = CommandType.StoredProcedure;

                // Chỉ cần truyền 2 tham số này, còn lại SQL tự lo
                cmd.Parameters.AddWithValue("@TenKH", kh.TenKH);
                cmd.Parameters.AddWithValue("@SDT", kh.SDT);

                return cmd.ExecuteNonQuery() > 0;
            }
            catch { return false; }
            finally { _conn.Close(); }
        }

        public bool updateKhachHang(KhachHang_DTO kh)
        {
            try
            {
                if (_conn.State == ConnectionState.Closed) _conn.Open();
                string sql = "UPDATE KhachHang SET TenKH=@ten, SDT=@sdt  WHERE MaKH=@ma";
                SqlCommand cmd = new SqlCommand(sql, _conn);
                cmd.Parameters.AddWithValue("@ma", kh.MaKH);
                cmd.Parameters.AddWithValue("@ten", kh.TenKH);
                cmd.Parameters.AddWithValue("@sdt", kh.SDT);
             
                return cmd.ExecuteNonQuery() > 0;
            }
            catch { return false; }
            finally { _conn.Close(); }
        }

        public bool deleteKhachHang(string ma)
        {
            try
            {
                if (_conn.State == ConnectionState.Closed) _conn.Open();
                string sql = "DELETE FROM KhachHang WHERE MaKH=@ma";
                SqlCommand cmd = new SqlCommand(sql, _conn);
                cmd.Parameters.AddWithValue("@ma", ma);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch { return false; }
            finally { _conn.Close(); }
        }
        public int countkhachhang()
        {
            try
            {
                if (_conn.State == ConnectionState.Closed) _conn.Open();
                string sql = "select count(*) from KhachHang ";
                SqlCommand cmd = new SqlCommand(sql, _conn);
                return (int)cmd.ExecuteScalar();
            }
            catch { return 0; }
            finally { _conn.Close(); }
        }
        public string LayMaKHTheoSDT(string sdt)
        {
            try
            {
                if (_conn.State == ConnectionState.Closed) _conn.Open();
                string sql = "SELECT MaKH FROM KhachHang WHERE SDT = @sdt";
                SqlCommand cmd = new SqlCommand(sql, _conn);
                cmd.Parameters.AddWithValue("@sdt", sdt);

                object result = cmd.ExecuteScalar(); // Lấy duy nhất cột MaKH
                return result != null ? result.ToString() : null;
            }
            catch { return null; }
            finally { _conn.Close(); }
        }

        // Hàm gọi Store Procedure sp_InsertKhachHang bạn đã viết trong SQL
        public string TuDongTaoKhachHangMoi(string ten, string sdt)
        {
            SqlCommand cmd = new SqlCommand("sp_InsertKhachHang", _conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TenKH", ten);
            cmd.Parameters.AddWithValue("@SDT", sdt);

            if (_conn.State != ConnectionState.Open) _conn.Open();

            // Thực thi và lấy MaKH_Moi trả về từ Procedure
            object result = cmd.ExecuteScalar();
            return result != null ? result.ToString() : "";
        }

        public DataTable TimKiemKhachHangTheoSDT(string sdt)
        {
            DataTable dt = new DataTable();

            try
            {
                // Dùng luôn biến _conn đã có sẵn trong class của bạn!
                if (_conn.State == ConnectionState.Closed)
                {
                    _conn.Open();
                }

                // Câu lệnh SQL tìm kiếm chứa chuỗi (gõ số nào tìm số đó)
                string sql = "SELECT * FROM KhachHang WHERE SDT LIKE '%' + @sdt + '%'";

                SqlCommand cmd = new SqlCommand(sql, _conn);
                cmd.Parameters.AddWithValue("@sdt", sdt);

                // Đổ dữ liệu vào DataTable
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                // Bỏ trống để đó
            }
            finally
            {
                // Đóng kết nối sau khi lấy dữ liệu xong
                if (_conn.State == ConnectionState.Open)
                {
                    _conn.Close();
                }
            }

            return dt;
        }
        public bool CapNhatDiemVaHang(string maKH, int diemCong)
        {
            try
            {
                if (_conn.State == ConnectionState.Closed) _conn.Open();

                // Cập nhật điểm và tự động tính lại hạng dựa trên tổng điểm mới
                string sql = @"
            UPDATE KhachHang 
            SET diem = ISNULL(diem, 0) + @DiemCong 
            WHERE RTRIM(MaKH) = RTRIM(@MaKH);

            UPDATE KhachHang
            SET hangkh = CASE 
                WHEN diem >= 5000 THEN N'Vàng'
                WHEN diem >= 1000 THEN N'Bạc'
                ELSE N'Đồng'
            END
            WHERE RTRIM(MaKH) = RTRIM(@MaKH);";

                SqlCommand cmd = new SqlCommand(sql, _conn);
                cmd.Parameters.Add("@MaKH", SqlDbType.Char, 10).Value = maKH.Trim();
                cmd.Parameters.Add("@DiemCong", SqlDbType.Int).Value = diemCong;

                return cmd.ExecuteNonQuery() > 0;
            }
            catch { return false; }
            finally { _conn.Close(); }
        
        }
        public string LayHangKhachHang(string maKH)
        {
            string hang = "Đồng"; // Mặc định nếu không tìm thấy
            try
            {
                if (_conn.State == ConnectionState.Closed) _conn.Open();
                string sql = "SELECT hangkh FROM KhachHang WHERE MaKH = @MaKH";
                SqlCommand cmd = new SqlCommand(sql, _conn);
                cmd.Parameters.AddWithValue("@MaKH", maKH);

                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    hang = result.ToString();
                }
            }
            catch { /* Xử lý lỗi */ }
            finally { _conn.Close(); }
            return hang;
        }
        public string LayTenKH(string maKH)
        {
            string tenKH = "Khách vãng lai"; // Mặc định nếu không tìm thấy
            try
            {
                if (_conn.State == ConnectionState.Closed) _conn.Open();
                string sql = "SELECT TenKH FROM KhachHang WHERE MaKH = @MaKH";
                SqlCommand cmd = new SqlCommand(sql, _conn);
                cmd.Parameters.AddWithValue("@MaKH", maKH);

                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    tenKH = result.ToString();
                }
            }
            catch (Exception ex)
            {
                // Bỏ trống hoặc ghi log lỗi nếu cần
            }
            finally
            {
                if (_conn.State == ConnectionState.Open) _conn.Close();
            }
            return tenKH;
        }
    }
}