using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO_QLSTMN
{
    
        public class DangNhap_DTO
        {
            public static string MaNV { get; set; }
            public static string HoTen { get; set; }
            public static string ChucVu { get; set; }
        }
        public class NhanVien_DTO
        {
            public string MaNV { get; set; }
            public string HoTen { get; set; }
            public DateTime NgaySinh { get; set; }
            public string GioiTinh { get; set; }
            public string SDT { get; set; }
            public DateTime NgayVaoLam { get; set; }
            public string Email { get; set; }
            public string MatKhau { get; set; }
            public string ChucVu { get; set; }

            // Constructor không tham số
            public NhanVien_DTO() { }

            // Constructor đầy đủ tham số
            public NhanVien_DTO(string ma, string ten, DateTime ngaysinh, string gioitinh, string sdt, DateTime ngayvaolam, string email, string mk, string chucvu)
            {
                this.MaNV = ma;
                this.HoTen = ten;
                this.NgaySinh = ngaysinh;
                this.GioiTinh = gioitinh;
                this.SDT = sdt;
                this.NgayVaoLam = ngayvaolam;
                this.Email = email;
                this.MatKhau = mk;
                this.ChucVu = chucvu;
            }
        
   }
}
