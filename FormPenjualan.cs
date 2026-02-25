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
    public partial class FormPenjualan : Form
    {
        public FormPenjualan()
        {
            InitializeComponent();
        }

        private void FormPenjualan_Load(object sender, EventArgs e)
        {
            cmbBarang.DisplayMember = "Text";
            cmbBarang.ValueMember = "Value";

            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT id, nama_barang, harga FROM barang", conn);

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    cmbBarang.Items.Add(new
                    {
                        Text = dr["nama_barang"].ToString() + " | Stok: " + dr["stok"].ToString() + " | Rp " + dr["harga"].ToString()
                    });
                }
                LoadBarang();
                LoadRiwayat();
                LoadTotalHariIni();
            }
        }
        private void HitungTotal()
        {
            if (cmbBarang.SelectedItem == null) return;

            dynamic item = cmbBarang.SelectedItem;
            int harga = item.Harga;
            int qty = (int)numQty.Value;

            lblHarga.Text = harga.ToString();
            lblTotal.Text = (harga * qty).ToString();
        }

        private void cmbBarang_SelectedIndexChanged(object sender, EventArgs e)
        {
            HitungTotal();
        }

        private void numQty_ValueChanged(object sender, EventArgs e)
        {
            HitungTotal();
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (cmbBarang.SelectedItem == null) return;

            dynamic item = cmbBarang.SelectedItem;
            int qty = (int)numQty.Value;

            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                // cek stok
                SqlCommand cek = new SqlCommand(
                    "SELECT stok FROM barang WHERE id=@id", conn);
                cek.Parameters.AddWithValue("@id", item.Value);

                int stok = Convert.ToInt32(cek.ExecuteScalar());

                if (qty > stok)
                {
                    MessageBox.Show("Stok gak cukup 💀");
                    return;
                }

                // insert penjualan + ambil id
                SqlCommand insertPenjualan = new SqlCommand(
                    @"INSERT INTO penjualan (tanggal, total, metode_pembayaran)
              VALUES (@tgl,@total,@metode);
              SELECT SCOPE_IDENTITY();", conn);

                insertPenjualan.Parameters.AddWithValue("@tgl", DateTime.Now);
                insertPenjualan.Parameters.AddWithValue("@total", Convert.ToDecimal(lblTotal.Text));
                insertPenjualan.Parameters.AddWithValue("@metode", "Cash");

                int idPenjualan = Convert.ToInt32(insertPenjualan.ExecuteScalar());

                // insert detail_penjualan
                SqlCommand insertDetail = new SqlCommand(
                    @"INSERT INTO detail_penjualan 
              (id_penjualan, id_produk, jumlah, subtotal)
              VALUES (@idp,@idprod,@jml,@sub)", conn);

                insertDetail.Parameters.AddWithValue("@idp", idPenjualan);
                insertDetail.Parameters.AddWithValue("@idprod", item.Value);
                insertDetail.Parameters.AddWithValue("@jml", qty);
                insertDetail.Parameters.AddWithValue("@sub", Convert.ToDecimal(lblTotal.Text));

                insertDetail.ExecuteNonQuery();

                // update stok
                SqlCommand update = new SqlCommand(
                    "UPDATE barang SET stok = stok - @q WHERE id=@id", conn);

                update.Parameters.AddWithValue("@q", qty);
                update.Parameters.AddWithValue("@id", item.Value);

                update.ExecuteNonQuery();
            }

            MessageBox.Show("Penjualan masuk 😹");
            LoadRiwayat();
            LoadTotalHariIni();
            LoadBarang();
        }
        private void LoadBarang()
        {
            cmbBarang.Items.Clear();

            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT id, nama_barang, harga FROM barang", conn);

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    cmbBarang.Items.Add(new
                    {
                        Text = dr["nama_barang"].ToString(),
                        Value = dr["id"],
                        Harga = dr["harga"]
                    });
                }
            }
        }
        private void LoadRiwayat()
        {
            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                SqlDataAdapter da = new SqlDataAdapter(
                    @"SELECT p.id, b.nama_barang, p.qty, p.total, p.tanggal
              FROM penjualan p
              JOIN barang b ON p.barang_id = b.id
              ORDER BY p.tanggal DESC", conn);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvPenjualan.DataSource = dt;
            }
        }
        private void LoadTotalHariIni()
        {
            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT ISNULL(SUM(total),0) FROM penjualan WHERE CAST(tanggal AS DATE) = CAST(GETDATE() AS DATE)",
                    conn);

                int total = Convert.ToInt32(cmd.ExecuteScalar());

                lblTotalHariIni.Text = "Rp " + total.ToString();
            }
        }
    }
}
