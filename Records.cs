using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace WinFormsApp4
{
    public partial class Records : Form
    {
        string[] event_name = { "Basketball Live", "News and Others", "Entertainment",
         "Car shows", "Seminar and Workshop","Training"};
        int[] ticket_price = { 400, 600, 300 };
        public Records()
        {
            InitializeComponent();
        }

        public void loadrec()
        {
            //1. Declaration
            string dbConnect = "server= 127.0.0.1; database=finalsdb; uid=root";
            MySqlConnection conn = new MySqlConnection(dbConnect);
            MySqlCommand sqlcmd = new MySqlCommand();
            MySqlDataAdapter sqlDa = new MySqlDataAdapter();
            DataSet sqlDS = new DataSet();

            //2. Open connection
            conn.Open();

            //3. SQL Command
            sqlcmd.CommandText = $"SELECT * FROM ticket";
            sqlcmd.CommandType = System.Data.CommandType.Text;
            sqlcmd.Connection = conn;

            //4. Execute Command
            sqlDa.SelectCommand = sqlcmd;
            //4.1 Fetch Data
            sqlDa.Fill(sqlDS, "recordsfetch");
            dataGridView1.DataSource = sqlDS;
            dataGridView1.DataMember = "recordsfetch";
            //5. Close Connection
            conn.Close();
        }
        private void Records_Load(object sender, EventArgs e)
        {
            loadrec();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string searchValue = txt_search.Text;

            if (txt_search.Text == "")
            {
                MessageBox.Show("Please fill up all the fields", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //1. Declaration
            string dbConnect = "server= 127.0.0.1; database=finalsdb; uid=root";
            MySqlConnection conn = new MySqlConnection(dbConnect);
            MySqlCommand sqlcmd = new MySqlCommand();
            MySqlDataReader sqlDR;


            //2. Open connection
            conn.Open();

            //3. SQL Command
            sqlcmd.CommandText = $"SELECT * FROM ticket WHERE Customer_Name LIKE '%{searchValue}%' OR Trans_No = '{searchValue}'";
            sqlcmd.CommandType = System.Data.CommandType.Text;
            sqlcmd.Connection = conn;
            //4. Execute Command
            sqlDR = sqlcmd.ExecuteReader();
            sqlDR.Read();
            if (sqlDR.HasRows)
            {
                txt_trans.Text = sqlDR[0].ToString();
                txt_name.Text = sqlDR["Customer_Name"].ToString();
                txt_ad.Text = sqlDR[2].ToString();
                cb_event.Text = sqlDR[3].ToString();
                nm_tick.Text = sqlDR[4].ToString();
                cb_class.Text = sqlDR[5].ToString();
                txt_no.Text = sqlDR[6].ToString();
                txt_emailad.Text = sqlDR[7].ToString();
            }
            else
            {
                MessageBox.Show("No Record Found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        public void updaterecords()
        {
            if (txt_search.Text == "")
            {
                MessageBox.Show("Please fill up all the fields", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            String transno = txt_trans.Text;
            String name = txt_name.Text;
            String address = txt_ad.Text;
            String eventname = cb_event.SelectedItem.ToString();
            String notickets = nm_tick.Value.ToString();
            String ticketclass = cb_class.SelectedItem.ToString();
            String contact = txt_no.Text;
            String email = txt_emailad.Text;

            double total = int.Parse(notickets) * ticket_price[cb_class.SelectedIndex];

            String totalamount = total.ToString("F2");

            if (name == "" || address == "" || contact == "" || email == "")
            {
                MessageBox.Show("Please fill up all the fields", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!contact.All(char.IsDigit) || contact.Length < 11)
            {
                MessageBox.Show("Please enter a valid contact number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (notickets == "0")
            {
                MessageBox.Show("Please select number of tickets", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            //1. Declaration
            string dbConnect = "server= 127.0.0.1; database=finalsdb; uid=root";
            MySqlConnection conn = new MySqlConnection(dbConnect);
            MySqlCommand sqlcmd = new MySqlCommand();

            //2. Open connection
            conn.Open();

            //3. SQL Command
            if (cb_del.Checked)
            {
                sqlcmd.CommandText = $"DELETE FROM TICKET WHERE Trans_No = '{transno}'";
                sqlcmd.CommandType = System.Data.CommandType.Text;
                sqlcmd.Connection = conn;

                //4. Execute Command
                sqlcmd.ExecuteNonQuery();

                //5. Close Connection
                conn.Close();

                MessageBox.Show("Record Successfully Deleted", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);

                cb_del.Checked = false;
            }
            else
            {
                sqlcmd.CommandText = $"UPDATE ticket SET Customer_Name='{name}', Address ='{address}',Event_Name ='{eventname}',No_Tickets='{notickets}',Ticket_Class ='{ticketclass}',Contact_No='{contact}',Email_Add='{email}',Total = '{totalamount}'" +
                 $"WHERE Trans_NO = '{transno}'";
                sqlcmd.CommandType = System.Data.CommandType.Text;
                sqlcmd.Connection = conn;

                //4. Execute Command
                sqlcmd.ExecuteNonQuery();

                //5. Close Connection
                conn.Close();

                MessageBox.Show("Record Successfully Updated!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }


        }

        private void button2_Click(object sender, EventArgs e)
        {
            updaterecords();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            loadrec();
        }
    }
}
