namespace Lab_4.Forms
{
    partial class Unittester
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
            startTestButton = new Button();
            testAmountInput = new TextBox();
            testAmountLabel = new Label();
            progressBar1 = new ProgressBar();
            resultsLabel = new Label();
            listBox1 = new ListBox();
            unittestError = new Label();
            panel1 = new Panel();
            panel2 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // startTestButton
            // 
            startTestButton.Location = new Point(20, 59);
            startTestButton.Name = "startTestButton";
            startTestButton.Size = new Size(100, 23);
            startTestButton.TabIndex = 0;
            startTestButton.Text = "Start Test";
            startTestButton.UseVisualStyleBackColor = true;
            startTestButton.Click += button1_Click;
            // 
            // testAmountInput
            // 
            testAmountInput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            testAmountInput.Location = new Point(20, 30);
            testAmountInput.Name = "testAmountInput";
            testAmountInput.Size = new Size(100, 23);
            testAmountInput.TabIndex = 1;
            // 
            // testAmountLabel
            // 
            testAmountLabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            testAmountLabel.AutoSize = true;
            testAmountLabel.Location = new Point(20, 12);
            testAmountLabel.Name = "testAmountLabel";
            testAmountLabel.Size = new Size(93, 15);
            testAmountLabel.TabIndex = 2;
            testAmountLabel.Text = "Amount of Tests";
            // 
            // progressBar1
            // 
            progressBar1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            progressBar1.Location = new Point(20, 103);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(105, 22);
            progressBar1.TabIndex = 3;
            progressBar1.Visible = false;
            // 
            // resultsLabel
            // 
            resultsLabel.AutoSize = true;
            resultsLabel.Dock = DockStyle.Top;
            resultsLabel.Location = new Point(0, 0);
            resultsLabel.Name = "resultsLabel";
            resultsLabel.Size = new Size(44, 15);
            resultsLabel.TabIndex = 4;
            resultsLabel.Text = "Results";
            // 
            // listBox1
            // 
            listBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            listBox1.FormattingEnabled = true;
            listBox1.Items.AddRange(new object[] { "Run tests for results." });
            listBox1.Location = new Point(0, 30);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(274, 94);
            listBox1.TabIndex = 5;
            // 
            // unittestError
            // 
            unittestError.AutoSize = true;
            unittestError.Dock = DockStyle.Top;
            unittestError.ForeColor = Color.Crimson;
            unittestError.Location = new Point(0, 15);
            unittestError.Name = "unittestError";
            unittestError.Size = new Size(80, 15);
            unittestError.TabIndex = 6;
            unittestError.Text = "Example Error";
            unittestError.Visible = false;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(unittestError);
            panel1.Controls.Add(listBox1);
            panel1.Controls.Add(resultsLabel);
            panel1.Location = new Point(150, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(274, 125);
            panel1.TabIndex = 7;
            // 
            // panel2
            // 
            panel2.Location = new Point(12, 12);
            panel2.Name = "panel2";
            panel2.Size = new Size(119, 116);
            panel2.TabIndex = 8;
            // 
            // Unittester
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(454, 141);
            Controls.Add(progressBar1);
            Controls.Add(testAmountLabel);
            Controls.Add(testAmountInput);
            Controls.Add(startTestButton);
            Controls.Add(panel1);
            Controls.Add(panel2);
            MinimumSize = new Size(470, 180);
            Name = "Unittester";
            Text = "Unittester";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button startTestButton;
        private TextBox testAmountInput;
        private Label testAmountLabel;
        private ProgressBar progressBar1;
        private Label resultsLabel;
        private ListBox listBox1;
        private Label unittestError;
        private Panel panel1;
        private Panel panel2;
    }
}