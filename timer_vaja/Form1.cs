namespace timer_vaja;

public partial class Form1 : Form
{
    System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();

    public Form1()
    {
        InitializeComponent();
    }

    private void button1_Click(object sender, EventArgs e)   // START
    {
        sw.Start();
        timer1.Start();
    }

    private void button2_Click(object sender, EventArgs e)   // STOP
    {
        sw.Stop();
        timer1.Stop();
    }

    private void button3_Click(object sender, EventArgs e)   // RESET
    {
        sw.Reset();
        timer1.Stop();
        label1.Text = "00.00.00";
    }

    private void timer1_Tick(object sender, EventArgs e)
    {
        TimeSpan t = sw.Elapsed;
        label1.Text = $"{t.Minutes:00}.{t.Seconds:00}.{t.Milliseconds / 10:00}";
    }
}