using MySql.Data.MySqlClient;
namespace WinFormsApp4
{
    public partial class ReservationForm : Form
    {
        string[] event_name = { "Basketball Live", "News and Others", "Entertainment",
         "Car shows", "Seminar and Workshop","Training"};
        int[] ticket_price = { 400, 600, 300 };


        public ReservationForm()
        {
            InitializeComponent();
            cb_event.SelectedIndex = 0;
            cb_class.SelectedIndex = 0;
        }

        private void btn_submit_Click(object sender, EventArgs e)
        {
            String name = txt_name.Text;
            String address = txt_ad.Text;
            String eventname = cb_event.SelectedItem.ToString();
            String notickets = nm_tick.Value.ToString();
            String ticketclass = cb_class.SelectedItem.ToString();
            String contact = txt_no.Text;
            String email = txt_emailad.Text;

            double total = int.Parse(notickets) * ticket_price[cb_class.SelectedIndex];

            String totalamount = total.ToString("F2");

            txt_total.Text = totalamount;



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
            sqlcmd.CommandText = $"INSERT INTO ticket(Customer_Name, Address, Event_Name, No_Tickets, Ticket_Class, Contact_No,Email_Add,Total) " +
                $"VALUES('{name}','{address}','{eventname}','{notickets}','{ticketclass}','{contact}','{email}','{totalamount}')";
            sqlcmd.CommandType = System.Data.CommandType.Text;
            sqlcmd.Connection = conn;

            //4. Execute Command
            sqlcmd.ExecuteNonQuery();

            //5. Close Connection
            conn.Close();

            MessageBox.Show("Successfully added");
        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            //clear
            txt_total.Clear();
            txt_name.Clear();
            txt_ad.Clear();
            txt_no.Clear();
            txt_emailad.Clear();
            cb_event.SelectedIndex = 0;
            cb_class.SelectedIndex = 0;
            nm_tick.Value = 0;
        }
    }
}
