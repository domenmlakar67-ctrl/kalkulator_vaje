namespace to_do_list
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
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            Dodaj = new Button();
            Izbriši = new Button();
            Izvozi = new Button();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(95, 12);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(646, 80);
            textBox1.TabIndex = 0;
            textBox1.TextAlign = HorizontalAlignment.Right;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(95, 116);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(372, 280);
            textBox2.TabIndex = 1;
            // 
            // Dodaj
            // 
            Dodaj.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 238);
            Dodaj.Location = new Point(508, 116);
            Dodaj.Name = "Dodaj";
            Dodaj.Size = new Size(233, 61);
            Dodaj.TabIndex = 2;
            Dodaj.Text = "Dodaj";
            Dodaj.UseVisualStyleBackColor = true;
            Dodaj.Click += Dodaj_Click;
            // 
            // Izbriši
            // 
            Izbriši.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 238);
            Izbriši.Location = new Point(508, 195);
            Izbriši.Name = "Izbriši";
            Izbriši.Size = new Size(233, 61);
            Izbriši.TabIndex = 3;
            Izbriši.Text = "Izbriši";
            Izbriši.UseVisualStyleBackColor = true;
            // 
            // Izvozi
            // 
            Izvozi.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 238);
            Izvozi.Location = new Point(508, 278);
            Izvozi.Name = "Izvozi";
            Izvozi.Size = new Size(233, 61);
            Izvozi.TabIndex = 4;
            Izvozi.Text = "Izvozi";
            Izvozi.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Izvozi);
            Controls.Add(Izbriši);
            Controls.Add(Dodaj);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Name = "Form1";
            Text = "ToDoLisz";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private TextBox textBox2;
        private Button Dodaj;
        private Button Izbriši;
        private Button Izvozi;
    }
}
