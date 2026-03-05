using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace PemilihanKetuaOsis
{
    public partial class Calon : Form
    {
        string imageLok = "";
        public Calon()
        {
            InitializeComponent();
        }

        private void btnFoto_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "JPG Files (*.jpg)|*.jpg|PNG Files (*.png)|*.png|All Files (.)|.";

            if (ofd.ShowDialog() == DialogResult.OK)
            { 
                imageLok=ofd.FileName;
                pbFoto.ImageLocation = imageLok;
            }
        }

        private bool validate()
        {
            errorProviderCalon.Clear();
            if (string.IsNullOrWhiteSpace(txtNama.Text))
            {
                errorProviderCalon.SetError(txtNama,"Nama Dilarang Kosong");
                return false;
            }
            if (string.IsNullOrWhiteSpace(cbKelas.Text))
            {
                errorProviderCalon.SetError(cbKelas, "Kelas Dilarang Kosong");
                return false;
            }
            if (string.IsNullOrWhiteSpace(cbJurusan.Text))
            {
                errorProviderCalon.SetError(cbJurusan, "Jurusan Dilarang Kosong");
                return false;
            }
            return true;
        }

        private void clear()
        {
            txtNama.Text = "";
            cbKelas.Text = "";
            cbJurusan.Text = "";
            rtbVisi.Text = "";
            pbFoto.ImageLocation = "";
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (!validate())
            {
                return;
            }
            using (SqlConnection conn = Koneksi.GetConnection())
            {
                string query = "INSERT INTO CalonKetua (NamaCalon, Kelas, Jurusan, VisiMisi, Foto)" +
                    "VALUES (@NamaCalon, @Kelas, @Jurusan, @VisiMisi, @Foto)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@NamaCalon",txtNama.Text);
                cmd.Parameters.AddWithValue("@Kelas", cbKelas.Text);
                cmd.Parameters.AddWithValue("@Jurusan", cbJurusan.Text);
                cmd.Parameters.AddWithValue("@VisiMisi", rtbVisi.Text);
                cmd.Parameters.AddWithValue("@Foto", imageLok);

                conn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Berhasil Menyimpan Data");
            }
            clear();
        }

        private void btnKembali_Click(object sender, EventArgs e)
        {
            new Dasboard().Show();
            this.Hide();
        }
    }
}
