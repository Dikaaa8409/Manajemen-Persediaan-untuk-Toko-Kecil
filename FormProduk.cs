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

namespace Manajemen_Persediaan_untuk_Toko_Kecil
{
    public partial class FormProduk : Form
    {
        public FormProduk()
        {
            InitializeComponent();
        }
        void LoadProduk()
        {
            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM produk", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvProduk.DataSource = dt;
            }
        }

        private void txtTambah_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();
                string query = @"INSERT INTO produk 
                        (nama_produk, kategori, stok, harga)
                        VALUES (@n,@k,@s,@h)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@n", txtNama.Text);
                cmd.Parameters.AddWithValue("@k", cmbKategori.Text);
                cmd.Parameters.AddWithValue("@s", txtStok.Text);
                cmd.Parameters.AddWithValue("@h", txtHarga.Text);

                cmd.ExecuteNonQuery();
                LoadProduk();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {

        }

        private void btnHapus_Click(object sender, EventArgs e)
        {

        }
    }
}
