using System;
using System.Windows.Forms;
namespace BasketballDatabaseApp
{
    // This is the main menu form of the application
    // It is the first screen the user will see
    public partial class MainForm : Form
    {
        // Constructor - runs when the form is created
        public MainForm()
        {
            // Loads all buttons and controls from the designer
            InitializeComponent();
        }
        // This runs when the "View Teams" button is clicked
        private void btnTeams_Click(object sender, EventArgs e)
        {
            // Create a new TeamsForm object
            TeamsForm teamsForm = new TeamsForm();

            // Show the TeamsForm to the user
            teamsForm.Show();
        }
        // This runs when the "View Players" button is clicked
        private void btnPlayers_Click(object sender, EventArgs e)
        {
            // Create a new PlayersForm object
            PlayersForm playersForm = new PlayersForm();

            // Show the PlayersForm to the user
            playersForm.Show();
        }
        // This runs when the "View Games" button is clicked
        private void btnGames_Click(object sender, EventArgs e)
        {
            // Create a new GamesForm object
            GamesForm gamesForm = new GamesForm();

            // Show the GamesForm to the user
            gamesForm.Show();
        }
    }
}
