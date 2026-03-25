using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyQuanNet.Data;


namespace QuanLyQuanNet.Forms
{
    public partial class FrmDangNhap : Form
    {
        QLBHDbContext db = new QLBHDbContext();
        public FrmDangNhap()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string user = txtTenDangNhap.Text.Trim();
            string pass = txtMatKhau.Text.Trim();

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!");
                return;
            }

            var tk = db.TaiKhoan
                       .FirstOrDefault(x => x.TenDangNhap == user && x.MatKhau == pass);

            if (tk == null)
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!");
                return;
            }

            // Đăng nhập thành công
            

            // Mở form chính
            FrmMayTinh frm = new FrmMayTinh(tk); // truyền tài khoản vào nếu cần
            frm.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
