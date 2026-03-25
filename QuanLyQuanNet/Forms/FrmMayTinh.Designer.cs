namespace QuanLyQuanNet.Forms
{
    partial class FrmMayTinh
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            frm = new Panel();
            panelTop = new Panel();
            button1 = new Button();
            lblWelcome = new Label();
            btnDangXuat = new Button();
            panel2 = new Panel();
            panelMenu = new Panel();
            btnTaiKhoan = new Button();
            btnHoaDon = new Button();
            btnPhienChoi = new Button();
            label5 = new Label();
            btnKhachHang = new Button();
            btnKhuVuc = new Button();
            btnMayTinh = new Button();
            label13 = new Label();
            comboBox7 = new ComboBox();
            textBox3 = new TextBox();
            groupBox1 = new GroupBox();
            label4 = new Label();
            cboTrangThai = new ComboBox();
            groupBox2 = new GroupBox();
            label14 = new Label();
            button6 = new Button();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            dateTimePicker1 = new DateTimePicker();
            cboCPU = new ComboBox();
            cboGPU = new ComboBox();
            label11 = new Label();
            label6 = new Label();
            cboManHinh = new ComboBox();
            cboRAM = new ComboBox();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            cboKhuVuc = new ComboBox();
            txtTenMay = new TextBox();
            txtMaMay = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            label12 = new Label();
            dgvMayTinh = new DataGridView();
            frm.SuspendLayout();
            panelTop.SuspendLayout();
            panelMenu.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMayTinh).BeginInit();
            SuspendLayout();
            // 
            // frm
            // 
            frm.Controls.Add(panelTop);
            frm.Controls.Add(panelMenu);
            frm.Controls.Add(label13);
            frm.Controls.Add(comboBox7);
            frm.Controls.Add(textBox3);
            frm.Controls.Add(groupBox1);
            frm.Controls.Add(label12);
            frm.Controls.Add(dgvMayTinh);
            frm.Dock = DockStyle.Fill;
            frm.Location = new Point(0, 0);
            frm.Name = "frm";
            frm.Size = new Size(1259, 700);
            frm.TabIndex = 0;
            frm.Paint += frm_Paint;
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.White;
            panelTop.Controls.Add(button1);
            panelTop.Controls.Add(lblWelcome);
            panelTop.Controls.Add(btnDangXuat);
            panelTop.Controls.Add(panel2);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(130, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1129, 45);
            panelTop.TabIndex = 34;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(218, 218, 217);
            button1.FlatStyle = FlatStyle.Popup;
            button1.Location = new Point(944, 9);
            button1.Name = "button1";
            button1.Size = new Size(89, 31);
            button1.TabIndex = 16;
            button1.Text = "Đăng xuất";
            button1.UseVisualStyleBackColor = false;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = SystemColors.ActiveCaptionText;
            lblWelcome.Location = new Point(310, 9);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(342, 25);
            lblWelcome.TabIndex = 15;
            lblWelcome.Text = "CHÀO MỪNG BẠN ĐÃ TRỞ LẠI (TÊN)";
            // 
            // btnDangXuat
            // 
            btnDangXuat.Anchor = AnchorStyles.Right;
            btnDangXuat.BackColor = Color.FromArgb(218, 218, 217);
            btnDangXuat.FlatStyle = FlatStyle.Popup;
            btnDangXuat.Location = new Point(1999, -20);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(89, 31);
            btnDangXuat.TabIndex = 14;
            btnDangXuat.Text = "Đăng xuất";
            btnDangXuat.UseVisualStyleBackColor = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(255, 192, 192);
            panel2.Location = new Point(142, 51);
            panel2.Name = "panel2";
            panel2.Size = new Size(704, 68);
            panel2.TabIndex = 7;
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.FromArgb(16, 30, 55);
            panelMenu.Controls.Add(btnTaiKhoan);
            panelMenu.Controls.Add(btnHoaDon);
            panelMenu.Controls.Add(btnPhienChoi);
            panelMenu.Controls.Add(label5);
            panelMenu.Controls.Add(btnKhachHang);
            panelMenu.Controls.Add(btnKhuVuc);
            panelMenu.Controls.Add(btnMayTinh);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 0);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(130, 700);
            panelMenu.TabIndex = 33;
            // 
            // btnTaiKhoan
            // 
            btnTaiKhoan.BackColor = Color.Transparent;
            btnTaiKhoan.FlatStyle = FlatStyle.Popup;
            btnTaiKhoan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTaiKhoan.ForeColor = Color.Transparent;
            btnTaiKhoan.Location = new Point(12, 393);
            btnTaiKhoan.Name = "btnTaiKhoan";
            btnTaiKhoan.Size = new Size(107, 35);
            btnTaiKhoan.TabIndex = 13;
            btnTaiKhoan.Text = "Tài khoản";
            btnTaiKhoan.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnTaiKhoan.UseVisualStyleBackColor = false;
            // 
            // btnHoaDon
            // 
            btnHoaDon.BackColor = Color.Transparent;
            btnHoaDon.FlatStyle = FlatStyle.Popup;
            btnHoaDon.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHoaDon.ForeColor = Color.Transparent;
            btnHoaDon.Location = new Point(12, 335);
            btnHoaDon.Name = "btnHoaDon";
            btnHoaDon.Size = new Size(107, 35);
            btnHoaDon.TabIndex = 12;
            btnHoaDon.Text = "Hoá đơn";
            btnHoaDon.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnHoaDon.UseVisualStyleBackColor = false;
            // 
            // btnPhienChoi
            // 
            btnPhienChoi.BackColor = Color.Transparent;
            btnPhienChoi.FlatStyle = FlatStyle.Popup;
            btnPhienChoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPhienChoi.ForeColor = Color.Transparent;
            btnPhienChoi.Location = new Point(12, 225);
            btnPhienChoi.Name = "btnPhienChoi";
            btnPhienChoi.Size = new Size(107, 35);
            btnPhienChoi.TabIndex = 11;
            btnPhienChoi.Text = " Phiên chơi";
            btnPhienChoi.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnPhienChoi.UseVisualStyleBackColor = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(3, 10);
            label5.Name = "label5";
            label5.Size = new Size(170, 25);
            label5.TabIndex = 0;
            label5.Text = "CYBER MANAGER";
            // 
            // btnKhachHang
            // 
            btnKhachHang.BackColor = Color.Transparent;
            btnKhachHang.FlatStyle = FlatStyle.Popup;
            btnKhachHang.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnKhachHang.ForeColor = Color.Transparent;
            btnKhachHang.Location = new Point(12, 279);
            btnKhachHang.Name = "btnKhachHang";
            btnKhachHang.Size = new Size(107, 35);
            btnKhachHang.TabIndex = 10;
            btnKhachHang.Text = "Khách hàng";
            btnKhachHang.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnKhachHang.UseVisualStyleBackColor = false;
            // 
            // btnKhuVuc
            // 
            btnKhuVuc.BackColor = Color.Transparent;
            btnKhuVuc.FlatStyle = FlatStyle.Popup;
            btnKhuVuc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnKhuVuc.ForeColor = Color.Transparent;
            btnKhuVuc.Location = new Point(12, 173);
            btnKhuVuc.Name = "btnKhuVuc";
            btnKhuVuc.Size = new Size(107, 35);
            btnKhuVuc.TabIndex = 9;
            btnKhuVuc.Text = " Khu vực";
            btnKhuVuc.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnKhuVuc.UseVisualStyleBackColor = false;
            // 
            // btnMayTinh
            // 
            btnMayTinh.BackColor = Color.Transparent;
            btnMayTinh.FlatStyle = FlatStyle.Popup;
            btnMayTinh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnMayTinh.ForeColor = Color.Transparent;
            btnMayTinh.Location = new Point(12, 123);
            btnMayTinh.Name = "btnMayTinh";
            btnMayTinh.Size = new Size(107, 35);
            btnMayTinh.TabIndex = 8;
            btnMayTinh.Text = " Máy tính";
            btnMayTinh.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnMayTinh.UseVisualStyleBackColor = false;
            // 
            // label13
            // 
            label13.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.ForeColor = SystemColors.ActiveCaptionText;
            label13.Location = new Point(384, 647);
            label13.Name = "label13";
            label13.Size = new Size(69, 17);
            label13.TabIndex = 18;
            label13.Text = "Trạng thái:";
            // 
            // comboBox7
            // 
            comboBox7.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            comboBox7.FormattingEnabled = true;
            comboBox7.Location = new Point(459, 644);
            comboBox7.Name = "comboBox7";
            comboBox7.Size = new Size(153, 23);
            comboBox7.TabIndex = 17;
            // 
            // textBox3
            // 
            textBox3.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            textBox3.Location = new Point(211, 644);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(153, 23);
            textBox3.TabIndex = 18;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(cboTrangThai);
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Controls.Add(cboKhuVuc);
            groupBox1.Controls.Add(txtTenMay);
            groupBox1.Controls.Add(txtMaMay);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = SystemColors.MenuHighlight;
            groupBox1.Location = new Point(983, 54);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(276, 554);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin máy";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ActiveCaptionText;
            label4.Location = new Point(10, 160);
            label4.Name = "label4";
            label4.Size = new Size(69, 17);
            label4.TabIndex = 13;
            label4.Text = "Trạng thái:";
            // 
            // cboTrangThai
            // 
            cboTrangThai.FormattingEnabled = true;
            cboTrangThai.Location = new Point(85, 157);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(153, 25);
            cboTrangThai.TabIndex = 12;
            // 
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            groupBox2.Controls.Add(label14);
            groupBox2.Controls.Add(button6);
            groupBox2.Controls.Add(btnThem);
            groupBox2.Controls.Add(btnSua);
            groupBox2.Controls.Add(btnXoa);
            groupBox2.Controls.Add(dateTimePicker1);
            groupBox2.Controls.Add(cboCPU);
            groupBox2.Controls.Add(cboGPU);
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(cboManHinh);
            groupBox2.Controls.Add(cboRAM);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label9);
            groupBox2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.ForeColor = SystemColors.MenuHighlight;
            groupBox2.Location = new Point(0, 213);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(276, 650);
            groupBox2.TabIndex = 14;
            groupBox2.TabStop = false;
            groupBox2.Text = "Cấu hình chi tiết";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.ForeColor = SystemColors.MenuHighlight;
            label14.Location = new Point(6, 231);
            label14.Name = "label14";
            label14.Size = new Size(120, 17);
            label14.TabIndex = 33;
            label14.Text = "BẢNG ĐIỀU KHIỂN";
            // 
            // button6
            // 
            button6.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            button6.BackColor = Color.FromArgb(218, 218, 217);
            button6.FlatStyle = FlatStyle.Popup;
            button6.Location = new Point(141, 328);
            button6.Name = "button6";
            button6.Size = new Size(117, 44);
            button6.TabIndex = 37;
            button6.Text = "Làm mới";
            button6.UseVisualStyleBackColor = false;
            // 
            // btnThem
            // 
            btnThem.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnThem.BackColor = Color.FromArgb(218, 218, 217);
            btnThem.FlatStyle = FlatStyle.Popup;
            btnThem.ForeColor = SystemColors.MenuHighlight;
            btnThem.Location = new Point(19, 266);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(107, 43);
            btnThem.TabIndex = 34;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSua.BackColor = Color.FromArgb(218, 218, 217);
            btnSua.FlatStyle = FlatStyle.Popup;
            btnSua.Location = new Point(141, 266);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(117, 43);
            btnSua.TabIndex = 35;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            // 
            // btnXoa
            // 
            btnXoa.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnXoa.BackColor = Color.FromArgb(218, 218, 217);
            btnXoa.FlatStyle = FlatStyle.Popup;
            btnXoa.Location = new Point(19, 328);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(107, 44);
            btnXoa.TabIndex = 36;
            btnXoa.Text = "Xoá";
            btnXoa.UseVisualStyleBackColor = false;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(93, 185);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(143, 25);
            dateTimePicker1.TabIndex = 21;
            // 
            // cboCPU
            // 
            cboCPU.FormattingEnabled = true;
            cboCPU.Location = new Point(82, 33);
            cboCPU.Name = "cboCPU";
            cboCPU.Size = new Size(153, 25);
            cboCPU.TabIndex = 20;
            // 
            // cboGPU
            // 
            cboGPU.FormattingEnabled = true;
            cboGPU.Location = new Point(82, 68);
            cboGPU.Name = "cboGPU";
            cboGPU.Size = new Size(153, 25);
            cboGPU.TabIndex = 19;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.ForeColor = SystemColors.ActiveCaptionText;
            label11.Location = new Point(3, 191);
            label11.Name = "label11";
            label11.Size = new Size(84, 17);
            label11.TabIndex = 17;
            label11.Text = "Ngày lắp đặt";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ActiveCaptionText;
            label6.Location = new Point(6, 149);
            label6.Name = "label6";
            label6.Size = new Size(65, 17);
            label6.TabIndex = 13;
            label6.Text = "Màn hình:";
            // 
            // cboManHinh
            // 
            cboManHinh.FormattingEnabled = true;
            cboManHinh.Location = new Point(83, 146);
            cboManHinh.Name = "cboManHinh";
            cboManHinh.Size = new Size(153, 25);
            cboManHinh.TabIndex = 12;
            // 
            // cboRAM
            // 
            cboRAM.FormattingEnabled = true;
            cboRAM.Location = new Point(83, 105);
            cboRAM.Name = "cboRAM";
            cboRAM.Size = new Size(153, 25);
            cboRAM.TabIndex = 11;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.ActiveCaptionText;
            label7.Location = new Point(6, 108);
            label7.Name = "label7";
            label7.Size = new Size(39, 17);
            label7.TabIndex = 8;
            label7.Text = "RAM:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = SystemColors.ActiveCaptionText;
            label8.Location = new Point(6, 71);
            label8.Name = "label8";
            label8.Size = new Size(36, 17);
            label8.TabIndex = 7;
            label8.Text = "GPU:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = SystemColors.ActiveCaptionText;
            label9.Location = new Point(7, 35);
            label9.Name = "label9";
            label9.Size = new Size(35, 17);
            label9.TabIndex = 6;
            label9.Text = "CPU:";
            // 
            // cboKhuVuc
            // 
            cboKhuVuc.FormattingEnabled = true;
            cboKhuVuc.Location = new Point(84, 116);
            cboKhuVuc.Name = "cboKhuVuc";
            cboKhuVuc.Size = new Size(153, 25);
            cboKhuVuc.TabIndex = 11;
            // 
            // txtTenMay
            // 
            txtTenMay.Location = new Point(85, 74);
            txtTenMay.Name = "txtTenMay";
            txtTenMay.Size = new Size(153, 25);
            txtTenMay.TabIndex = 10;
            // 
            // txtMaMay
            // 
            txtMaMay.Location = new Point(85, 30);
            txtMaMay.Name = "txtMaMay";
            txtMaMay.Size = new Size(153, 25);
            txtMaMay.TabIndex = 9;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ActiveCaptionText;
            label3.Location = new Point(12, 119);
            label3.Name = "label3";
            label3.Size = new Size(57, 17);
            label3.TabIndex = 8;
            label3.Text = "Khu vực:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ActiveCaptionText;
            label2.Location = new Point(10, 77);
            label2.Name = "label2";
            label2.Size = new Size(59, 17);
            label2.TabIndex = 7;
            label2.Text = "Tên máy:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(10, 33);
            label1.Name = "label1";
            label1.Size = new Size(58, 17);
            label1.TabIndex = 6;
            label1.Text = "Mã máy:";
            // 
            // label12
            // 
            label12.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.ForeColor = SystemColors.ActiveCaptionText;
            label12.Location = new Point(136, 647);
            label12.Name = "label12";
            label12.Size = new Size(59, 17);
            label12.TabIndex = 17;
            label12.Text = "Tên máy:";
            // 
            // dgvMayTinh
            // 
            dgvMayTinh.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvMayTinh.BackgroundColor = SystemColors.ControlLight;
            dgvMayTinh.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMayTinh.Location = new Point(136, 54);
            dgvMayTinh.Name = "dgvMayTinh";
            dgvMayTinh.Size = new Size(841, 554);
            dgvMayTinh.TabIndex = 9;
            dgvMayTinh.CellClick += dgvMayTinh_CellClick;
            // 
            // FrmMayTinh
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1259, 700);
            Controls.Add(frm);
            Name = "FrmMayTinh";
            Text = "QuanLyMayTinh";
            WindowState = FormWindowState.Maximized;
            Load += FrmMayTinh_Load;
            frm.ResumeLayout(false);
            frm.PerformLayout();
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelMenu.ResumeLayout(false);
            panelMenu.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMayTinh).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel frm;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private DateTimePicker dateTimePicker1;
        private ComboBox cboCPU;
        private ComboBox cboGPU;
        private Label label11;
        private Label label6;
        private ComboBox cboManHinh;
        private ComboBox cboRAM;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label4;
        private ComboBox cboTrangThai;
        private ComboBox cboKhuVuc;
        private TextBox txtTenMay;
        private TextBox txtMaMay;
        private Label label3;
        private Label label2;
        private Label label1;
        private DataGridView dgvMayTinh;
        private Label label13;
        private ComboBox comboBox7;
        private TextBox textBox3;
        private Label label12;
        private Panel panelMenu;
        private Button btnTaiKhoan;
        private Button btnHoaDon;
        private Button btnPhienChoi;
        private Button btnKhachHang;
        private Button btnKhuVuc;
        private Button btnMayTinh;
        private Panel panelTop;
        private Label lblWelcome;
        private Button btnDangXuat;
        private Panel panel2;
        private Label label5;
        private Button button1;
        private Label label14;
        private Button button6;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
    }
}