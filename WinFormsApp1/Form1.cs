using System.Diagnostics;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private readonly System.Windows.Forms.Timer timer = new() { Interval = 50 };
        private readonly Stopwatch stopwatch = new();
        private int clickCount;
        private bool isCounting;

        public Form1()
        {
            InitializeComponent();
            timer.Tick += Timer_Tick;
            FormClosed += (_, _) => timer.Dispose();
        }

        private void button1_Click(object? sender, EventArgs e)
        {
            if (!isCounting)
            {
                clickCount = 0;
                stopwatch.Restart();
                isCounting = true;
                timer.Start();
            }

            clickCount++;
            countTextBox.Text = $"{clickCount} klikov";
            UpdateTimeRemaining();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            if (stopwatch.Elapsed >= TimeSpan.FromSeconds(10))
            {
                timer.Stop();
                stopwatch.Stop();
                isCounting = false;
                timerLabel.Text = $"Čas je potekel! Skupaj: {clickCount} klikov.";
                return;
            }

            UpdateTimeRemaining();
        }

        private void UpdateTimeRemaining()
        {
            double secondsRemaining = Math.Max(0, 10 - stopwatch.Elapsed.TotalSeconds);
            timerLabel.Text = $"Preostali čas: {secondsRemaining:F1} s";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
