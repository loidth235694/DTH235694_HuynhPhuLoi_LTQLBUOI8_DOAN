using QuanLyQuanNet.Data;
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
    public partial class FrmPhienChoi : Form
    {
        QLBHDbContext db = new QLBHDbContext();
        public FrmPhienChoi()
        {
            InitializeComponent();
            this.Load += FrmPhienChoi_Load;
        }

        // ================== LOAD FORM ==================
        private void FrmPhienChoi_Load(object sender, EventArgs e)
        {


            LoadMayTinh();
        }

        // ================== LOAD DANH SÁCH MÁY ==================
        private void LoadMayTinh()
        {
            flpMay.Controls.Clear(); // flpMay là FlowLayoutPanel

            var list = db.MayTinh.ToList();

            foreach (var m in list)
            {
                bool isUsing = db.PhienChoi
                    .Any(p => p.MayTinhID == m.ID && p.GioRa == null);

                Panel card = CreateMayCard(m.TenMay, isUsing);
                flpMay.Controls.Add(card);
            }
        }

        // ================== TẠO CARD ==================
        private Panel CreateMayCard(string tenMay, bool isUsing)
        {
            Panel card = new Panel();
            card.Width = 250;
            card.Height = 80;
            card.Margin = new Padding(10);
            card.BackColor = isUsing ? Color.FromArgb(60, 120, 200) : Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;

            // Tên máy
            Label lblTen = new Label();
            lblTen.Text = tenMay;
            lblTen.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblTen.Location = new Point(20, 10);
            lblTen.AutoSize = true;

            // Trạng thái
            Label lblStatus = new Label();
            lblStatus.Text = isUsing ? "● Đang dùng" : "● Trống";
            lblStatus.ForeColor = isUsing ? Color.LightGreen : Color.Red;
            lblStatus.Location = new Point(20, 40);
            lblStatus.AutoSize = true;

            // Hover effect
            card.MouseEnter += (s, e) =>
            {
                card.BackColor = Color.LightBlue;
            };

            card.MouseLeave += (s, e) =>
            {
                card.BackColor = isUsing ? Color.FromArgb(60, 120, 200) : Color.White;
            };

            // Click chọn máy
            card.Click += (s, e) =>
            {
                MessageBox.Show("Bạn chọn: " + tenMay);
            };

            card.Controls.Add(lblTen);
            card.Controls.Add(lblStatus);

            return card;
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {
            Control panel = (Control)sender;
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias; // Làm mượt nét vẽ

            // -- Các thông số để chỉnh sửa --
            int borderRadius = 10;            // Độ bo góc (CSS: border-radius)
            Color borderColor = Color.Gainsboro; // Màu viền mảnh
            int borderThickness = 1;          // Độ dày viền
            Color backgroundColor = Color.White; // Màu nền trắng
                                                 // ----------------------------

            // Tạo hình chữ nhật cho viền (thụt vào một chút để không bị mất nét)
            Rectangle rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);

            // Tạo Path để bo góc (đây là phần phức tạp nhất)
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            int d = borderRadius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.X + rect.Width - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.X + rect.Width - d, rect.Y + rect.Height - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Y + rect.Height - d, d, d, 90, 90);
            path.CloseFigure();

            // -- Bước Quan Trọng: Cắt nền để nó bo góc thực sự --
            panel.Region = new Region(path);

            // Vẽ nền trắng
            using (SolidBrush brush = new SolidBrush(backgroundColor))
            {
                g.FillPath(brush, path);
            }

            // Vẽ viền mảnh
            using (Pen pen = new Pen(borderColor, borderThickness))
            {
                g.DrawPath(pen, path);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            Control panel = (Control)sender;
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias; // Làm mượt nét vẽ

            // -- Các thông số để chỉnh sửa --
            int borderRadius = 10;            // Độ bo góc (CSS: border-radius)
            Color borderColor = Color.Gainsboro; // Màu viền mảnh
            int borderThickness = 1;          // Độ dày viền
            Color backgroundColor = Color.White; // Màu nền trắng
                                                 // ----------------------------

            // Tạo hình chữ nhật cho viền (thụt vào một chút để không bị mất nét)
            Rectangle rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);

            // Tạo Path để bo góc (đây là phần phức tạp nhất)
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            int d = borderRadius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.X + rect.Width - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.X + rect.Width - d, rect.Y + rect.Height - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Y + rect.Height - d, d, d, 90, 90);
            path.CloseFigure();

            // -- Bước Quan Trọng: Cắt nền để nó bo góc thực sự --
            panel.Region = new Region(path);

            // Vẽ nền trắng
            using (SolidBrush brush = new SolidBrush(backgroundColor))
            {
                g.FillPath(brush, path);
            }

            // Vẽ viền mảnh
            using (Pen pen = new Pen(borderColor, borderThickness))
            {
                g.DrawPath(pen, path);
            }
        }



        private void button6_Paint_1(object sender, PaintEventArgs e)
        {
            Button btn = (Button)sender;
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Thiết lập độ bo góc (Radius)
            int borderRadius = 15; // Tăng giảm số này để bo ít hay nhiều

            // Tạo vùng hình chữ nhật cho nút
            Rectangle rect = new Rectangle(0, 0, btn.Width, btn.Height);

            // Tạo đường dẫn hình học bo góc
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            int arcSize = borderRadius * 2;
            path.AddArc(rect.X, rect.Y, arcSize, arcSize, 180, 90);
            path.AddArc(rect.Right - arcSize, rect.Y, arcSize, arcSize, 270, 90);
            path.AddArc(rect.Right - arcSize, rect.Bottom - arcSize, arcSize, arcSize, 0, 90);
            path.AddArc(rect.X, rect.Bottom - arcSize, arcSize, arcSize, 90, 90);
            path.CloseFigure();

            // Áp dụng vùng bo góc cho nút
            btn.Region = new Region(path);

            // Vẽ nền (để đảm bảo màu sắc đồng nhất khi bo góc)
            using (SolidBrush brush = new SolidBrush(btn.BackColor))
            {
                g.FillPath(brush, path);
            }

            // Vẽ lại chữ trên nút (vì vùng Region có thể che mất chữ cũ)
            TextRenderer.DrawText(g, btn.Text, btn.Font, rect, btn.ForeColor,
                                  TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }


        private void button7_Paint(object sender, PaintEventArgs e)
        {
            Button btn = (Button)sender;
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Thiết lập độ bo góc (Radius)
            int borderRadius = 15; // Tăng giảm số này để bo ít hay nhiều

            // Tạo vùng hình chữ nhật cho nút
            Rectangle rect = new Rectangle(0, 0, btn.Width, btn.Height);

            // Tạo đường dẫn hình học bo góc
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            int arcSize = borderRadius * 2;
            path.AddArc(rect.X, rect.Y, arcSize, arcSize, 180, 90);
            path.AddArc(rect.Right - arcSize, rect.Y, arcSize, arcSize, 270, 90);
            path.AddArc(rect.Right - arcSize, rect.Bottom - arcSize, arcSize, arcSize, 0, 90);
            path.AddArc(rect.X, rect.Bottom - arcSize, arcSize, arcSize, 90, 90);
            path.CloseFigure();

            // Áp dụng vùng bo góc cho nút
            btn.Region = new Region(path);

            // Vẽ nền (để đảm bảo màu sắc đồng nhất khi bo góc)
            using (SolidBrush brush = new SolidBrush(btn.BackColor))
            {
                g.FillPath(brush, path);
            }

            // Vẽ lại chữ trên nút (vì vùng Region có thể che mất chữ cũ)
            TextRenderer.DrawText(g, btn.Text, btn.Font, rect, btn.ForeColor,
                                  TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private void FrmPhienChoi_Paint(object sender, PaintEventArgs e)
        {
            LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle,
        Color.FromArgb(75, 108, 183), // Màu bắt đầu
        Color.FromArgb(24, 40, 72),   // Màu kết thúc
        90F);                         // Góc gradient (90 độ là từ trên xuống)

            e.Graphics.FillRectangle(brush, this.ClientRectangle);
        }
    }
}
