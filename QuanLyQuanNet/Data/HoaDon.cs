using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyQuanNet.Data
{
    public class HoaDon
    {
        public int ID { get; set; }
        public DateTime NgayLap { get; set; }
        public int TongTien { get; set; }

        public int KhachHangID { get; set; }
        public virtual KhachHang KhachHang { get; set; }
    }
}
