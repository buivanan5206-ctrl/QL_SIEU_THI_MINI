using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO_QLSTMN
{
    public class LoaiSanPham_DTO
    {
        public string MaLoai { get; set; }
        public string TenLoai { get; set; }

        public LoaiSanPham_DTO() { }
        public LoaiSanPham_DTO(string ma, string ten)
        {
            this.MaLoai = ma;
            this.TenLoai = ten;
        }
    }
}
