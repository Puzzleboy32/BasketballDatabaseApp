namespace BasketballDatabaseApp
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            btnTeams = new Button();
            btnPlayers = new Button();
            btnGames = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(313, 59);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(145, 15);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Basketball Database Menu";
            // 
            // btnTeams
            // 
            btnTeams.Location = new Point(182, 113);
            btnTeams.Name = "btnTeams";
            btnTeams.Size = new Size(104, 23);
            btnTeams.TabIndex = 1;
            btnTeams.Text = "View Teams";
            btnTeams.UseVisualStyleBackColor = true;
            btnTeams.Click += btnTeams_Click;
            // 
            // btnPlayers
            // 
            btnPlayers.Location = new Point(336, 113);
            btnPlayers.Name = "btnPlayers";
            btnPlayers.Size = new Size(104, 23);
            btnPlayers.TabIndex = 2;
            btnPlayers.Text = "View Players";
            btnPlayers.UseVisualStyleBackColor = true;
            btnPlayers.Click += btnPlayers_Click;
            // 
            // btnGames
            // 
            btnGames.Location = new Point(497, 113);
            btnGames.Name = "btnGames";
            btnGames.Size = new Size(104, 23);
            btnGames.TabIndex = 3;
            btnGames.Text = "View Games";
            btnGames.UseVisualStyleBackColor = true;
            btnGames.Click += btnGames_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnGames);
            Controls.Add(btnPlayers);
            Controls.Add(btnTeams);
            Controls.Add(lblTitle);
            Name = "MainForm";
            Text = "Basketball Database App";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Button btnTeams;
        private Button btnPlayers;
        private Button btnGames;
    }
}
