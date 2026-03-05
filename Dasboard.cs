using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PemilihanKetuaOsis
{
    public partial class Dasboard : Form
    {
        public Dasboard()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            new Calon().Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            new Voting().Show();
            this.Hide();
        }
    }
}
