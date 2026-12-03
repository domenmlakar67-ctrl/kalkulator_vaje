
using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace to_do_list
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Dodaj_Click(object sender, EventArgs e)
        {
            string opravilo = txtOpravilo.Text.Trim();

            if (opravilo == "")
            {
                MessageBox.Show("Vpiši opravilo.");
                return;
            }

            txtSeznam.AppendText(opravilo + Environment.NewLine);

            txtOpravilo.Clear();
            txtOpravilo.Focus();
        }

        private void Izbrisi_Click(object sender, EventArgs e)
        {
            int vrstica = txtSeznam.GetLineFromCharIndex(
                txtSeznam.SelectionStart);

            var vrstice = txtSeznam.Lines.ToList();

            if (vrstica >= vrstice.Count ||
                string.IsNullOrWhiteSpace(vrstice[vrstica]))
            {
                MessageBox.Show("Klikni na opravilo, ki ga želiš izbrisati.");
                return;
            }

            vrstice.RemoveAt(vrstica);

            txtSeznam.Lines = vrstice.ToArray();
        }

        private void Izvozi_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Besedilna datoteka (*.txt)|*.txt";
                sfd.FileName = "todo.txt";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllLines(
                        sfd.FileName,
                        txtSeznam.Lines.Where(v =>
                            !string.IsNullOrWhiteSpace(v))
                    );

                    MessageBox.Show("Seznam je izvožen.");
                }
            }
        }
    }
}
