using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyQuanNet.Data
{

    public enum TrangThaiMay
    {
        Trong = 0,
        DangSuDung = 1,
        BaoTri = 2,
        Hong = 3
    }
    public class MayTinh
    {
        public int ID { get; set; }

        public string MaMay { get; set; }
        public string TenMay { get; set; }

        public TrangThaiMay TrangThai { get; set; }

        public decimal GiaGio { get; set; }

        public int KhuVucID { get; set; }
        public virtual KhuVuc KhuVuc { get; set; }

        // Cấu hình
        public string CPU { get; set; }
        public string GPU { get; set; }
        public string RAM { get; set; }
        public string ManHinh { get; set; }

        public DateTime? NgayLapDat { get; set; }

        

        public virtual ICollection<PhienChoi> PhienChoi { get; set; } = new List<PhienChoi>();
    }
}
