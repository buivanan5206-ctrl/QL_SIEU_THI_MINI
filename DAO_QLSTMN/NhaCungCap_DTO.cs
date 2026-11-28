using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO_QLSTMN
{
    public class NhaCungCap_DTO
    {
        public string MaNCC { get; set; }
        public string TenNCC { get; set; }
        public string DiaChiNCC { get; set; }
        public string SDTNCC { get; set; }

        public NhaCungCap_DTO() { }
        public NhaCungCap_DTO(string ma, string ten,string diachi,string sdt)
        {
            this.MaNCC = ma;
            this.TenNCC = ten;
            this.DiaChiNCC = diachi;
            this.SDTNCC = sdt;
        }
    }
}
