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
            testAmountInput.Location = new Point(20, 30);
            testAmountInput.Name = "testAmountInput";
            testAmountInput.Size = new Size(100, 23);
            testAmountInput.TabIndex = 1;
            // 
            // testAmountLabel
            // 
            testAmountLabel.AutoSize = true;
            testAmountLabel.Location = new Point(20, 12);
            testAmountLabel.Name = "testAmountLabel";
            testAmountLabel.Size = new Size(93, 15);
            testAmountLabel.TabIndex = 2;
            testAmountLabel.Text = "Amount of Tests";
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(20, 103);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(100, 21);
            progressBar1.TabIndex = 3;
            progressBar1.Visible = false;
            // 
            // resultsLabel
            // 
            resultsLabel.AutoSize = true;
            resultsLabel.Location = new Point(170, 12);
            resultsLabel.Name = "resultsLabel";
            resultsLabel.Size = new Size(44, 15);
            resultsLabel.TabIndex = 4;
            resultsLabel.Text = "Results";
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Items.AddRange(new object[] { "Run tests for results." });
            listBox1.Location = new Point(170, 30);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(249, 94);
            listBox1.TabIndex = 5;
            // 
            // unittestError
            // 
            unittestError.AutoSize = true;
            unittestError.ForeColor = Color.Crimson;
            unittestError.Location = new Point(220, 12);
            unittestError.Name = "unittestError";
            unittestError.Size = new Size(80, 15);
            unittestError.TabIndex = 6;
            unittestError.Text = "Example Error";
            unittestError.Visible = false;
            // 
            // Unittester
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(449, 140);
            Controls.Add(unittestError);
            Controls.Add(listBox1);
            Controls.Add(resultsLabel);
            Controls.Add(progressBar1);
            Controls.Add(testAmountLabel);
            Controls.Add(testAmountInput);
            Controls.Add(startTestButton);
            Name = "Unittester";
            Text = "Unittester";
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
    }
}