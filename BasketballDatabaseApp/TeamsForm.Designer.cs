namespace BasketballDatabaseApp
{
    partial class TeamsForm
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
            lblTeams = new Label();
            dgvTeams = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvTeams).BeginInit();
            SuspendLayout();
            // 
            // lblTeams
            // 
            lblTeams.AutoSize = true;
            lblTeams.Location = new Point(345, 55);
            lblTeams.Name = "lblTeams";
            lblTeams.Size = new Size(72, 15);
            lblTeams.TabIndex = 0;
            lblTeams.Text = "Teams Table";
            // 
            // dgvTeams
            // 
            dgvTeams.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTeams.Location = new Point(123, 96);
            dgvTeams.Name = "dgvTeams";
            dgvTeams.Size = new Size(521, 287);
            dgvTeams.TabIndex = 1;
            // 
            // TeamsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvTeams);
            Controls.Add(lblTeams);
            Name = "TeamsForm";
            Text = "TeamsForm";
            Load += TeamsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTeams).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTeams;
        private DataGridView dgvTeams;
    }
}