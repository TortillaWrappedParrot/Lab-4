namespace Lab_4.Forms
{
    partial class AdminDashboard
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
            clientDashboard = new Button();
            trendShowcase = new ListBox();
            generateTrendsButton = new Button();
            trendLabel = new Label();
            generateUsersButton = new Button();
            userAmount = new TextBox();
            movieAmount = new TextBox();
            amountLabel = new Label();
            label1 = new Label();
            monthLabel = new Label();
            monthAmount = new TextBox();
            adminError = new Label();
            label2 = new Label();
            trendMonthAmount = new TextBox();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // clientDashboard
            // 
            clientDashboard.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            clientDashboard.Location = new Point(683, 428);
            clientDashboard.Name = "clientDashboard";
            clientDashboard.Size = new Size(171, 33);
            clientDashboard.TabIndex = 0;
            clientDashboard.Text = "Client Dashboard";
            clientDashboard.UseVisualStyleBackColor = true;
            clientDashboard.Click += clientDashboard_Click;
            // 
            // trendShowcase
            // 
            trendShowcase.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            trendShowcase.FormattingEnabled = true;
            trendShowcase.Location = new Point(146, 37);
            trendShowcase.Name = "trendShowcase";
            trendShowcase.Size = new Size(545, 364);
            trendShowcase.TabIndex = 1;
            // 
            // generateTrendsButton
            // 
            generateTrendsButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            generateTrendsButton.Location = new Point(697, 59);
            generateTrendsButton.Name = "generateTrendsButton";
            generateTrendsButton.Size = new Size(157, 23);
            generateTrendsButton.TabIndex = 2;
            generateTrendsButton.Text = "Generate Trends";
            generateTrendsButton.UseVisualStyleBackColor = true;
            generateTrendsButton.Click += generateTrendsButton_Click;
            // 
            // trendLabel
            // 
            trendLabel.AutoSize = true;
            trendLabel.Location = new Point(146, 19);
            trendLabel.Name = "trendLabel";
            trendLabel.Size = new Size(41, 15);
            trendLabel.TabIndex = 3;
            trendLabel.Text = "Trends";
            // 
            // generateUsersButton
            // 
            generateUsersButton.Location = new Point(12, 147);
            generateUsersButton.Name = "generateUsersButton";
            generateUsersButton.Size = new Size(128, 23);
            generateUsersButton.TabIndex = 4;
            generateUsersButton.Text = "Generate Users";
            generateUsersButton.UseVisualStyleBackColor = true;
            generateUsersButton.Click += generateUsersButton_Click;
            // 
            // userAmount
            // 
            userAmount.Location = new Point(12, 27);
            userAmount.Name = "userAmount";
            userAmount.Size = new Size(128, 23);
            userAmount.TabIndex = 5;
            // 
            // movieAmount
            // 
            movieAmount.Location = new Point(12, 74);
            movieAmount.Name = "movieAmount";
            movieAmount.Size = new Size(128, 23);
            movieAmount.TabIndex = 6;
            // 
            // amountLabel
            // 
            amountLabel.AutoSize = true;
            amountLabel.Location = new Point(12, 13);
            amountLabel.Name = "amountLabel";
            amountLabel.Size = new Size(96, 15);
            amountLabel.TabIndex = 7;
            amountLabel.Text = "Amount of Users";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 56);
            label1.Name = "label1";
            label1.Size = new Size(106, 15);
            label1.TabIndex = 8;
            label1.Text = "Amount of Movies";
            // 
            // monthLabel
            // 
            monthLabel.AutoSize = true;
            monthLabel.Location = new Point(12, 100);
            monthLabel.Name = "monthLabel";
            monthLabel.Size = new Size(124, 15);
            monthLabel.TabIndex = 10;
            monthLabel.Text = "Max Months Watched";
            // 
            // monthAmount
            // 
            monthAmount.Location = new Point(12, 118);
            monthAmount.Name = "monthAmount";
            monthAmount.Size = new Size(128, 23);
            monthAmount.TabIndex = 9;
            // 
            // adminError
            // 
            adminError.AutoSize = true;
            adminError.ForeColor = Color.Crimson;
            adminError.Location = new Point(146, 404);
            adminError.Name = "adminError";
            adminError.Size = new Size(73, 15);
            adminError.TabIndex = 11;
            adminError.Text = "Error Display";
            adminError.Visible = false;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Location = new Point(697, 8);
            label2.Name = "label2";
            label2.Size = new Size(154, 15);
            label2.TabIndex = 12;
            label2.Text = "Max Month Search Amount";
            // 
            // trendMonthAmount
            // 
            trendMonthAmount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            trendMonthAmount.Location = new Point(697, 30);
            trendMonthAmount.Name = "trendMonthAmount";
            trendMonthAmount.Size = new Size(154, 23);
            trendMonthAmount.TabIndex = 13;
            // 
            // panel1
            // 
            panel1.Controls.Add(trendMonthAmount);
            panel1.Controls.Add(userAmount);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(amountLabel);
            panel1.Controls.Add(adminError);
            panel1.Controls.Add(trendShowcase);
            panel1.Controls.Add(monthLabel);
            panel1.Controls.Add(clientDashboard);
            panel1.Controls.Add(monthAmount);
            panel1.Controls.Add(generateTrendsButton);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(trendLabel);
            panel1.Controls.Add(movieAmount);
            panel1.Controls.Add(generateUsersButton);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(854, 461);
            panel1.TabIndex = 14;
            // 
            // AdminDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(854, 461);
            Controls.Add(panel1);
            MinimumSize = new Size(870, 500);
            Name = "AdminDashboard";
            Text = "CineTrend Admin Dashboard";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button clientDashboard;
        private ListBox trendShowcase;
        private Button generateTrendsButton;
        private Label trendLabel;
        private Button generateUsersButton;
        private TextBox userAmount;
        private TextBox movieAmount;
        private Label amountLabel;
        private Label label1;
        private Label monthLabel;
        private TextBox monthAmount;
        private Label adminError;
        private Label label2;
        private TextBox trendMonthAmount;
        private Panel panel1;
    }
}