namespace Lab_4
{
    partial class Login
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
            LoginButton = new Button();
            usernameText = new TextBox();
            UsernameLabel = new Label();
            passwordText = new TextBox();
            label2 = new Label();
            loginError = new Label();
            label1 = new Label();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // LoginButton
            // 
            LoginButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            LoginButton.Location = new Point(0, 126);
            LoginButton.Name = "LoginButton";
            LoginButton.Size = new Size(373, 45);
            LoginButton.TabIndex = 0;
            LoginButton.Text = "Login";
            LoginButton.UseVisualStyleBackColor = true;
            LoginButton.Click += LoginButton_Click;
            // 
            // usernameText
            // 
            usernameText.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            usernameText.Location = new Point(0, 18);
            usernameText.MaxLength = 50;
            usernameText.Name = "usernameText";
            usernameText.PlaceholderText = "Enter Username";
            usernameText.Size = new Size(373, 23);
            usernameText.TabIndex = 2;
            // 
            // UsernameLabel
            // 
            UsernameLabel.AutoSize = true;
            UsernameLabel.Dock = DockStyle.Fill;
            UsernameLabel.Location = new Point(0, 0);
            UsernameLabel.Name = "UsernameLabel";
            UsernameLabel.Size = new Size(60, 15);
            UsernameLabel.TabIndex = 1;
            UsernameLabel.Text = "Username";
            // 
            // passwordText
            // 
            passwordText.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            passwordText.Location = new Point(0, 62);
            passwordText.MaxLength = 50;
            passwordText.Name = "passwordText";
            passwordText.PasswordChar = '*';
            passwordText.PlaceholderText = "Enter Password";
            passwordText.Size = new Size(373, 23);
            passwordText.TabIndex = 4;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Location = new Point(0, 44);
            label2.Name = "label2";
            label2.Size = new Size(57, 15);
            label2.TabIndex = 3;
            label2.Text = "Password";
            // 
            // loginError
            // 
            loginError.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            loginError.AutoSize = true;
            loginError.ForeColor = Color.Crimson;
            loginError.Location = new Point(0, 99);
            loginError.Name = "loginError";
            loginError.Size = new Size(73, 15);
            loginError.TabIndex = 5;
            loginError.Text = "Error Display";
            loginError.Visible = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(281, 328);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 7;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(UsernameLabel);
            panel1.Controls.Add(LoginButton);
            panel1.Controls.Add(loginError);
            panel1.Controls.Add(usernameText);
            panel1.Controls.Add(passwordText);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(41, 33);
            panel1.Name = "panel1";
            panel1.Size = new Size(378, 184);
            panel1.TabIndex = 8;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 262);
            Controls.Add(label1);
            Controls.Add(panel1);
            MinimumSize = new Size(500, 300);
            Name = "Login";
            Text = "CineTrend";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button LoginButton;
        private TextBox usernameText;
        private Label UsernameLabel;
        private TextBox passwordText;
        private Label label2;
        private Label loginError;
        private Label label1;
        private Panel panel1;
    }
}
