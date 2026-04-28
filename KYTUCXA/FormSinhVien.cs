using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace KYTUCXA
{
    public partial class FormSinhVien : Form
    {
        int sinhVienId;

        public FormSinhVien(int id)
        {
            InitializeComponent();
            sinhVienId = id;
        }

        private void FormSinhVien_Load(object sender, EventArgs e)
        {
            LoadSV();
        }

        void LoadSV()
        {
            var conn = Database.GetConnection();
            conn.Open();

            string sql = "SELECT * FROM SinhVien WHERE Id = @id";
            var da = new SqlDataAdapter(sql, conn);
            da.SelectCommand.Parameters.AddWithValue("@id", sinhVienId);

            var dt = new DataTable();
            da.Fill(dt);

            dgvSV.DataSource = dt;

            conn.Close();
        }
    }
}