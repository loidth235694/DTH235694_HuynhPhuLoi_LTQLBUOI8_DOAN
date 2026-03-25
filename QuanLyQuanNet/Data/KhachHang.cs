using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyQuanNet.Data
{
    public class KhachHang
    {
        public int ID { get; set; }
        public string TenKhachHang { get; set; }
        public string SoDienThoai { get; set; }

        public virtual ICollection<PhienChoi> PhienChoi { get; set; } = new List<PhienChoi>();
    }
}
