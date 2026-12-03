namespace Lab_4
{
    partial class ClientDashboard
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

        private void InitializeComponents()
        {

        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            keywordFilter = new TextBox();
            label1 = new Label();
            searchButton = new Button();
            label2 = new Label();
            titleLabel = new Label();
            titleFilter = new TextBox();
            directorFilter = new TextBox();
            authorLabel = new Label();
            releaseYearFilter = new TextBox();
            releaseYearLabel = new Label();
            genreFilter = new TextBox();
            genreLabel = new Label();
            signOutButton = new Button();
            getRecomendedFilter = new Button();
            clientError = new Label();
            adminDashboard = new Button();
            movieDescription = new Label();
            movieDisplay = new ListBox();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // keywordFilter
            // 
            keywordFilter.Location = new Point(161, 99);
            keywordFilter.Name = "keywordFilter";
            keywordFilter.Size = new Size(359, 23);
            keywordFilter.TabIndex = 1;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Location = new Point(164, 75);
            label1.Name = "label1";
            label1.Size = new Size(162, 15);
            label1.TabIndex = 2;
            label1.Text = "Keyword Search (Description)";
            // 
            // searchButton
            // 
            searchButton.Location = new Point(526, 98);
            searchButton.Name = "searchButton";
            searchButton.Size = new Size(64, 23);
            searchButton.TabIndex = 3;
            searchButton.Text = "Search";
            searchButton.UseVisualStyleBackColor = true;
            searchButton.Click += SearchButton_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 128);
            label2.Name = "label2";
            label2.Size = new Size(0, 15);
            label2.TabIndex = 4;
            // 
            // titleLabel
            // 
            titleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(58, 75);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(29, 15);
            titleLabel.TabIndex = 6;
            titleLabel.Text = "Title";
            // 
            // titleFilter
            // 
            titleFilter.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            titleFilter.Location = new Point(25, 93);
            titleFilter.Name = "titleFilter";
            titleFilter.Size = new Size(100, 23);
            titleFilter.TabIndex = 7;
            // 
            // directorFilter
            // 
            directorFilter.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            directorFilter.Location = new Point(25, 139);
            directorFilter.Name = "directorFilter";
            directorFilter.Size = new Size(100, 23);
            directorFilter.TabIndex = 9;
            // 
            // authorLabel
            // 
            authorLabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            authorLabel.AutoSize = true;
            authorLabel.Location = new Point(52, 121);
            authorLabel.Name = "authorLabel";
            authorLabel.Size = new Size(49, 15);
            authorLabel.TabIndex = 8;
            authorLabel.Text = "Director";
            // 
            // releaseYearFilter
            // 
            releaseYearFilter.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            releaseYearFilter.Location = new Point(25, 187);
            releaseYearFilter.Name = "releaseYearFilter";
            releaseYearFilter.Size = new Size(100, 23);
            releaseYearFilter.TabIndex = 11;
            // 
            // releaseYearLabel
            // 
            releaseYearLabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            releaseYearLabel.AutoSize = true;
            releaseYearLabel.Location = new Point(39, 169);
            releaseYearLabel.Name = "releaseYearLabel";
            releaseYearLabel.Size = new Size(71, 15);
            releaseYearLabel.TabIndex = 10;
            releaseYearLabel.Text = "Release Year";
            // 
            // genreFilter
            // 
            genreFilter.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            genreFilter.Location = new Point(25, 235);
            genreFilter.Name = "genreFilter";
            genreFilter.Size = new Size(100, 23);
            genreFilter.TabIndex = 13;
            // 
            // genreLabel
            // 
            genreLabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            genreLabel.AutoSize = true;
            genreLabel.Location = new Point(52, 217);
            genreLabel.Name = "genreLabel";
            genreLabel.Size = new Size(38, 15);
            genreLabel.TabIndex = 12;
            genreLabel.Text = "Genre";
            // 
            // signOutButton
            // 
            signOutButton.Location = new Point(12, 12);
            signOutButton.Name = "signOutButton";
            signOutButton.Size = new Size(75, 23);
            signOutButton.TabIndex = 15;
            signOutButton.Text = "Sign Out";
            signOutButton.UseVisualStyleBackColor = true;
            signOutButton.Click += signOutButton_Click;
            // 
            // getRecomendedFilter
            // 
            getRecomendedFilter.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            getRecomendedFilter.Location = new Point(596, 99);
            getRecomendedFilter.Name = "getRecomendedFilter";
            getRecomendedFilter.Size = new Size(153, 23);
            getRecomendedFilter.TabIndex = 17;
            getRecomendedFilter.Text = "Get Recomended Movies";
            getRecomendedFilter.UseVisualStyleBackColor = true;
            getRecomendedFilter.Click += getRecomendedFilter_Click;
            // 
            // clientError
            // 
            clientError.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            clientError.AutoSize = true;
            clientError.ForeColor = Color.Crimson;
            clientError.Location = new Point(149, 425);
            clientError.Name = "clientError";
            clientError.Size = new Size(73, 15);
            clientError.TabIndex = 18;
            clientError.Text = "Error Display";
            clientError.Visible = false;
            // 
            // adminDashboard
            // 
            adminDashboard.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            adminDashboard.Enabled = false;
            adminDashboard.Location = new Point(945, 428);
            adminDashboard.Name = "adminDashboard";
            adminDashboard.Size = new Size(171, 33);
            adminDashboard.TabIndex = 16;
            adminDashboard.Text = "Admin Dashboard";
            adminDashboard.UseVisualStyleBackColor = true;
            adminDashboard.Visible = false;
            adminDashboard.Click += adminDashboard_Click;
            // 
            // movieDescription
            // 
            movieDescription.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            movieDescription.Location = new Point(779, 136);
            movieDescription.Name = "movieDescription";
            movieDescription.Size = new Size(316, 289);
            movieDescription.TabIndex = 20;
            movieDescription.Text = "The quick brown fox jumped over the lazy dog. Quartz of black sphinx, judge my vow.";
            // 
            // movieDisplay
            // 
            movieDisplay.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            movieDisplay.FormattingEnabled = true;
            movieDisplay.Location = new Point(149, 136);
            movieDisplay.Name = "movieDisplay";
            movieDisplay.Size = new Size(624, 289);
            movieDisplay.TabIndex = 19;
            movieDisplay.SelectedIndexChanged += movieDisplay_SelectedIndexChanged;
            // 
            // panel1
            // 
            panel1.Controls.Add(movieDescription);
            panel1.Controls.Add(clientError);
            panel1.Controls.Add(movieDisplay);
            panel1.Controls.Add(adminDashboard);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1116, 461);
            panel1.TabIndex = 21;
            // 
            // ClientDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1116, 461);
            Controls.Add(getRecomendedFilter);
            Controls.Add(signOutButton);
            Controls.Add(genreFilter);
            Controls.Add(genreLabel);
            Controls.Add(releaseYearFilter);
            Controls.Add(releaseYearLabel);
            Controls.Add(directorFilter);
            Controls.Add(authorLabel);
            Controls.Add(titleFilter);
            Controls.Add(titleLabel);
            Controls.Add(label2);
            Controls.Add(searchButton);
            Controls.Add(label1);
            Controls.Add(keywordFilter);
            Controls.Add(panel1);
            MinimumSize = new Size(1130, 500);
            Name = "ClientDashboard";
            Text = "CineTrend Client Dashboard";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox keywordFilter;
        private Label label1;
        private Button searchButton;
        private Label label2;
        private Label titleLabel;
        private TextBox titleFilter;
        private TextBox directorFilter;
        private Label authorLabel;
        private TextBox releaseYearFilter;
        private Label releaseYearLabel;
        private TextBox genreFilter;
        private Label genreLabel;
        private Button signOutButton;
        private Button getRecomendedFilter;
        private Label clientError;
        private Button adminDashboard;
        private Label movieDescription;
        private ListBox movieDisplay;
        private Panel panel1;
    }
}