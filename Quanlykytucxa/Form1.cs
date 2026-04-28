using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Quanlykytucxa
{
    public class FormMain : Form
    {
        Panel menu, content;
        string role;

        public FormMain(string role)
        {
            this.role = role;
            this.WindowState = FormWindowState.Maximized;
            this.Text = "KTX Manager";

            InitUI();
            LoadDashboard();
        }

      
        void InitUI()
        {
            menu = new Panel()
            {
                Width = 220,
                Dock = DockStyle.Left,
                BackColor = Color.FromArgb(20, 20, 40)
            };

            content = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 247, 250)
            };

            this.Controls.Add(content);
            this.Controls.Add(menu);

            Button btnDash = CreateBtn("📊 Dashboard");
            Button btnSV = CreateBtn("👤 Sinh viên");
            Button btnPhong = CreateBtn("🛏 Phòng");
            Button btnTT = CreateBtn("💰 Thanh toán");

            btnDash.Click += (s, e) => LoadDashboard();
            btnSV.Click += (s, e) => ShowSinhVien();
            btnPhong.Click += (s, e) => ShowPhong();
            btnTT.Click += (s, e) => ShowThanhToan();

            menu.Controls.Add(btnTT);
            menu.Controls.Add(btnPhong);
            menu.Controls.Add(btnSV);
            menu.Controls.Add(btnDash);
        }

        Button CreateBtn(string text)
        {
            return new Button()
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = 60,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(30, 30, 60)
            };
        }

        void ClearContent()
        {
            content.Controls.Clear();
        }

       
        void LoadDashboard()
        {
            ClearContent();

            Panel card1 = CreateCard("👤 Tổng SV", GetCount("SinhVien"), 50);
            Panel card2 = CreateCard("🛏 Phòng trống", GetPhongTrong(), 300);

            content.Controls.Add(card1);
            content.Controls.Add(card2);

            Chart chart = new Chart()
            {
                Size = new Size(600, 300),
                Location = new Point(50, 200)
            };

            chart.ChartAreas.Add(new ChartArea());

            Series s = new Series()
            {
                ChartType = SeriesChartType.Column
            };

            chart.Series.Add(s);

            var conn = Database.GetConnection();
            conn.Open();

            var cmd = new SqlCommand(@"
                SELECT MONTH(NgaySinh) as Thang, COUNT(*) as SL
                FROM SinhVien
                GROUP BY MONTH(NgaySinh)", conn);

            var rd = cmd.ExecuteReader();

            while (rd.Read())
            {
                chart.Series[0].Points.AddXY("T" + rd["Thang"], rd["SL"]);
            }

            conn.Close();

            content.Controls.Add(chart);
        }

        Panel CreateCard(string title, int value, int x)
        {
            Panel p = new Panel()
            {
                Size = new Size(200, 100),
                Location = new Point(x, 50),
                BackColor = Color.FromArgb(0, 120, 215)
            };

            Label l1 = new Label()
            {
                Text = title,
                ForeColor = Color.White,
                Location = new Point(10, 10)
            };

            Label l2 = new Label()
            {
                Text = value.ToString(),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                Location = new Point(10, 40)
            };

            p.Controls.Add(l1);
            p.Controls.Add(l2);

            return p;
        }

        int GetCount(string table)
        {
            var conn = Database.GetConnection();
            conn.Open();
            var cmd = new SqlCommand($"SELECT COUNT(*) FROM {table}", conn);
            int kq = (int)cmd.ExecuteScalar();
            conn.Close();
            return kq;
        }

        int GetPhongTrong()
        {
            var conn = Database.GetConnection();
            conn.Open();
            var cmd = new SqlCommand(
                "SELECT COUNT(*) FROM Phong WHERE SoNguoiHienTai < SoNguoiToiDa", conn);
            int kq = (int)cmd.ExecuteScalar();
            conn.Close();
            return kq;
        }

    
        void ShowSinhVien()
        {
            ClearContent();

            Panel top = new Panel() { Height = 80, Dock = DockStyle.Top };

            TextBox txtTen = new TextBox() { Width = 120, Location = new Point(10, 20) };
            TextBox txtNgay = new TextBox() { Width = 120, Location = new Point(140, 20) };
            TextBox txtSDT = new TextBox() { Width = 120, Location = new Point(270, 20) };

            Button btnAdd = new Button() { Text = "Thêm", Location = new Point(400, 20) };
            Button btnDelete = new Button() { Text = "Xóa", Location = new Point(480, 20) };

            TextBox txtSearch = new TextBox() { Width = 150, Location = new Point(560, 20) };
            Button btnSearch = new Button() { Text = "Tìm", Location = new Point(720, 20) };

            top.Controls.AddRange(new Control[] { txtTen, txtNgay, txtSDT, btnAdd, btnDelete, txtSearch, btnSearch });

            DataGridView dgv = new DataGridView()
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            content.Controls.Add(dgv);
            content.Controls.Add(top);

            LoadGrid("SELECT * FROM SinhVien", dgv);

            int id = -1;

            dgv.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    id = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["Id"].Value);
            };

            btnAdd.Click += (s, e) =>
            {
                var conn = Database.GetConnection();
                conn.Open();

                var cmd = new SqlCommand(
                    "INSERT INTO SinhVien(Ten,NgaySinh,SDT) VALUES(@t,@n,@s)", conn);

                cmd.Parameters.AddWithValue("@t", txtTen.Text);
                cmd.Parameters.AddWithValue("@n", txtNgay.Text);
                cmd.Parameters.AddWithValue("@s", txtSDT.Text);

                cmd.ExecuteNonQuery();
                conn.Close();

                LoadGrid("SELECT * FROM SinhVien", dgv);
            };

            btnDelete.Click += (s, e) =>
            {
                var conn = Database.GetConnection();
                conn.Open();

                var cmd = new SqlCommand("DELETE FROM SinhVien WHERE Id=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
                conn.Close();

                LoadGrid("SELECT * FROM SinhVien", dgv);
            };

            btnSearch.Click += (s, e) =>
            {
                LoadGrid("SELECT * FROM SinhVien WHERE Ten LIKE N'%" + txtSearch.Text + "%'", dgv);
            };
        }

  
        void ShowPhong()
        {
            ClearContent();

            Panel top = new Panel() { Height = 80, Dock = DockStyle.Top };

            TextBox txtTen = new TextBox() { Width = 120, Location = new Point(10, 20) };
            TextBox txtMax = new TextBox() { Width = 120, Location = new Point(140, 20) };

            Button btnAdd = new Button() { Text = "Thêm phòng", Location = new Point(270, 20) };

            top.Controls.AddRange(new Control[] { txtTen, txtMax, btnAdd });

            DataGridView dgv = new DataGridView()
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            content.Controls.Add(dgv);
            content.Controls.Add(top);

            LoadGrid("SELECT * FROM Phong", dgv);

            btnAdd.Click += (s, e) =>
            {
                var conn = Database.GetConnection();
                conn.Open();

                var cmd = new SqlCommand(
                    "INSERT INTO Phong(TenPhong,SoNguoiToiDa,SoNguoiHienTai) VALUES(@t,@m,0)", conn);

                cmd.Parameters.AddWithValue("@t", txtTen.Text);
                cmd.Parameters.AddWithValue("@m", txtMax.Text);

                cmd.ExecuteNonQuery();
                conn.Close();

                LoadGrid("SELECT * FROM Phong", dgv);
            };
        }

       
        void ShowThanhToan()
        {
            ClearContent();

            Panel top = new Panel() { Height = 80, Dock = DockStyle.Top };

            ComboBox cbSV = new ComboBox()
            {
                Width = 200,
                Location = new Point(10, 20),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            TextBox txtThang = new TextBox() { Width = 120, Location = new Point(220, 20) };

            Button btnPay = new Button() { Text = "Thanh toán", Location = new Point(350, 20) };

            top.Controls.AddRange(new Control[] { cbSV, txtThang, btnPay });

            DataGridView dgv = new DataGridView()
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            content.Controls.Add(dgv);
            content.Controls.Add(top);

            var conn = Database.GetConnection();
            conn.Open();

            var da = new SqlDataAdapter("SELECT Id,Ten FROM SinhVien", conn);
            var dt = new DataTable();
            da.Fill(dt);

            cbSV.DataSource = dt;
            cbSV.DisplayMember = "Ten";
            cbSV.ValueMember = "Id";

            conn.Close();

            LoadGrid("SELECT * FROM ThanhToan", dgv);

            btnPay.Click += (s, e) =>
            {
                var c = Database.GetConnection();
                c.Open();

                var cmd = new SqlCommand(
                    "INSERT INTO ThanhToan(SinhVienId,Thang,TrangThai) VALUES(@sv,@t,N'Đã đóng')", c);

                cmd.Parameters.AddWithValue("@sv", cbSV.SelectedValue);
                cmd.Parameters.AddWithValue("@t", txtThang.Text);

                cmd.ExecuteNonQuery();
                c.Close();

                MessageBox.Show("Thanh toán thành công!");

                LoadGrid("SELECT * FROM ThanhToan", dgv);
            };
        }

        
        void LoadGrid(string sql, DataGridView dgv)
        {
            var conn = Database.GetConnection();
            conn.Open();

            var da = new SqlDataAdapter(sql, conn);
            var dt = new DataTable();
            da.Fill(dt);

            dgv.DataSource = dt;

            conn.Close();
        }
    }
}