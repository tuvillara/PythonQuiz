namespace PythonQuiz
{
    public partial class Form1 : Form
    {

        public Form1()

        {
            InitializeComponent();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            // Create gradient border colors (blue to yellow)
            using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                this.ClientRectangle,
                Color.FromArgb(0, 90, 160), // Blue shade
                Color.FromArgb(255, 200, 0), // Yellow shade
                System.Drawing.Drawing2D.LinearGradientMode.Vertical))
            {
                int borderThickness = 8; // adjust for thicker/thinner border

                // Draw outer gradient rectangle
                e.Graphics.FillRectangle(brush, this.ClientRectangle);

                // Fill inner white rectangle (to create the border effect)
                Rectangle innerRect = new Rectangle(
                    borderThickness,
                    borderThickness,
                    this.ClientSize.Width - borderThickness * 2,
                    this.ClientSize.Height - borderThickness * 2);

                using (var whiteBrush = new SolidBrush(Color.White))
                {
                    e.Graphics.FillRectangle(whiteBrush, innerRect);
                }
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            QuizForm quizForm = new QuizForm();
            quizForm.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
