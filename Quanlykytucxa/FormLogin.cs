using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Quanlykytucxa
{
    public class FormLogin : Form
    {
        TextBox txtUser, txtPass;
        Button btnLogin;

        public FormLogin()
        {
            this.Text = "Login";
            this.Size = new Size(350, 250);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label l1 = new Label() { Text = "Username", Location = new Point(30, 40) };
            Label l2 = new Label() { Text = "Password", Location = new Point(30, 80) };

            txtUser = new TextBox() { Location = new Point(120, 40), Width = 150 };
            txtPass = new TextBox() { Location = new Point(120, 80), Width = 150, PasswordChar = '*' };

            btnLogin = new Button() { Text = "Login", Location = new Point(120, 120), Width = 150 };

            btnLogin.Click += BtnLogin_Click;

            this.Controls.AddRange(new Control[] { l1, l2, txtUser, txtPass, btnLogin });
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                var conn = Database.GetConnection();
                conn.Open();

                var cmd = new SqlCommand(
                    "SELECT * FROM TaiKhoan WHERE Username=@u AND Password=@p", conn);

                cmd.Parameters.AddWithValue("@u", txtUser.Text.Trim());
                cmd.Parameters.AddWithValue("@p", txtPass.Text.Trim());

                var rd = cmd.ExecuteReader();

                if (rd.Read())
                {
                    string role = rd["Role"].ToString();

                    FormMain f = new FormMain(role);
                    f.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Sai tài khoản!");
                }

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}