using DAL_QLSTMN;
using DAO_QLSTMN;
using DTO_QLSTMN;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace BUS_QLSTMN
{
    public class SanPham_BUS
    {
        SanPham_DAL spDAL = new SanPham_DAL();

        public DataTable getSanPham()
        {
            return spDAL.getSanPham();
        }
        public DataTable getSPTon()
        {
            return spDAL.getSPTon();
        }
        public DataTable getLoaiSanPham()
        {
            return spDAL.getLoaiSanPham();
        }

        public DataTable getSanPhamNCC(string mancc)
        {
            return spDAL.getSanPhamNCC(mancc);
        }
        public bool ThemSanPham(SanPham_DTO sp)
        {
            // Ở đây bạn có thể thêm kiểm tra nghiệp vụ nếu muốn
            // Ví dụ: Kiểm tra Mã SP đã tồn tại chưa, giá có < 0 không...
            return spDAL.ThemSanPham(sp);
        }
        public bool XoaSanPham(string maSP)
        {
            return spDAL.XoaSanPham(maSP);
        }
        public bool SuaSanPham(SanPham_DTO sp)
        {
            return spDAL.SuaSanPham(sp);
        }
        public static bool CapNhatTonKho(string maSP, int soLuongBan)
        {
            return SanPham_DAL.UpdateSoLuong(maSP, soLuongBan);
        }
        public string LayMaMoi()
        {
            return spDAL.LayMaPhieuNhapMoi();
        }
        public DataTable TimKiemSanPhamTheoMaVaLoai(string tuKhoa, string maLoai, string maNCC)
    => spDAL.TimKiemSanPhamTheoMaVaLoai(tuKhoa, maLoai, maNCC);
    }

}