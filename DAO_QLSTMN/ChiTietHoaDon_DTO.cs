using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO_QLSTMN
{
    public class ChiTietHoaDon_DTO
    {
        public string MaHD { get; set; }
        public string MaSP { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }

        public ChiTietHoaDon_DTO() { }
        public ChiTietHoaDon_DTO(string maHD, string maSP, int sl, decimal gia)
        {
            this.MaHD = maHD;
            this.MaSP = maSP;
            this.SoLuong = sl;
            this.DonGia = gia;
        }
    }
}
