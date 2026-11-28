using DAL_QLSTMN;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO_QLSTMN;
using DAO_QLSTMN; // Bạn có thể bỏ dòng này nếu không cần thiết

namespace BUS_QLSTMN
{
    public class Loai_SanPham_BUS
    {
        Loai_SanPham_DAL dal = new Loai_SanPham_DAL();

        public DataTable LayDanhSach()
        {
            return dal.LayDanhSachLoaiSP();
        }

        public bool Them(string tenLoai)
        {
            if (string.IsNullOrWhiteSpace(tenLoai)) return false;
            return dal.ThemLoaiSP(tenLoai);
        }

        public bool Sua(Loai_SanPham_DTO loaiSP)
        {
            if (string.IsNullOrWhiteSpace(loaiSP.MaLoai) || string.IsNullOrWhiteSpace(loaiSP.TenLoai))
                return false;
            return dal.SuaLoaiSP(loaiSP);
        }

        public bool Xoa(string maLoai)
        {
            if (string.IsNullOrWhiteSpace(maLoai)) return false;
            return dal.XoaLoaiSP(maLoai);
        }

        // TÌM KIẾM Loại SP (Hàm mới được thêm)
        public DataTable TimKiem(string tuKhoa)
        {
            return dal.TimKiemLoaiSP(tuKhoa);
        }
    }
}