namespace WinFormsApp1
{
    partial class Form1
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
            countTextBox = new TextBox();
            timerLabel = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // countTextBox
            // 
            countTextBox.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            countTextBox.Location = new Point(180, 52);
            countTextBox.Name = "countTextBox";
            countTextBox.ReadOnly = true;
            countTextBox.Size = new Size(440, 57);
            countTextBox.TabIndex = 0;
            countTextBox.Text = "0 klikov";
            countTextBox.TextAlign = HorizontalAlignment.Center;
            // 
            // timerLabel
            // 
            timerLabel.Font = new Font("Segoe UI", 14F);
            timerLabel.Location = new Point(180, 135);
            timerLabel.Name = "timerLabel";
            timerLabel.Size = new Size(440, 35);
            timerLabel.TabIndex = 1;
            timerLabel.Text = "Klikni gumb za začetek.";
            timerLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            button1.Location = new Point(180, 205);
            button1.Name = "button1";
            button1.Size = new Size(440, 115);
            button1.TabIndex = 2;
            button1.Text = "KLIKNI!";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 400);
            Controls.Add(button1);
            Controls.Add(timerLabel);
            Controls.Add(countTextBox);
            Name = "Form1";
            Text = "ClickTimer - števec klikov";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox countTextBox;
        private Label timerLabel;
        private Button button1;
    }
}
