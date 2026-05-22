using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
namespace QuanLyCuaHangDoAnNhanh
{
    public partial class Form1 : Form
    {
        int maDonSelected = -1;

        string connStr1 =
        @"Data Source=DESKTOP-BES6UPI\SQLEXPRESS01;
        Initial Catalog=QLDH;
        Integrated Security=True;
        TrustServerCertificate=True;
        Encrypt=True;";


        string connStr2 =
        @"Data Source=DESKTOP-BES6UPI\SQLEXPRESS01;
        Initial Catalog=QLDT;
        Integrated Security=True;
        TrustServerCertificate=True;
        Encrypt=True;";

        private void LoadData()
        {
            SqlConnection conn = new SqlConnection(connStr1);

            string query = "SELECT * FROM DHDAN";

            SqlDataAdapter da = new SqlDataAdapter(query, conn);

            DataTable dt = new DataTable();

            da.Fill(dt);
            dataGridView1.Columns.Clear();
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.DataSource = dt;
        }

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row =
                dataGridView1.Rows[e.RowIndex];

            // Lưu mã đơn
            maDonSelected =
                Convert.ToInt32(row.Cells["MaDon"].Value);

            // Hiện trạng thái lên ComboBox
            cboCapNhatTrangThai.Text =
                row.Cells["TrangThai"].Value?.ToString() ?? "";
        }

        private void btnLocDL_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr1))
            {
                string query =
                @"SELECT * FROM DHDAN
                WHERE 1=1";

                // Lọc tên
                if (!string.IsNullOrWhiteSpace(txtTen.Text))
                {
                    query += " AND TenKhach LIKE @Ten";
                }

                // Lọc từ ngày
                if (dateTimePicker1.Checked)
                {
                    query += " AND Ngay >= @TuNgay";
                }

                // Lọc đến ngày
                if (dateTimePicker2.Checked)
                {
                    query += " AND Ngay < @DenNgay";
                }

                // Lọc trạng thái
                if (!string.IsNullOrWhiteSpace(cboLocTrangThai.Text))
                {
                    query += " AND TrangThai = @TrangThai";
                }

                SqlCommand cmd =
                    new SqlCommand(query, conn);

                // Parameter tên
                if (!string.IsNullOrWhiteSpace(txtTen.Text))
                {
                    cmd.Parameters.AddWithValue(
                        "@Ten",
                        "%" + txtTen.Text.Trim() + "%");
                }

                // Parameter từ ngày
                if (dateTimePicker1.Checked)
                {
                    cmd.Parameters.AddWithValue(
                        "@TuNgay",
                        dateTimePicker1.Value.Date);
                }

                // Parameter đến ngày
                if (dateTimePicker2.Checked)
                {
                    cmd.Parameters.AddWithValue(
                        "@DenNgay",
                        dateTimePicker2.Value.Date.AddDays(1));
                }

                // Parameter trạng thái
                if (!string.IsNullOrWhiteSpace(cboLocTrangThai.Text))
                {
                    cmd.Parameters.AddWithValue(
                        "@TrangThai",
                        cboLocTrangThai.Text);
                }

                SqlDataAdapter da =
                    new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);
                dataGridView1.Columns.Clear();
                dataGridView1.AutoGenerateColumns = true;
                dataGridView1.DataSource = dt;
            }
        }

        private void btnCapNhap_Click(object sender, EventArgs e)
        {
            // Chưa chọn dòng
            if (maDonSelected == -1)
            {
                MessageBox.Show("Vui lòng chọn đơn hàng");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr1))
            {
                conn.Open();

                string query =
                @"UPDATE DHDAN
                SET TrangThai = @TrangThai
                WHERE MaDon = @MaDon";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@TrangThai", cboCapNhatTrangThai.Text);

                cmd.Parameters.AddWithValue("@MaDon", maDonSelected);

                int kq = cmd.ExecuteNonQuery();

                conn.Close();

                if (kq > 0)
                {
                    MessageBox.Show("Cập nhật thành công");

                    LoadData();
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại");
                }
            }
        }

    }
}
