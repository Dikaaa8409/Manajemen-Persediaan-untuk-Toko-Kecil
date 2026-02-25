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
    public partial class FormBarang : Form
    {
        private int selectedId;

        public FormBarang()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvBarang.Rows[e.RowIndex];

                selectedId = Convert.ToInt32(row.Cells["id"].Value);
                txtNama.Text = row.Cells["nama_barang"].Value.ToString();
                txtStok.Text = row.Cells["stok"].Value.ToString();
                txtHarga.Text = row.Cells["harga"].Value.ToString();
            }
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO barang (nama_barang, stok, harga) VALUES (@n,@s,@h)", conn);

                cmd.Parameters.AddWithValue("@n", txtNama.Text);
                cmd.Parameters.AddWithValue("@s", txtStok.Text);
                cmd.Parameters.AddWithValue("@h", txtHarga.Text);

                cmd.ExecuteNonQuery();
            }

            FormBarang_Load(null, null);
        }

        private void FormBarang_Load(object sender, EventArgs e)
        {
            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM barang", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvBarang.DataSource = dt;

                cmbKategori.Items.Clear();
                cmbKategori.Items.Add("Semua");
                cmbKategori.Items.Add("Minuman");
                cmbKategori.Items.Add("Makanan");
                cmbKategori.Items.Add("Snack");
                cmbKategori.SelectedIndex = 0;

                dgvBarang.RowPostPaint += (s, ev) =>
                {
                    dgvBarang.Rows[ev.RowIndex].Cells["no"].Value =
                        (ev.RowIndex + 1).ToString();
                };

                SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM barang WHERE stok = 0", conn);

                int stokHabis = (int)cmd.ExecuteScalar();

                if (stokHabis > 0)
                {
                    MessageBox.Show("Ada barang stok habis 💀");
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectedId == 0) return;

            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "UPDATE barang SET nama_barang=@n, stok=@s, harga=@h WHERE id=@id", conn);

                cmd.Parameters.AddWithValue("@n", txtNama.Text);
                cmd.Parameters.AddWithValue("@s", txtStok.Text);
                cmd.Parameters.AddWithValue("@h", txtHarga.Text);
                cmd.Parameters.AddWithValue("@id", selectedId);

                cmd.ExecuteNonQuery();
            }

            FormBarang_Load(null, null);
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (selectedId == 0) return;

            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM barang WHERE id=@id", conn);

                cmd.Parameters.AddWithValue("@id", selectedId);
                cmd.ExecuteNonQuery();
            }

            selectedId = 0;
            FormBarang_Load(null, null);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT * FROM barang WHERE nama_barang LIKE @search", conn);

                da.SelectCommand.Parameters.AddWithValue(
                    "@search", "%" + txtSearch.Text + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvBarang.DataSource = dt;
            }
        }

        private void cmbKategori_SelectedIndexChanged(object sender, EventArgs e)
        {
            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                string query;

                if (cmbKategori.Text == "Semua")
                    query = "SELECT * FROM barang";
                else
                    query = "SELECT * FROM barang WHERE kategori=@kat";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);

                if (cmbKategori.Text != "Semua")
                    da.SelectCommand.Parameters.AddWithValue("@kat", cmbKategori.Text);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvBarang.DataSource = dt;
            }
        }

        private void dgvBarang_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvBarang.Columns[e.ColumnIndex].Name == "stok")
            {
                if (e.Value != null)
                {
                    int stok = Convert.ToInt32(e.Value);

                    if (stok <= 5)
                    {
                        dgvBarang.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightCoral;
                    }
                    if (stok == 0)
                    {
                        dgvBarang.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Red;
                        dgvBarang.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.White;
                    }
                }
            }
        }
    }
}
