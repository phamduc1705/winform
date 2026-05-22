using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace BaiTapLon
{
    public partial class Form1 : Form
    {
        string link = @"Data Source=DESKTOP-LA7D9MQ\SQLEXPRESS;Initial Catalog=Quanlydoan;Integrated Security=True";
        SqlConnection connection= null;
        SqlDataAdapter dsmonan;
        DataTable ds;
        
        public Form1()
        {
            InitializeComponent();
        }
        private bool kiemtra()
        {
            string ma = MaMon.Text;
            string ten = TenMon.Text;
            string loaimon = LoaiMon.Text;
            float gia = float.Parse(GiaBan.Text);
            int soluong = int.Parse(SoLuong.Text);

            string sqlcheck = "select count(*) from quanlydoan where Ma=@ma";

            SqlCommand check = new SqlCommand(sqlcheck, connection);

            check.Parameters.AddWithValue("@ma", ma);

            int dem = (int)check.ExecuteScalar();

            if (dem > 0)
                {
                    MessageBox.Show("Mã món đã tồn tại");
                    return false;
                }

            if (ten == "")
                {
                    MessageBox.Show("Tên món không được để trống"); return false;
                }
            if (!float.TryParse(GiaBan.Text, out gia))
                {
                    MessageBox.Show("Giá bán phải là số");
                    return false;
                }
            else if (gia < 0)
                {
                    MessageBox.Show("Giá bán phải lớn hơn 0"); return false;
                }
            if (soluong < 0)
                {
                    MessageBox.Show("Số lượng phải lớn hơn 0"); return false;

                }
            return true;
        }
        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            connection = new SqlConnection(link);
            connection.Open();
            string sql = "select * from quanlydoan";
            dsmonan = new SqlDataAdapter(sql, connection);
            ds = new DataTable();
            dataGridView1.Columns.Clear();
            dataGridView1.AutoGenerateColumns = true;
            dsmonan.Fill(ds);
            dataGridView1.DataSource = ds;

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if(kiemtra() == false)
            {
                return;
            }
            string sql = "insert into quanlydoan values(@ma,@ten,@loai,@gia,@soluong)";

            SqlCommand cmd = new SqlCommand(sql, connection);

            cmd.Parameters.AddWithValue("@ma", MaMon.Text);
            cmd.Parameters.AddWithValue("@ten", TenMon.Text);
            cmd.Parameters.AddWithValue("@loai", LoaiMon.Text);
            cmd.Parameters.AddWithValue("@gia", float.Parse(GiaBan.Text));
            cmd.Parameters.AddWithValue("@soluong", int.Parse(SoLuong.Text));

            cmd.ExecuteNonQuery();

            ds.Clear();
            dsmonan.Fill(ds);
            
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            
            MaMon.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            TenMon.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            LoaiMon.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            GiaBan.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            SoLuong.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            
            string sql = "update quanlydoan set TenMon=@ten, LoaiMon=@loai, Gia=@gia, HangTon=@soluong where Ma=@ma";

            SqlCommand cmd = new SqlCommand(sql, connection);

            cmd.Parameters.AddWithValue("@ma", MaMon.Text);
            cmd.Parameters.AddWithValue("@ten", TenMon.Text);
            cmd.Parameters.AddWithValue("@loai", LoaiMon.Text);
            cmd.Parameters.AddWithValue("@gia", float.Parse(GiaBan.Text));
            cmd.Parameters.AddWithValue("@soluong", int.Parse(SoLuong.Text));

            cmd.ExecuteNonQuery();

            MessageBox.Show("Sửa thành công");

            ds.Clear();
            dsmonan.Fill(ds);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn xóa món ăn khỏi danh sách hay không", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string sql = "delete from quanlydoan where Ma=@ma";

                SqlCommand cmd = new SqlCommand(sql, connection);

                cmd.Parameters.AddWithValue("@ma", MaMon.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Xóa thành công");

                ds.Clear();
                dsmonan.Fill(ds);
            }
        }

        private void Search_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string sql = "select * from quanlydoan where TenMon like @ten";

            SqlDataAdapter timkiem = new SqlDataAdapter(sql, connection);

            timkiem.SelectCommand.Parameters.AddWithValue("@ten", "%" + Search.Text + "%");

            DataTable kq = new DataTable();

            timkiem.Fill(kq);

            dataGridView1.DataSource = kq;
        }
    }
}
