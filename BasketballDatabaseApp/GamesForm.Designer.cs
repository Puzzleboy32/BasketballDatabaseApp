namespace BasketballDatabaseApp
{
    partial class GamesForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblGames = new Label();
            dgvGames = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvGames).BeginInit();
            SuspendLayout();
            // 
            // lblGames
            // 
            lblGames.AutoSize = true;
            lblGames.Location = new Point(337, 57);
            lblGames.Name = "lblGames";
            lblGames.Size = new Size(74, 15);
            lblGames.TabIndex = 0;
            lblGames.Text = "Games Table";
            // 
            // dgvGames
            // 
            dgvGames.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGames.Location = new Point(119, 109);
            dgvGames.Name = "dgvGames";
            dgvGames.Size = new Size(556, 306);
            dgvGames.TabIndex = 1;
            // 
            // GamesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvGames);
            Controls.Add(lblGames);
            Name = "GamesForm";
            Text = "GamesForm";
            Load += GamesForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvGames).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblGames;
        private DataGridView dgvGames;
    }
}