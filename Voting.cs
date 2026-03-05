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
using System.Windows.Forms.DataVisualization.Charting;

namespace PemilihanKetuaOsis
{
    public partial class Voting : Form
    {
        public Voting()
        {
            InitializeComponent();
        }

        private void clear()
        {
            cbCalon.Text = "";
            dtpWaktu.Value = DateTime.Now;
        }

        private void Calon()
        {

            using (SqlConnection conn = Koneksi.GetConnection())
            {
                string query = "SELECT IdCalon, NamaCalon FROM CalonKetua";

                SqlCommand cmd = new SqlCommand(query, Koneksi.GetConnection());
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                da.Fill(dt);
                cbCalon.DataSource = dt;
                cbCalon.DisplayMember = "NamaCalon";
                cbCalon.ValueMember = "IdCalon";
                cbCalon.SelectedIndex = -1;
            }

        }

        private bool validate()
        {
            errorProviderVoting.Clear();

            if (string.IsNullOrWhiteSpace(cbCalon.Text))
            {
                errorProviderVoting.SetError(cbCalon,"Nama Calon tidak boleh Kosong");
            }
            return true;
        }

        private void chart()
        {
            chart1.Series.Clear();
            Series seri = new Series("Ketua Osis");
            seri.ChartType = SeriesChartType.Column;

            chart1.Legends[0].Docking = Docking.Bottom;
            chart1.Legends[0].Alignment = StringAlignment.Center;

            // string query = "SELECT * FROM Voting";
            string query = "SELECT  c.NamaCalon, COUNT(v.IdCalon) AS JumlahVoting FROM Voting v JOIN CalonKetua c ON v.IdCalon = c.IdCalon GROUP BY c.NamaCalon";

            using (SqlConnection conn = Koneksi.GetConnection())
            { 
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                { 
                    string calon = dr["JumlahVoting"].ToString();
                    string voting = dr["NamaCalon"].ToString();
                    seri.Points.AddXY(voting,calon);
                }
                chart1.Series.Add(seri);
                seri.Label = "#VALX : #VAL";
                seri.IsValueShownAsLabel = true;
            }
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (!validate())
            {
                return;
            }


            using (SqlConnection conn = Koneksi.GetConnection())
            {
                string query = "INSERT INTO Voting (IdCalon, Waktu)" +
                    "VALUES (@IdCalon, @Waktu)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdCalon", cbCalon.SelectedValue);
                cmd.Parameters.AddWithValue("@Waktu", dtpWaktu.Value);

                conn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Berhasil Menyimpan Data");
            }
            chart();
            clear();
        }

        private void Voting_Load(object sender, EventArgs e)
        {
            Calon();
            chart();
        }

        private void btnKembali_Click(object sender, EventArgs e)
        {
            new Dasboard().Show();
            this.Hide();
        }
    }
}
