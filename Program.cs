using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace REMEDIAL2_DESKTOP_XII_242507009_Fidafatah
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}

/*private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
{
    // Pastikan yang diklik adalah baris data, bukan header kolom
    if (e.RowIndex >= 0)
    {
        DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

        // 1. Simpan id_order dan kode_order ke variabel penampung (untuk hapus/update)
        if (row.Cells["id_order"].Value != null &&
            int.TryParse(row.Cells["id_order"].Value.ToString(), out int id))
        {
            selectedIdOrder = id;
            selectedKodeOrder = row.Cells["kode_order"].Value?.ToString() ?? "";
        }

        // 2. Masukkan seluruh data baris ke masing-masing TextBox
        txtKodeOrder.Text = row.Cells["kode_order"].Value?.ToString() ?? "";
        txtNamaPelanggan.Text = row.Cells["nama_pelanggan"].Value?.ToString() ?? "";
        txtJenisLayanan.Text = row.Cells["jenis_layanan"].Value?.ToString() ?? "";
        txtBerat.Text = row.Cells["berat_kg"].Value?.ToString() ?? "";
        txtTotalBiaya.Text = row.Cells["total_biaya"].Value?.ToString() ?? "";

        // Opsional: Kunci txtKodeOrder agar tidak diubah saat mengedit data
        // txtKodeOrder.Enabled = false;
    }
}
*/

