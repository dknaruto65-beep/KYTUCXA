using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace KYTUCXA
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
            txtPass.PasswordChar = '*';
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            var conn = Database.GetConnection();
            conn.Open();

            string sql = "SELECT * FROM TaiKhoan WHERE Username=@u AND Password=@p";
            var cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@u", txtUser.Text.Trim());
            cmd.Parameters.AddWithValue("@p", txtPass.Text.Trim());

            var rd = cmd.ExecuteReader();

            if (rd.Read())
            {
                string role = rd["Role"].ToString();

                MessageBox.Show("Đăng nhập thành công!");

                // 👉 CHỈ DÙNG 1 FORM1
                Form1 f = new Form1(role);
                f.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu");
            }

            conn.Close();
        }
    }
}