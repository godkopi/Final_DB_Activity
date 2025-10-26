using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp4
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void toolStripComboBox1_Click(object sender, EventArgs e)
        {

        }

        private void reservationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReservationForm resform = new ReservationForm();
            resform.MdiParent = this;
            resform.Show();
        }

        private void viewRecordsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Records recform = new Records();
            recform.MdiParent = this;
            recform.Show();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
