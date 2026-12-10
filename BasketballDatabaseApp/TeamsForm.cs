using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BasketballDatabaseApp
{
    
    public partial class TeamsForm : Form
    {
        // Constructor - runs when the form is created
        public TeamsForm()
        {
            InitializeComponent();
        }
        // This method runs when the form loads
        private void TeamsForm_Load(object sender, EventArgs e)
        {
            // This is the connection string to my database
            // It tells the program where the database file is which where is my file path
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\lhill\source\repos\BasketballDatabaseApp\BasketballDatabaseApp\BasketballDB.mdf;Integrated Security=True";

            // Create a connection to the database - NOTE: I had to install Microsoft.data.sqlClient
            SqlConnection connection = new SqlConnection(connectionString);

            // This is the SQL query I want to run
            // It gets all the data from the teams table
            string query = "SELECT * FROM Teams";

            // This adapter runs the query and gets the data
            SqlDataAdapter adapter = new SqlDataAdapter(query, connection);

            //This creates a table in memory to hold the data
            DataTable table = new DataTable();

            //Fill the table with data from the database
            adapter.Fill(table);

            // Show the data inside the DataGridView on the form 
            dgvTeams.DataSource = table;
            
        }
    }
}
