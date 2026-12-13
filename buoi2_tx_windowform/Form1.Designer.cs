namespace buoi2_tx_windowform
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            menuStrip1 = new MenuStrip();
            tệpToolStripMenuItem = new ToolStripMenuItem();
            dữLiệuToolStripMenuItem = new ToolStripMenuItem();
            groupBox1 = new GroupBox();
            btnLammoi = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThemKhoa = new Button();
            btnThem = new Button();
            cbbKhoa = new ComboBox();
            rdoNu = new RadioButton();
            rdoNam = new RadioButton();
            label6 = new Label();
            label5 = new Label();
            dtpNgaysinh = new DateTimePicker();
            txtHoten = new TextBox();
            label4 = new Label();
            label3 = new Label();
            txtDiemTB = new TextBox();
            label7 = new Label();
            txtMaso = new TextBox();
            label2 = new Label();
            dgvSinhvien = new DataGridView();
            colMSSV = new DataGridViewTextBoxColumn();
            colHoten = new DataGridViewTextBoxColumn();
            colNgaysinh = new DataGridViewTextBoxColumn();
            colGioitinh = new DataGridViewTextBoxColumn();
            colKhoaVien = new DataGridViewTextBoxColumn();
            colDTB = new DataGridViewTextBoxColumn();
            blbTinhtrang = new Label();
            lblDemsinhvien = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            menuStrip1.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhvien).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.GradientInactiveCaption;
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(12, 49);
            panel1.Name = "panel1";
            panel1.Size = new Size(1000, 74);
            panel1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(330, 17);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(38, 38);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe MDL2 Assets", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Blue;
            label1.Location = new Point(384, 17);
            label1.Name = "label1";
            label1.Size = new Size(371, 28);
            label1.TabIndex = 0;
            label1.Text = "QUẢN LÝ THÔNG TIN SINH VIÊN";
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { tệpToolStripMenuItem, dữLiệuToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1024, 28);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // tệpToolStripMenuItem
            // 
            tệpToolStripMenuItem.Name = "tệpToolStripMenuItem";
            tệpToolStripMenuItem.Size = new Size(48, 24);
            tệpToolStripMenuItem.Text = "Tệp";
            // 
            // dữLiệuToolStripMenuItem
            // 
            dữLiệuToolStripMenuItem.Name = "dữLiệuToolStripMenuItem";
            dữLiệuToolStripMenuItem.Size = new Size(71, 24);
            dữLiệuToolStripMenuItem.Text = "Dữ liệu";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnLammoi);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnThemKhoa);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(cbbKhoa);
            groupBox1.Controls.Add(rdoNu);
            groupBox1.Controls.Add(rdoNam);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(dtpNgaysinh);
            groupBox1.Controls.Add(txtHoten);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtDiemTB);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(txtMaso);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(12, 129);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(261, 576);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin sinh viên";
            // 
            // btnLammoi
            // 
            btnLammoi.BackColor = Color.Cyan;
            btnLammoi.Location = new Point(127, 509);
            btnLammoi.Name = "btnLammoi";
            btnLammoi.Size = new Size(106, 46);
            btnLammoi.TabIndex = 6;
            btnLammoi.Text = "Làm mới";
            btnLammoi.UseVisualStyleBackColor = false;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.Red;
            btnXoa.Location = new Point(15, 509);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(106, 46);
            btnXoa.TabIndex = 6;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.FromArgb(255, 128, 0);
            btnSua.Location = new Point(127, 457);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(106, 46);
            btnSua.TabIndex = 6;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            // 
            // btnThemKhoa
            // 
            btnThemKhoa.BackColor = Color.FromArgb(255, 128, 0);
            btnThemKhoa.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThemKhoa.ForeColor = Color.FromArgb(0, 0, 192);
            btnThemKhoa.Location = new Point(193, 339);
            btnThemKhoa.Name = "btnThemKhoa";
            btnThemKhoa.RightToLeft = RightToLeft.No;
            btnThemKhoa.Size = new Size(62, 35);
            btnThemKhoa.TabIndex = 6;
            btnThemKhoa.Text = "+";
            btnThemKhoa.UseVisualStyleBackColor = false;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(0, 192, 0);
            btnThem.Location = new Point(15, 457);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(106, 46);
            btnThem.TabIndex = 6;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            // 
            // cbbKhoa
            // 
            cbbKhoa.FormattingEnabled = true;
            cbbKhoa.Location = new Point(18, 344);
            cbbKhoa.Name = "cbbKhoa";
            cbbKhoa.Size = new Size(169, 28);
            cbbKhoa.TabIndex = 5;
            // 
            // rdoNu
            // 
            rdoNu.AutoSize = true;
            rdoNu.Location = new Point(152, 267);
            rdoNu.Name = "rdoNu";
            rdoNu.Size = new Size(50, 24);
            rdoNu.TabIndex = 4;
            rdoNu.Text = "Nữ";
            rdoNu.UseVisualStyleBackColor = true;
            // 
            // rdoNam
            // 
            rdoNam.AutoSize = true;
            rdoNam.Location = new Point(59, 267);
            rdoNam.Name = "rdoNam";
            rdoNam.Size = new Size(62, 24);
            rdoNam.TabIndex = 4;
            rdoNam.Text = "Nam";
            rdoNam.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(15, 305);
            label6.Name = "label6";
            label6.Size = new Size(43, 20);
            label6.TabIndex = 3;
            label6.Text = "Khoa";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(15, 167);
            label5.Name = "label5";
            label5.Size = new Size(74, 20);
            label5.TabIndex = 3;
            label5.Text = "Ngày sinh";
            // 
            // dtpNgaysinh
            // 
            dtpNgaysinh.Format = DateTimePickerFormat.Short;
            dtpNgaysinh.Location = new Point(18, 199);
            dtpNgaysinh.Name = "dtpNgaysinh";
            dtpNgaysinh.Size = new Size(236, 27);
            dtpNgaysinh.TabIndex = 2;
            dtpNgaysinh.Value = new DateTime(1970, 1, 1, 0, 0, 0, 0);
            // 
            // txtHoten
            // 
            txtHoten.Location = new Point(14, 126);
            txtHoten.Name = "txtHoten";
            txtHoten.Size = new Size(240, 27);
            txtHoten.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(18, 244);
            label4.Name = "label4";
            label4.Size = new Size(65, 20);
            label4.TabIndex = 0;
            label4.Text = "Giới tính";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(14, 94);
            label3.Name = "label3";
            label3.Size = new Size(54, 20);
            label3.TabIndex = 0;
            label3.Text = "Họ tên";
            // 
            // txtDiemTB
            // 
            txtDiemTB.Location = new Point(14, 400);
            txtDiemTB.Name = "txtDiemTB";
            txtDiemTB.Size = new Size(107, 27);
            txtDiemTB.TabIndex = 1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(14, 377);
            label7.Name = "label7";
            label7.Size = new Size(66, 20);
            label7.TabIndex = 0;
            label7.Text = "Điểm TB";
            // 
            // txtMaso
            // 
            txtMaso.Location = new Point(15, 57);
            txtMaso.Name = "txtMaso";
            txtMaso.Size = new Size(240, 27);
            txtMaso.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 34);
            label2.Name = "label2";
            label2.Size = new Size(49, 20);
            label2.TabIndex = 0;
            label2.Text = "Mã số";
            // 
            // dgvSinhvien
            // 
            dgvSinhvien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhvien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSinhvien.Columns.AddRange(new DataGridViewColumn[] { colMSSV, colHoten, colNgaysinh, colGioitinh, colKhoaVien, colDTB });
            dgvSinhvien.Location = new Point(291, 129);
            dgvSinhvien.Name = "dgvSinhvien";
            dgvSinhvien.RowHeadersWidth = 51;
            dgvSinhvien.Size = new Size(721, 576);
            dgvSinhvien.TabIndex = 3;
            // 
            // colMSSV
            // 
            colMSSV.HeaderText = "MSSV";
            colMSSV.MinimumWidth = 6;
            colMSSV.Name = "colMSSV";
            // 
            // colHoten
            // 
            colHoten.HeaderText = "Họ tên";
            colHoten.MinimumWidth = 6;
            colHoten.Name = "colHoten";
            // 
            // colNgaysinh
            // 
            colNgaysinh.HeaderText = "Ngày sinh";
            colNgaysinh.MinimumWidth = 6;
            colNgaysinh.Name = "colNgaysinh";
            // 
            // colGioitinh
            // 
            colGioitinh.HeaderText = "Giới tính";
            colGioitinh.MinimumWidth = 6;
            colGioitinh.Name = "colGioitinh";
            // 
            // colKhoaVien
            // 
            colKhoaVien.HeaderText = "Khoa/Viện";
            colKhoaVien.MinimumWidth = 6;
            colKhoaVien.Name = "colKhoaVien";
            // 
            // colDTB
            // 
            colDTB.HeaderText = "Điểm TB";
            colDTB.MinimumWidth = 6;
            colDTB.Name = "colDTB";
            // 
            // blbTinhtrang
            // 
            blbTinhtrang.AutoSize = true;
            blbTinhtrang.Location = new Point(12, 713);
            blbTinhtrang.Name = "blbTinhtrang";
            blbTinhtrang.Size = new Size(27, 20);
            blbTinhtrang.TabIndex = 4;
            blbTinhtrang.Text = "___";
            // 
            // lblDemsinhvien
            // 
            lblDemsinhvien.AutoSize = true;
            lblDemsinhvien.Location = new Point(985, 713);
            lblDemsinhvien.Name = "lblDemsinhvien";
            lblDemsinhvien.Size = new Size(27, 20);
            lblDemsinhvien.TabIndex = 4;
            lblDemsinhvien.Text = "___";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1024, 742);
            Controls.Add(lblDemsinhvien);
            Controls.Add(blbTinhtrang);
            Controls.Add(dgvSinhvien);
            Controls.Add(groupBox1);
            Controls.Add(panel1);
            Controls.Add(menuStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "QUẢN LÝ SINH VIÊN";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhvien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem tệpToolStripMenuItem;
        private ToolStripMenuItem dữLiệuToolStripMenuItem;
        private PictureBox pictureBox1;
        private GroupBox groupBox1;
        private RadioButton rdoNu;
        private RadioButton rdoNam;
        private Label label5;
        private DateTimePicker dtpNgaysinh;
        private TextBox txtHoten;
        private Label label4;
        private Label label3;
        private TextBox txtMaso;
        private Label label2;
        private DataGridView dgvSinhvien;
        private Label label6;
        private Button btnLammoi;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private ComboBox cbbKhoa;
        private TextBox txtDiemTB;
        private Label label7;
        private Button btnThemKhoa;
        private DataGridViewTextBoxColumn colMSSV;
        private DataGridViewTextBoxColumn colHoten;
        private DataGridViewTextBoxColumn colNgaysinh;
        private DataGridViewTextBoxColumn colGioitinh;
        private DataGridViewTextBoxColumn colKhoaVien;
        private DataGridViewTextBoxColumn colDTB;
        private Label blbTinhtrang;
        private Label lblDemsinhvien;
    }
}
