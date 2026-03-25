namespace QuanLyQuanNet.Forms
{
    partial class FrmHoaDon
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
            panelTop = new Panel();
            btnDangXuat = new Button();
            panel2 = new Panel();
            label5 = new Label();
            panelMenu = new Panel();
            btnTaiKhoan = new Button();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            groupBox1 = new GroupBox();
            textBox2 = new TextBox();
            comboBox2 = new ComboBox();
            textBox1 = new TextBox();
            comboBox3 = new ComboBox();
            label4 = new Label();
            comboBox1 = new ComboBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            dataGridView1 = new DataGridView();
            label6 = new Label();
            label7 = new Label();
            btnXoa = new Button();
            btnThem = new Button();
            btnSua = new Button();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            panelTop.SuspendLayout();
            panelMenu.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.FromArgb(46, 94, 170);
            panelTop.Controls.Add(btnDangXuat);
            panelTop.Controls.Add(panel2);
            panelTop.Controls.Add(label5);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(800, 45);
            panelTop.TabIndex = 2;
            // 
            // btnDangXuat
            // 
            btnDangXuat.BackColor = Color.FromArgb(218, 218, 217);
            btnDangXuat.FlatStyle = FlatStyle.Popup;
            btnDangXuat.Location = new Point(840, 8);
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
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ButtonHighlight;
            label5.Location = new Point(12, 9);
            label5.Name = "label5";
            label5.Size = new Size(170, 25);
            label5.TabIndex = 0;
            label5.Text = "CYBER MANAGER";
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.FromArgb(35, 69, 133);
            panelMenu.Controls.Add(btnTaiKhoan);
            panelMenu.Controls.Add(button5);
            panelMenu.Controls.Add(button4);
            panelMenu.Controls.Add(button3);
            panelMenu.Controls.Add(button2);
            panelMenu.Controls.Add(button1);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 45);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(130, 405);
            panelMenu.TabIndex = 9;
            // 
            // btnTaiKhoan
            // 
            btnTaiKhoan.BackColor = Color.FromArgb(31, 58, 110);
            btnTaiKhoan.FlatStyle = FlatStyle.Popup;
            btnTaiKhoan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTaiKhoan.ForeColor = Color.White;
            btnTaiKhoan.Location = new Point(12, 300);
            btnTaiKhoan.Name = "btnTaiKhoan";
            btnTaiKhoan.Size = new Size(107, 35);
            btnTaiKhoan.TabIndex = 13;
            btnTaiKhoan.Text = "Tài khoản";
            btnTaiKhoan.UseVisualStyleBackColor = false;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(31, 58, 110);
            button5.FlatStyle = FlatStyle.Popup;
            button5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button5.ForeColor = Color.White;
            button5.Location = new Point(12, 242);
            button5.Name = "button5";
            button5.Size = new Size(107, 35);
            button5.TabIndex = 12;
            button5.Text = "Hoá đơn";
            button5.UseVisualStyleBackColor = false;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(31, 58, 110);
            button4.FlatStyle = FlatStyle.Popup;
            button4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button4.ForeColor = Color.White;
            button4.Location = new Point(12, 132);
            button4.Name = "button4";
            button4.Size = new Size(107, 35);
            button4.TabIndex = 11;
            button4.Text = "Phiên chơi";
            button4.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(31, 58, 110);
            button3.FlatStyle = FlatStyle.Popup;
            button3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button3.ForeColor = Color.White;
            button3.Location = new Point(12, 186);
            button3.Name = "button3";
            button3.Size = new Size(107, 35);
            button3.TabIndex = 10;
            button3.Text = "Khách hàng";
            button3.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(31, 58, 110);
            button2.FlatStyle = FlatStyle.Popup;
            button2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button2.ForeColor = Color.White;
            button2.Location = new Point(12, 80);
            button2.Name = "button2";
            button2.Size = new Size(107, 35);
            button2.TabIndex = 9;
            button2.Text = "Khu vực";
            button2.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(31, 58, 110);
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(12, 25);
            button1.Name = "button1";
            button1.Size = new Size(107, 35);
            button1.TabIndex = 8;
            button1.Text = "Máy tính";
            button1.UseVisualStyleBackColor = false;
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(textBox2);
            groupBox1.Controls.Add(comboBox2);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(comboBox3);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(comboBox1);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = SystemColors.MenuHighlight;
            groupBox1.Location = new Point(130, 45);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(670, 121);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin máy";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(376, 27);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(107, 25);
            textBox2.TabIndex = 17;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(80, 74);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(153, 25);
            comboBox2.TabIndex = 16;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(376, 74);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(237, 25);
            textBox1.TabIndex = 15;
            // 
            // comboBox3
            // 
            comboBox3.FormattingEnabled = true;
            comboBox3.Location = new Point(80, 32);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(153, 25);
            comboBox3.TabIndex = 14;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ActiveCaptionText;
            label4.Location = new Point(301, 79);
            label4.Name = "label4";
            label4.Size = new Size(63, 17);
            label4.TabIndex = 13;
            label4.Text = "Tìm kiếm:";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(489, 27);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(124, 25);
            comboBox1.TabIndex = 11;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ActiveCaptionText;
            label3.Location = new Point(301, 30);
            label3.Name = "label3";
            label3.Size = new Size(79, 17);
            label3.TabIndex = 8;
            label3.Text = "Khách hàng:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ActiveCaptionText;
            label2.Location = new Point(5, 77);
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
            label1.Location = new Point(6, 33);
            label1.Name = "label1";
            label1.Size = new Size(61, 17);
            label1.TabIndex = 6;
            label1.Text = "Máy tính:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dataGridView1);
            groupBox2.Dock = DockStyle.Top;
            groupBox2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.ForeColor = SystemColors.MenuHighlight;
            groupBox2.Location = new Point(130, 166);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(670, 214);
            groupBox2.TabIndex = 11;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách hóa đơn";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(3, 21);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(664, 190);
            dataGridView1.TabIndex = 0;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ActiveCaptionText;
            label6.Location = new Point(138, 383);
            label6.Name = "label6";
            label6.Size = new Size(59, 17);
            label6.TabIndex = 12;
            label6.Text = "Tên máy:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.ActiveCaptionText;
            label7.Location = new Point(625, 383);
            label7.Name = "label7";
            label7.Size = new Size(59, 17);
            label7.TabIndex = 13;
            label7.Text = "Tên máy:";
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(218, 218, 217);
            btnXoa.FlatStyle = FlatStyle.Popup;
            btnXoa.Location = new Point(716, 415);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(75, 23);
            btnXoa.TabIndex = 16;
            btnXoa.Text = "Xoá";
            btnXoa.UseVisualStyleBackColor = false;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(218, 218, 217);
            btnThem.FlatStyle = FlatStyle.Popup;
            btnThem.Location = new Point(523, 415);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(75, 23);
            btnThem.TabIndex = 14;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.FromArgb(218, 218, 217);
            btnSua.FlatStyle = FlatStyle.Popup;
            btnSua.Location = new Point(620, 415);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(75, 23);
            btnSua.TabIndex = 15;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(203, 382);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(107, 23);
            textBox3.TabIndex = 18;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(690, 382);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(107, 23);
            textBox4.TabIndex = 19;
            // 
            // FrmHoaDon
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(btnXoa);
            Controls.Add(btnThem);
            Controls.Add(btnSua);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(panelMenu);
            Controls.Add(panelTop);
            Name = "FrmHoaDon";
            Text = "FrmHoaDon";
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelMenu.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelTop;
        private Button btnDangXuat;
        private Panel panel2;
        private Label label5;
        private Panel panelMenu;
        private Button btnTaiKhoan;
        private Button button5;
        private Button button4;
        private Button button3;
        private Button button2;
        private Button button1;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
        private GroupBox groupBox1;
        private ComboBox comboBox2;
        private TextBox textBox1;
        private ComboBox comboBox3;
        private Label label4;
        private ComboBox comboBox1;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox textBox2;
        private GroupBox groupBox2;
        private DataGridView dataGridView1;
        private Label label6;
        private Label label7;
        private Button btnXoa;
        private Button btnThem;
        private Button btnSua;
        private TextBox textBox3;
        private TextBox textBox4;
    }
}