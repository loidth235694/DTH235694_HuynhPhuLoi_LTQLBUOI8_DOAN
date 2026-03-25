using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyQuanNet.Forms
{
    public partial class FrmKhuVuc : Form
    {
        private Button currentHover = null;
        public FrmKhuVuc()
        {
            InitializeComponent();
            this.Load += FrmKhuVuc_Load;
        }

        private void FrmKhuVuc_Load(object sender, EventArgs e)
        {


            StyleButton(btnMayTinh);
            StyleButton(btnKhuVuc);
            StyleButton(btnPhienChoi);
            StyleButton(btnKhachHang);
            StyleButton(btnHoaDon);
            StyleButton(btnTaiKhoan);

            AddHoverEffect(btnMayTinh);
            AddHoverEffect(btnKhuVuc);
            AddHoverEffect(btnPhienChoi);
            AddHoverEffect(btnKhachHang);
            AddHoverEffect(btnHoaDon);
            AddHoverEffect(btnTaiKhoan);

            SetRounded(btnMayTinh, 10);
            SetRounded(btnKhuVuc, 10);
            SetRounded(btnPhienChoi, 10);
            SetRounded(btnKhachHang, 10);
            SetRounded(btnHoaDon, 10);
            SetRounded(btnTaiKhoan, 10);

            string path1 = Path.Combine(Application.StartupPath, "Data/image/computer.png");
            btnMayTinh.Image = new Bitmap(Image.FromFile(path1), new Size(18, 18));

            string path2 = Path.Combine(Application.StartupPath, "Data/image/grid.png");
            btnKhuVuc.Image = new Bitmap(Image.FromFile(path2), new Size(18, 18));

            string path3 = Path.Combine(Application.StartupPath, "Data/image/play.png");
            btnPhienChoi.Image = new Bitmap(Image.FromFile(path3), new Size(18, 18));

            string path4 = Path.Combine(Application.StartupPath, "Data/image/user.png");
            btnKhachHang.Image = new Bitmap(Image.FromFile(path4), new Size(18, 18));

            string path5 = Path.Combine(Application.StartupPath, "Data/image/bill.png");
            btnHoaDon.Image = new Bitmap(Image.FromFile(path5), new Size(18, 18));

            string path6 = Path.Combine(Application.StartupPath, "Data/image/user.png");
            btnTaiKhoan.Image = new Bitmap(Image.FromFile(path5), new Size(18, 18));
        }

        private void StyleButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;

            btn.UseVisualStyleBackColor = false;

            // 🌑 Màu xám đen mặc định
            btn.BackColor = Color.FromArgb(16, 30, 55);
            btn.ForeColor = Color.White;

            btn.TabStop = false;

        }

        private void SetRounded(Button btn, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.StartFigure();
            path.AddArc(new Rectangle(0, 0, radius, radius), 180, 90);
            path.AddArc(new Rectangle(btn.Width - radius, 0, radius, radius), 270, 90);
            path.AddArc(new Rectangle(btn.Width - radius, btn.Height - radius, radius, radius), 0, 90);
            path.AddArc(new Rectangle(0, btn.Height - radius, radius, radius), 90, 90);
            path.CloseFigure();

            btn.Region = new Region(path);
        }

        private void AddHoverEffect(Button btn)
        {
            btn.MouseEnter += (s, e) =>
            {
                if (currentHover != null && currentHover != btn)
                {
                    // 🌑 Trả lại màu mặc định
                    currentHover.BackColor = Color.FromArgb(16, 30, 55);
                    SetRounded(currentHover, 10);
                }

                currentHover = btn;

                // 🔵 Hover chuyển xanh
                btn.BackColor = Color.FromArgb(27, 74, 156);

                SetRounded(btn, 10);
            };

            btn.MouseLeave += (s, e) =>
            {
                // 🌑 Trả về xám đen
                btn.BackColor = Color.FromArgb(16, 30, 55);
                SetRounded(btn, 10);

                if (currentHover == btn)
                    currentHover = null;
            };

        }

    }
}
