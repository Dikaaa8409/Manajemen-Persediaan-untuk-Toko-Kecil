using System;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace Manajemen_Persediaan_untuk_Toko_Kecil
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    @"SELECT TOP 5 b.nama_barang, SUM(dp.jumlah) AS total
                      FROM detail_penjualan dp
                      JOIN penjualan p ON dp.id_penjualan = p.id
                      JOIN barang b ON dp.id_produk = b.id
                      GROUP BY b.nama_barang
                      ORDER BY total DESC", conn);
            }
        }

        string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }
        }
        

        private void btnLogin_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                string query = @"SELECT COUNT(*) FROM dbo.users 
                                 WHERE username=@u AND password_hash=@p";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@u", txtUsername.Text);
                cmd.Parameters.AddWithValue("@p", HashPassword(txtPassword.Text));

                int result = (int)cmd.ExecuteScalar();

                if (result == 1)
                {
                    MessageBox.Show("Login berhasil");
                    new FormDashboard().Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Username atau password salah");
                }
            }
        }
    }
}