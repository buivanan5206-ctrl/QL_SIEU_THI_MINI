using DAL_QLSTMN;
using DTO_QLSTMN;
using System.Data;

namespace BUS_QLSTMN
{
    public class DangNhap_BUS
    {
        DangNhap_DAL dal = new DangNhap_DAL();

        public int ThucHienDangNhap(string user, string pass)
        {
            DataTable dt = dal.KiemTraDangNhap(user, pass);

            if (dt != null && dt.Rows.Count > 0)
            {
                string maNV = dt.Rows[0]["MaNV"].ToString();

                // 1. Kiểm tra xem tài khoản có đang Online không
                int trangThaiHienTai = dal.LayTrangThaiHienTai(maNV);
                if (trangThaiHienTai == 1)
                {
                    return 2; // Đang online ở máy khác
                }

                // 2. Nếu OK, gán thông tin vào DTO
                DangNhap_DTO.MaNV = maNV;
                DangNhap_DTO.HoTen = dt.Rows[0]["HoTen"].ToString();
                DangNhap_DTO.ChucVu = dt.Rows[0]["ChucVu"].ToString();

                // 3. Cập nhật trạng thái lên Online (1)
                dal.CapNhatTrangThai(maNV, 1);

                return 1; // Thành công
            }
            return 0; // Sai thông tin
        }

        public void ThucHienDangXuat()
        {
            if (!string.IsNullOrEmpty(DangNhap_DTO.MaNV))
            {
                // Cập nhật trạng thái về Offline (0)
                dal.CapNhatTrangThai(DangNhap_DTO.MaNV, 0);

                // Xóa phiên đăng nhập
                DangNhap_DTO.MaNV = null;
                DangNhap_DTO.HoTen = null;
                DangNhap_DTO.ChucVu = null;
            }
        }
    }
}