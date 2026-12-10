using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace REMEDIAL2_DESKTOP_XII_242507009_Fidafatah
{
    public partial class Form1 : Form
    {
        private int selectedIdOrder = 0;
        private string selectedKodeOrder = "";

        string konfigurasi = "server=localhost;username=root;password=;database=db_laundry_remedial2;";

        public Form1()
        {
            InitializeComponent();
        }
        public void tampil() 
        {
            MySqlConnection koneksi = new MySqlConnection(konfigurasi);
            try
            {
                koneksi.Open();
                string query = "SELECT * FROM tb_order_laundry";

                MySqlDataAdapter da = new MySqlDataAdapter(query, koneksi);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
                AturKolomDataGridview();
                ProsesStatusDanRingkasan(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AturKolomDataGridview()
        {
            if (dataGridView1.Columns.Contains("id_order"))
            dataGridView1.Columns["id_order"].Visible = false;
            dataGridView1.Columns["kode_order"].HeaderText = "Kode Order";
            dataGridView1.Columns["nama_pelanggan"].HeaderText = "Nama Pelanggan";
            dataGridView1.Columns["jenis_layanan"].HeaderText = "Jenis Layanan";
            dataGridView1.Columns["berat_kg"].HeaderText = "Berat (Kg)";
            dataGridView1.Columns["total_biaya"].HeaderText = "Total Biaya";
            dataGridView1.Columns["status_cucian"].HeaderText = "Status";

            dataGridView1.Columns["total_biaya"].DefaultCellStyle.Format = "N0";
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void ProsesStatusDanRingkasan(DataTable dt)
        {
            decimal totalPendapatan = 0;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;
                string status = row.Cells["status_cucian"].Value?.ToString() ?? "";

                if (status.Equals("Proses", StringComparison.OrdinalIgnoreCase))
                {
                    row.DefaultCellStyle.BackColor = Color.LightYellow;
                }
                else if (status.Equals("Selesai", StringComparison.OrdinalIgnoreCase))
                {
                    row.DefaultCellStyle.BackColor = Color.White;
                }
                if (row.Cells["total_biaya"].Value != null &&
                    decimal.TryParse(row.Cells["total_biaya"].Value.ToString(), out decimal biaya))
                {
                    totalPendapatan += biaya;
                }
            }
            int totalOrder = dt.Rows.Count;
            lblTotalOrder.Text = $"Total Order: {totalOrder} Data";
            lblTotalPendapatan.Text = $"Total Pendapatan: Rp {totalPendapatan.ToString("N0", new System.Globalization.CultureInfo("id-ID"))}";
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            tampil();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKodeOrder.Text) ||
                string.IsNullOrWhiteSpace(txtNamaPelanggan.Text) ||
                string.IsNullOrWhiteSpace(txtJenisLayanan.Text) ||
                string.IsNullOrWhiteSpace(txtBerat.Text) ||
                string.IsNullOrWhiteSpace(txtTotalBiaya.Text))
            {
                MessageBox.Show("Semua field wajib diisi !", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            bool isBeratValid = int.TryParse(txtBerat.Text.Trim(), out int berat);
            bool isBiayaValid = int.TryParse(txtTotalBiaya.Text.Trim(), out int totalBiaya);

            if (!isBeratValid || !isBiayaValid || berat <= 0 || totalBiaya <= 0)
            {
                MessageBox.Show("Berat dan total biaya harus berupa angka!!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (MySqlConnection koneksi = new MySqlConnection(konfigurasi))
            {
                try
                {
                    koneksi.Open();

                    string query = @"INSERT INTO tb_order_laundry (kode_order, nama_pelanggan, jenis_layanan, berat_kg, total_biaya, status_cucian) VALUES 
                            (@kode, @nama, @layanan, @berat, @biaya, 'Proses')";
                    using (MySqlCommand cmd = new MySqlCommand(query, koneksi))
                    {
                        cmd.Parameters.AddWithValue("@kode", txtKodeOrder.Text.Trim());
                        cmd.Parameters.AddWithValue("@nama", txtNamaPelanggan.Text.Trim());
                        cmd.Parameters.AddWithValue("@layanan", txtJenisLayanan.Text.Trim());
                        cmd.Parameters.AddWithValue("@berat", berat);
                        cmd.Parameters.AddWithValue("@biaya", totalBiaya);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Data order berhasil ditambahkan !", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    BersihkanInput();
                    tampil();
                }
                catch (MySqlException ex)
                {
                    if (ex.Number == 1062)
                    {
                        MessageBox.Show("Kode order sudah terdaftar !", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtKodeOrder.Focus();
                    }
                    else
                    {
                        MessageBox.Show("Terjadi kesalahan database: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Terjadi kesalahan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void BersihkanInput()
        {
            txtKodeOrder.Clear();
            txtNamaPelanggan.Clear();
            txtJenisLayanan.Clear();
            txtBerat.Clear();
            txtTotalBiaya.Clear();
            txtKodeOrder.Focus();
        }

        private void dataGridView1_Click(object sender, EventArgs e)
        {

        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (selectedIdOrder == 0)
            {
                MessageBox.Show("Pilih data order yang ingin dihapus terlebih dahulu!!",
                                "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult konfirmasi = MessageBox.Show(
                "Apakah Anda yakin ingin menghapus orderan ini ?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (konfirmasi == DialogResult.Yes)
            {
                using (MySqlConnection koneksi = new MySqlConnection(konfigurasi))
                {
                    try
                    {
                        koneksi.Open();
                        string query = "DELETE FROM tb_order_laundry WHERE id_order = @id";

                        using (MySqlCommand cmd = new MySqlCommand(query, koneksi))
                        {
                            cmd.Parameters.AddWithValue("@id", selectedIdOrder);
                            cmd.ExecuteNonQuery();
                        }
                        MessageBox.Show("Data order berhasil dihapus !",
                                        "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        selectedIdOrder = 0;
                        selectedKodeOrder = "";
                        BersihkanInput();
                        tampil();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Gagal menghapus data: " + ex.Message,
                                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                if (row.Cells["id_order"].Value != null &&
                    int.TryParse(row.Cells["id_order"].Value.ToString(), out int id))
                {
                    selectedIdOrder = id;
                    selectedKodeOrder = row.Cells["kode_order"].Value?.ToString() ?? "";

                    txtKodeOrder.Text = row.Cells["kode_order"].Value?.ToString() ?? "";
                    txtNamaPelanggan.Text = row.Cells["nama_pelanggan"].Value?.ToString() ?? "";
                    txtJenisLayanan.Text = row.Cells["jenis_layanan"].Value?.ToString() ?? "";
                    txtBerat.Text = row.Cells["berat_kg"].Value?.ToString() ?? "";
                    txtTotalBiaya.Text = row.Cells["total_biaya"].Value?.ToString() ?? "";
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnCari_Click(object sender, EventArgs e)
        {
            string keyword = txtCari.Text.Trim();

            using (MySqlConnection koneksi = new MySqlConnection(konfigurasi))
            {
                try
                {
                    koneksi.Open();
                    string query = @"SELECT id_order, kode_order, nama_pelanggan, jenis_layanan, berat_kg, total_biaya, status_cucian FROM tb_order_laundry WHERE nama_pelanggan LIKE @keyword OR kode_order LIKE @keyword ORDER BY id_order DESC";
                    using (MySqlCommand cmd = new MySqlCommand(query, koneksi))
                    {
                        cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                        MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dataGridView1.DataSource = dt;
                        ProsesStatusDanRingkasan(dt);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal mencari data: " + ex.Message,
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnRest_Click(object sender, EventArgs e)
        {
            txtCari.Clear();
            txtCari.Focus();
            tampil();
        }

        private void btnBersihkan_Click(object sender, EventArgs e)
        {    
            BersihkanInput();
            selectedIdOrder = 0;
            selectedKodeOrder = "";
            dataGridView1.ClearSelection();
            txtKodeOrder.Enabled = true;
        }

        private void s(object sender, EventArgs e)
        {

        }
    }
}