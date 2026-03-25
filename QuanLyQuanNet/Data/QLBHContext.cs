using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
namespace QuanLyQuanNet.Data;

public class QLBHDbContext : DbContext
{
    public DbSet<HoaDon> HoaDon { get; set; }
    public DbSet<KhachHang> KhachHang { get; set; }
    public DbSet<KhuVuc> KhuVuc { get; set; }
    public DbSet<MayTinh> MayTinh { get; set; }
    public DbSet<PhienChoi> PhienChoi { get; set; }
    public DbSet<TaiKhoan> TaiKhoan { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            "Server=.;Database=QLQuanNet;Trusted_Connection=True;TrustServerCertificate=True"
        );
    }
}
