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
    public partial class FormDashboard : Form
    {
        public FormDashboard()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FormDashboard_Load(object sender, EventArgs e)
        {
            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                SqlCommand cmd1 = new SqlCommand(
                    "SELECT COUNT(*) FROM barang", conn);
                lblTotalBarang.Text = cmd1.ExecuteScalar().ToString();

                SqlCommand cmd2 = new SqlCommand(
                    "SELECT ISNULL(SUM(stok),0) FROM barang", conn);
                lblTotalStok.Text = cmd2.ExecuteScalar().ToString();
            }

            LoadProdukTerlaris();
        }

        private void LoadProdukTerlaris()
        {
            lstTerlaris.Items.Clear();

            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(@"
SELECT TOP 5 b.nama_barang, SUM(dp.jumlah) total
FROM detail_penjualan dp
JOIN barang b ON dp.id_produk = b.id
GROUP BY b.nama_barang
ORDER BY total DESC", conn);

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        var name = dr.GetString(dr.GetOrdinal("nama_barang"));
                        var total = dr.IsDBNull(dr.GetOrdinal("total")) ? 0 : dr.GetInt32(dr.GetOrdinal("total"));
                        lstTerlaris.Items.Add($"{name} ({total})");
                    }
                }
            }
        }

        private IntPtr CreateRoundRectRgn(int v1, int v2, int width, int height, int v3, int v4)
        {
            throw new NotImplementedException();
        }

        private void btnBarang_Click(object sender, EventArgs e)
        {
            FormBarang f = new FormBarang();
            f.Show();
            this.Hide();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            FormPenjualan f = new FormPenjualan();
            f.Show();
            this.Hide();
        }

        private void btnPenjualan_Click(object sender, EventArgs e)
        {
            FormPenjualan f = new FormPenjualan();
            f.Show();
            this.Hide();
        }
    }
}
