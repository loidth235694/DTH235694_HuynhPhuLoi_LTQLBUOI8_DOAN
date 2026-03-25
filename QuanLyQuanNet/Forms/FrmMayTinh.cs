    using Microsoft.EntityFrameworkCore;
    using QuanLyQuanNet.Data;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
    using System.Drawing;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using System.Windows.Forms;
    namespace QuanLyQuanNet.Forms;
    using System.Drawing.Drawing2D;

public partial class FrmMayTinh : Form
{
    QLBHDbContext db = new QLBHDbContext();
    TaiKhoan _taiKhoanDangNhap;
    private Button currentHover = null;
    public FrmMayTinh(TaiKhoan tk)
    {
        InitializeComponent();
        _taiKhoanDangNhap = tk;
    }



    private void FrmMayTinh_Load(object sender, EventArgs e)
    {


        dgvMayTinh.CellClick += dgvMayTinh_CellClick;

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

        LoadKhuVuc();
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
        // Ví dụ: hiện tên người dùng
        lblWelcome.Text = "CHÀO MỪNG BẠN ĐÃ TRỞ LẠI " + _taiKhoanDangNhap.TenDangNhap;
        dateTimePicker1.Format = DateTimePickerFormat.Custom;
        dateTimePicker1.CustomFormat = "dd/MM/yyyy";
        // Nếu là nhân viên thì ẩn nút Tài khoản
        if (_taiKhoanDangNhap.VaiTro == "NhanVien") // hoặc == 0 tùy bạn lưu kiểu gì
        {
            btnTaiKhoan.Visible = false;
        }
        LoadMayTinh();
    }

    private void LoadMayTinh()
    {
        var data = db.MayTinh
            .Include(m => m.KhuVuc)
            .Select(m => new
            {
                m.ID,
                m.MaMay,
                m.TenMay,
                TenKhu = m.KhuVuc.TenKhuVuc,
                m.CPU,
                m.GPU,
                m.RAM,
                m.ManHinh,
                m.NgayLapDat,
                TrangThai =
                    m.TrangThai == TrangThaiMay.Trong ? "🟢 Trống" :
                    m.TrangThai == TrangThaiMay.DangSuDung ? "🔴 Đang dùng" :
                    m.TrangThai == TrangThaiMay.BaoTri ? "🟡 Bảo trì" :
                    "⚫ Hỏng"
            })
            .ToList();

        dgvMayTinh.DataSource = data;

        dgvMayTinh.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; dgvMayTinh.RowTemplate.Height = 35;

        // Format ngày
        if (dgvMayTinh.Columns["NgayLapDat"] != null)
        {
            dgvMayTinh.Columns["NgayLapDat"].DefaultCellStyle.Format = "dd/MM/yyyy";
        }

        // ID nhỏ lại cho đẹp
        if (dgvMayTinh.Columns["ID"] != null)
        {
            dgvMayTinh.Columns["ID"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        }
    }

    private void LoadKhuVuc()
    {
        cboKhuVuc.DataSource = db.KhuVuc.ToList();
        cboKhuVuc.DisplayMember = "TenKhuVuc";
        cboKhuVuc.ValueMember = "ID";
    }
    private void dgvMayTinh_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {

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
    private void btnDangXuat_Click(object sender, EventArgs e)
    {
        var result = MessageBox.Show(
        "Bạn có chắc muốn đăng xuất không?",
        "Xác nhận",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    );

        if (result == DialogResult.Yes)
        {
            // Mở lại form đăng nhập
            FrmDangNhap frm = new FrmDangNhap();
            frm.Show();

            // Đóng form hiện tại
            this.Close();
        }
    }

    private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
    {

    }

    private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {

    }

    private void frm_Paint(object sender, PaintEventArgs e)
    {

    }

    private void dgvMayTinh_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            DataGridViewRow row = dgvMayTinh.Rows[e.RowIndex];

            txtMaMay.Text = row.Cells["MaMay"].Value?.ToString();
            txtTenMay.Text = row.Cells["TenMay"].Value?.ToString();
            cboKhuVuc.Text = row.Cells["TenKhu"].Value?.ToString();
            cboTrangThai.Text = row.Cells["TrangThai"].Value?.ToString();

            cboCPU.Text = row.Cells["CPU"].Value?.ToString();
            cboGPU.Text = row.Cells["GPU"].Value?.ToString();
            cboRAM.Text = row.Cells["RAM"].Value?.ToString();
            cboManHinh.Text = row.Cells["ManHinh"].Value?.ToString();

            // ✅ THÊM PHẦN NÀY
            if (row.Cells["NgayLapDat"].Value != null)
            {
                dateTimePicker1.Value = Convert.ToDateTime(row.Cells["NgayLapDat"].Value);
            }
            else
            {
                dateTimePicker1.Value = DateTime.Now;
            }
        }
    }

    private void btnThem_Click(object sender, EventArgs e)
    {

        try
        {
            if (string.IsNullOrWhiteSpace(txtMaMay.Text) ||
                string.IsNullOrWhiteSpace(txtTenMay.Text))
            {
                MessageBox.Show("Nhập thiếu thông tin!");
                return;
            }

            if (cboKhuVuc.SelectedValue == null)
            {
                MessageBox.Show("Chọn khu vực!");
                return;
            }

            MayTinh may = new MayTinh()
            {
                MaMay = txtMaMay.Text,
                TenMay = txtTenMay.Text,
                KhuVucID = (int)cboKhuVuc.SelectedValue,
                TrangThai = TrangThaiMay.Trong,

                CPU = cboCPU.Text,
                GPU = cboGPU.Text,
                RAM = cboRAM.Text,
                ManHinh = cboManHinh.Text,

                NgayLapDat = dateTimePicker1.Value
            };

            db.MayTinh.Add(may);
            db.SaveChanges();

            LoadMayTinh();
            MessageBox.Show("Thêm thành công!");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi: " + ex.Message);
        }
    }
    private void ClearForm()
    {
        txtMaMay.Clear();
        txtTenMay.Clear();

        cboKhuVuc.SelectedIndex = -1;
        cboCPU.SelectedIndex = -1;
        cboGPU.SelectedIndex = -1;
        cboRAM.SelectedIndex = -1;
        cboManHinh.SelectedIndex = -1;

        dateTimePicker1.Value = DateTime.Now;

        
    }
}
