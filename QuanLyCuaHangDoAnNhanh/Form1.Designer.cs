namespace QuanLyCuaHangDoAnNhanh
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
            label1 = new Label();
            cboLocTrangThai = new ComboBox();
            label2 = new Label();
            label6 = new Label();
            label3 = new Label();
            txtTen = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            label5 = new Label();
            dateTimePicker2 = new DateTimePicker();
            dataGridView1 = new DataGridView();
            MaDon = new DataGridViewTextBoxColumn();
            Ngay = new DataGridViewTextBoxColumn();
            Khach = new DataGridViewTextBoxColumn();
            Tien = new DataGridViewTextBoxColumn();
            TrangThai = new DataGridViewTextBoxColumn();
            btnLocDL = new Button();
            cboCapNhatTrangThai = new ComboBox();
            btnCapNhap = new Button();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 15);
            label1.Name = "label1";
            label1.Size = new Size(126, 20);
            label1.TabIndex = 14;
            label1.Text = "Quản lý đơn hàng";
            // 
            // cboLocTrangThai
            // 
            cboLocTrangThai.FormattingEnabled = true;
            cboLocTrangThai.Items.AddRange(new object[] { "Hoàn thành", "Đang giao" });
            cboLocTrangThai.Location = new Point(109, 95);
            cboLocTrangThai.Name = "cboLocTrangThai";
            cboLocTrangThai.Size = new Size(183, 28);
            cboLocTrangThai.TabIndex = 27;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 138);
            label2.Name = "label2";
            label2.Size = new Size(62, 20);
            label2.TabIndex = 15;
            label2.Text = "Từ ngày";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(12, 100);
            label6.Name = "label6";
            label6.Size = new Size(91, 23);
            label6.TabIndex = 26;
            label6.Text = "Trạng thái:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 181);
            label3.Name = "label3";
            label3.Size = new Size(72, 20);
            label3.TabIndex = 16;
            label3.Text = "Đến ngày";
            // 
            // txtTen
            // 
            txtTen.Location = new Point(107, 47);
            txtTen.Multiline = true;
            txtTen.Name = "txtTen";
            txtTen.Size = new Size(193, 34);
            txtTen.TabIndex = 25;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(107, 133);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(250, 27);
            dateTimePicker1.TabIndex = 17;
            // 
            // label5
            // 
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(17, 47);
            label5.Name = "label5";
            label5.Size = new Size(62, 30);
            label5.TabIndex = 24;
            label5.Text = "Tên:";
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(107, 176);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(250, 27);
            dateTimePicker2.TabIndex = 18;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { MaDon, Ngay, Khach, Tien, TrangThai });
            dataGridView1.Location = new Point(12, 272);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(753, 188);
            dataGridView1.TabIndex = 23;
            // 
            // MaDon
            // 
            MaDon.HeaderText = "Mã đơn";
            MaDon.MinimumWidth = 6;
            MaDon.Name = "MaDon";
            // 
            // Ngay
            // 
            Ngay.HeaderText = "Ngày";
            Ngay.MinimumWidth = 6;
            Ngay.Name = "Ngay";
            // 
            // Khach
            // 
            Khach.HeaderText = "Khách";
            Khach.MinimumWidth = 6;
            Khach.Name = "Khach";
            // 
            // Tien
            // 
            Tien.HeaderText = "Tổng tiền";
            Tien.MinimumWidth = 6;
            Tien.Name = "Tien";
            // 
            // TrangThai
            // 
            TrangThai.HeaderText = "Trạng thái";
            TrangThai.MinimumWidth = 6;
            TrangThai.Name = "TrangThai";
            // 
            // btnLocDL
            // 
            btnLocDL.Location = new Point(12, 214);
            btnLocDL.Name = "btnLocDL";
            btnLocDL.Size = new Size(126, 43);
            btnLocDL.TabIndex = 19;
            btnLocDL.Text = "Lọc dữ liệu";
            btnLocDL.UseVisualStyleBackColor = true;
            // 
            // cboCapNhatTrangThai
            // 
            cboCapNhatTrangThai.FormattingEnabled = true;
            cboCapNhatTrangThai.Items.AddRange(new object[] { "Đang giao", "Hoàn thành" });
            cboCapNhatTrangThai.Location = new Point(141, 478);
            cboCapNhatTrangThai.Name = "cboCapNhatTrangThai";
            cboCapNhatTrangThai.Size = new Size(151, 28);
            cboCapNhatTrangThai.TabIndex = 22;
            // 
            // btnCapNhap
            // 
            btnCapNhap.Location = new Point(12, 526);
            btnCapNhap.Name = "btnCapNhap";
            btnCapNhap.Size = new Size(171, 43);
            btnCapNhap.TabIndex = 20;
            btnCapNhap.Text = "Cập nhật trạng thái";
            btnCapNhap.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 478);
            label4.Name = "label4";
            label4.Size = new Size(102, 28);
            label4.TabIndex = 21;
            label4.Text = "Trạng thái:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(904, 642);
            Controls.Add(label1);
            Controls.Add(cboLocTrangThai);
            Controls.Add(label2);
            Controls.Add(label6);
            Controls.Add(label3);
            Controls.Add(txtTen);
            Controls.Add(dateTimePicker1);
            Controls.Add(label5);
            Controls.Add(dateTimePicker2);
            Controls.Add(dataGridView1);
            Controls.Add(btnLocDL);
            Controls.Add(cboCapNhatTrangThai);
            Controls.Add(btnCapNhap);
            Controls.Add(label4);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cboLocTrangThai;
        private Label label2;
        private Label label6;
        private Label label3;
        private TextBox txtTen;
        private DateTimePicker dateTimePicker1;
        private Label label5;
        private DateTimePicker dateTimePicker2;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn MaDon;
        private DataGridViewTextBoxColumn Ngay;
        private DataGridViewTextBoxColumn Khach;
        private DataGridViewTextBoxColumn Tien;
        private DataGridViewTextBoxColumn TrangThai;
        private Button btnLocDL;
        private ComboBox cboCapNhatTrangThai;
        private Button btnCapNhap;
        private Label label4;
    }
}
