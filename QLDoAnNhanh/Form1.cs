using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace QLDoAnNhanh
{
    public partial class Form5 : Form
    {
        string connStr = @"Data Source=localhost\SQLEXPRESS;
                            Initial Catalog=quanLyDoAnNhanh;
                            Integrated Security=True";

        SqlConnection conn;

        public Form5()
        {
            InitializeComponent();
            conn = new SqlConnection(connStr);
        }
        private void loadData()
        {
            string sql = "SELECT MaTK, TenDangNhap, MatKhau, HoTen, SoDienThoai, VaiTro FROM TaiKhoan";
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvDSNguoiDung.DataSource = dt;
                dgvDSNguoiDung.Columns["MaTK"].HeaderText = "Mã tài khoản";
                dgvDSNguoiDung.Columns["TenDangNhap"].HeaderText = "Tên đăng nhập";
                dgvDSNguoiDung.Columns["MatKhau"].Visible = false;
                dgvDSNguoiDung.Columns["HoTen"].HeaderText = "Họ tên";
                dgvDSNguoiDung.Columns["SoDienThoai"].HeaderText = "Số điện thoại";
                dgvDSNguoiDung.Columns["VaiTro"].HeaderText = "Chức vụ";

            }
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            loadData();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // kiểm tra dữ liệu đầu vào xem có hợp lệ ko

            if (txtMaND.Text.Trim() == "")
            {
                MessageBox.Show("Mã tài khoản không được để trống");
                txtMaND.Focus();
                return;
            }

            if (txtTenDN.Text.Trim() == "")
            {
                MessageBox.Show("Tên đăng nhập không được để trống");
                txtTenDN.Focus();
                return;
            }

            if (txtMatKhau.Text.Trim() == "")
            {
                MessageBox.Show("Mật khẩu không được để trống");
                txtMatKhau.Focus();
                return;
            }

            if (txtHoTen.Text.Trim() == "")
            {
                MessageBox.Show("Họ tên không được để trống");
                txtHoTen.Focus();
                return;
            }

            if (txtSDT.Text.Trim() == "")
            {
                MessageBox.Show("Số điện thoại không được để trống");
                txtSDT.Focus();
                return;
            }
            //vai trò
            if (cbVaiTro.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn vai trò");
                cbVaiTro.Focus();
                return;
            }
            //sđt
            if (txtSDT.Text.Length != 10)
            {
                MessageBox.Show("Số điện thoại phải gồm 10 số");
                txtSDT.Focus();
                return;
            }

            if (!txtSDT.Text.All(char.IsDigit))
            {
                MessageBox.Show("Số điện thoại chỉ được chứa số");
                txtSDT.Focus();
                return;
            }

            // check độ dài password

            if (txtMatKhau.Text.Length < 3)
            {
                MessageBox.Show("Mật khẩu phải từ 3 ký tự trở lên");
                txtMatKhau.Focus();
                return;
            }

            try
            {
                conn.Open();
                // check mã tài khoản
                string checkMa = "SELECT COUNT(*) FROM TaiKhoan WHERE MaTK = @MaTK";
                SqlCommand cmdCheckMa = new SqlCommand(checkMa, conn);
                cmdCheckMa.Parameters.AddWithValue("@MaTK", txtMaND.Text);
                int countMa = (int)cmdCheckMa.ExecuteScalar();
                if (countMa > 0)
                {
                    MessageBox.Show("Mã tài khoản đã tồn tại");
                    txtMaND.Focus();
                    return;
                }
                // check tên đăng nhập
                string checkUser = @"SELECT COUNT(*)
                                    FROM TaiKhoan
                                    WHERE TenDangNhap = @TenDangNhap";

                SqlCommand cmdCheckUser = new SqlCommand(checkUser, conn);
                cmdCheckUser.Parameters.AddWithValue("@TenDangNhap", txtTenDN.Text);
                int countUser = (int)cmdCheckUser.ExecuteScalar();
                if (countUser > 0)
                {
                    MessageBox.Show("Tên đăng nhập đã tồn tại");
                    txtTenDN.Focus();
                    return;
                }

                // thêm dữ liệu
                string sql = @"INSERT INTO TaiKhoan
                   (MaTK, TenDangNhap, MatKhau, HoTen, SoDienThoai, VaiTro)
                   VALUES
                   (@MaTK, @TenDangNhap, @MatKhau, @HoTen, @SoDienThoai, @VaiTro)";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@MaTK", txtMaND.Text);
                cmd.Parameters.AddWithValue("@TenDangNhap", txtTenDN.Text);
                cmd.Parameters.AddWithValue("@MatKhau", txtMatKhau.Text);
                cmd.Parameters.AddWithValue("@HoTen", txtHoTen.Text);
                cmd.Parameters.AddWithValue("@SoDienThoai", txtSDT.Text);
                cmd.Parameters.AddWithValue("@VaiTro", cbVaiTro.Text);

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    MessageBox.Show("Thêm người dùng thành công");
                    loadData();
                    LamMoiForm();
                }
                else
                {
                    MessageBox.Show("Thêm người dùng thất bại");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }


        }

        private void dgvDSNguoiDung_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtMaND.ReadOnly = true;//ko cho sửa mã tk
            txtMaND.TabStop = false;
            if (e.RowIndex >= 0)
            {
                txtMaND.Text = dgvDSNguoiDung.Rows[e.RowIndex].Cells["MaTK"].Value.ToString();
                txtTenDN.Text = dgvDSNguoiDung.Rows[e.RowIndex].Cells["TenDangNhap"].Value.ToString();
                txtMatKhau.Text = dgvDSNguoiDung.Rows[e.RowIndex].Cells["MatKhau"].Value.ToString();
                txtHoTen.Text = dgvDSNguoiDung.Rows[e.RowIndex].Cells["HoTen"].Value.ToString();
                txtSDT.Text = dgvDSNguoiDung.Rows[e.RowIndex].Cells["SoDienThoai"].Value.ToString();
                cbVaiTro.Text = dgvDSNguoiDung.Rows[e.RowIndex].Cells["VaiTro"].Value.ToString();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvDSNguoiDung.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn dòng cần sửa");
                return;
            }
            try
            {
                //check rỗng
                if (txtMaND.Text.Trim() == "")
                {
                    MessageBox.Show("Mã tài khoản không được để trống");
                    return;
                }
                if (txtTenDN.Text.Trim() == "")
                {
                    MessageBox.Show("Tên đăng nhập không được để trống");
                    txtTenDN.Focus();
                    return;
                }
                if (txtMatKhau.Text.Trim() == "")
                {
                    MessageBox.Show("Mật khẩu không được để trống");
                    txtMatKhau.Focus();
                    return;
                }
                if (txtHoTen.Text.Trim() == "")
                {
                    MessageBox.Show("Họ tên không được để trống");
                    txtHoTen.Focus();
                    return;
                }

                if (txtSDT.Text.Trim() == "")
                {
                    MessageBox.Show("Số điện thoại không được để trống");
                    txtSDT.Focus();
                    return;
                }
                if (cbVaiTro.SelectedIndex == -1)
                {
                    MessageBox.Show("Vui lòng chọn vai trò");
                    cbVaiTro.Focus();
                    return;
                }
                conn.Open();
                //check mã và tên đăng nhập
                string checkUser = @"SELECT COUNT(*)
                                    FROM TaiKhoan
                                    WHERE TenDangNhap = @TenDangNhap
                                    AND MaTK <> @MaTK";
                SqlCommand cmdCheck = new SqlCommand(checkUser, conn);
                cmdCheck.Parameters.AddWithValue("@TenDangNhap", txtTenDN.Text);
                cmdCheck.Parameters.AddWithValue("@MaTK", txtMaND.Text);

                int countUser = (int)cmdCheck.ExecuteScalar();

                if (countUser > 0)
                {
                    MessageBox.Show("Tên đăng nhập đã tồn tại");
                    txtTenDN.Focus();
                    return;
                }
                // cập nhật
                string sql = @"UPDATE TaiKhoan
                                SET
                                    TenDangNhap = @TenDangNhap,
                                    MatKhau = @MatKhau,
                                    HoTen = @HoTen,
                                    SoDienThoai = @SoDienThoai,
                                    VaiTro = @VaiTro
                                WHERE MaTK = @MaTK";

                SqlCommand cmd =
                new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@MaTK",txtMaND.Text);
                cmd.Parameters.AddWithValue("@TenDangNhap",txtTenDN.Text);
                cmd.Parameters.AddWithValue("@MatKhau",txtMatKhau.Text);
                cmd.Parameters.AddWithValue("@HoTen",txtHoTen.Text);
                cmd.Parameters.AddWithValue("@SoDienThoai",txtSDT.Text);
                cmd.Parameters.AddWithValue("@VaiTro",cbVaiTro.Text);

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    MessageBox.Show("Cập nhật thành công");
                    loadData();
                    LamMoiForm();
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }
        private void LamMoiForm()
        {
            txtMaND.Text = "";
            txtTenDN.Text = "";
            txtMatKhau.Text = "";
            txtHoTen.Text = "";
            txtSDT.Text = "";
            cbVaiTro.SelectedIndex = -1;

            txtMaND.ReadOnly = false;//cho nhập mã tài khoản
            txtMaND.TabStop = true;

            txtMaND.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvDSNguoiDung.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa");
                return;
            }
            DialogResult resultConfirm = MessageBox.Show("Bạn có chắc muốn xóa tài khoản này không?", "Xác nhận xóa",MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (resultConfirm == DialogResult.No)
            {
                return;
            }
            string maTK = dgvDSNguoiDung.CurrentRow.Cells["MaTK"].Value.ToString();
            try
            {
                conn.Open();

                string sql = "DELETE FROM TaiKhoan WHERE MaTK = @MaTK";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@MaTK", maTK);

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    MessageBox.Show("Xóa thành công");
                    loadData();
                    LamMoiForm();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
            finally
            {
                    conn.Close();
            }
        }
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            //lấy dữ liệu từ text tìm kiếm
            string tenNguoiDung = txtTim.Text.Trim();

            if (string.IsNullOrEmpty(tenNguoiDung))
            {
                MessageBox.Show("Vui lòng nhập tên người dùng cần tìm");
                return;
            }

            try
            {
                conn.Open();

                string sql = "SELECT * FROM TaiKhoan WHERE HoTen LIKE @HoTen";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@HoTen", "%" + tenNguoiDung + "%");

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dgvDSNguoiDung.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            //trở về trạng thái khi chưa thực hiện thao tác tìm kiếm
            txtTim.Text = "";
            loadData();
        }
    }
}