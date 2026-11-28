using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DAO_QLSTMN.HoaDonThanhToan_DTO;
using DAO_QLSTMN;

namespace BUS_QLSTMN
{
    public class HoaDonThanhToan_Bus
    {
        private static List<HoaDonThanhToan_DTO> _tempList = new List<HoaDonThanhToan_DTO>();

        public static void SetHoaDonThanhToan_DTOs(List<HoaDonThanhToan_DTO> HoaDonThanhToan_DTOs)
        {
            _tempList = HoaDonThanhToan_DTOs;
        }

        public static List<HoaDonThanhToan_DTO> GetHoaDonThanhToan_DTOs()
        {
            return _tempList;
        }
    }
}
