using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PythonQuiz
{
    public partial class ResultForm : Form
    {
        private List<Question> questions;
        private Dictionary<int, int> userAnswers;
        private Label lblTitle, lblScore;
        private Panel resultPanel;
        private Button btnRetry, btnHome;

        public ResultForm(List<Question> questions, Dictionary<int, int> userAnswers)
        {
            this.questions = questions;
            this.userAnswers = userAnswers;
            InitializeComponent();
            DisplayResults();
        }

        private void InitializeComponent()
        {
            this.Text = "Quiz Application";
            this.ClientSize = new Size(432, 470);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.DoubleBuffered = true;
            this.BackColor = Color.White;

            this.MaximizeBox = false;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;

            // 🔹 Title
            lblTitle = new Label();
            lblTitle.Text = "Quiz Results";
            lblTitle.Font = new Font("Century Gothic", 14, FontStyle.Bold);
            lblTitle.ForeColor = Color.Black;
            lblTitle.Location = new Point(30, 20);
            lblTitle.Size = new Size(300, 30);
            this.Controls.Add(lblTitle);

            // 🔹 Score Label (now includes %)
            lblScore = new Label();
            lblScore.Font = new Font("Century Gothic", 11, FontStyle.Bold);
            lblScore.ForeColor = Color.FromArgb(0, 90, 160);
            lblScore.Location = new Point(30, 55);
            lblScore.Size = new Size(360, 30);
            this.Controls.Add(lblScore);

            // 🔹 Results Panel
            resultPanel = new Panel();
            resultPanel.AutoScroll = true;
            resultPanel.Location = new Point(30, 90);
            resultPanel.Size = new Size(370, 300);
            resultPanel.BorderStyle = BorderStyle.None;
            this.Controls.Add(resultPanel);

            // 🔹 Retry Button
            btnRetry = new Button();
            btnRetry.Text = "Retry";
            btnRetry.Font = new Font("Century Gothic", 9.5f, FontStyle.Bold);
            btnRetry.Size = new Size(100, 38);
            btnRetry.Location = new Point(80, 405);
            btnRetry.FlatStyle = FlatStyle.Flat;
            btnRetry.BackColor = Color.FromArgb(230, 230, 230);
            btnRetry.ForeColor = Color.Black;
            btnRetry.Cursor = Cursors.Hand;
            btnRetry.Click += BtnRetry_Click;
            this.Controls.Add(btnRetry);

            // 🔹 Home Button
            btnHome = new Button();
            btnHome.Text = "Home";
            btnHome.Font = new Font("Century Gothic", 9.5f, FontStyle.Bold);
            btnHome.Size = new Size(100, 38);
            btnHome.Location = new Point(240, 405);
            btnHome.FlatStyle = FlatStyle.Flat;
            btnHome.BackColor = Color.FromArgb(230, 230, 230);
            btnHome.ForeColor = Color.Black;
            btnHome.Cursor = Cursors.Hand;
            btnHome.Click += BtnHome_Click;
            this.Controls.Add(btnHome);
        }

        // 🔹 Gradient Border to Match QuizForm
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                this.ClientRectangle,
                Color.FromArgb(0, 90, 160),   // blue
                Color.FromArgb(255, 200, 0),  // yellow
                System.Drawing.Drawing2D.LinearGradientMode.Vertical))
            {
                int borderThickness = 8;

                e.Graphics.FillRectangle(brush, this.ClientRectangle);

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

        private void DisplayResults()
        {
            resultPanel.Controls.Clear();
            int correctCount = 0;
            int y = 10;

            for (int i = 0; i < questions.Count; i++)
            {
                var q = questions[i];
                int? userChoice = userAnswers.ContainsKey(i) ? userAnswers[i] : (int?)null;
                bool isCorrect = userChoice.HasValue && userChoice == q.CorrectAnswer;
                if (isCorrect) correctCount++;

                // 🔹 Question Label
                Label lblQ = new Label();
                lblQ.Text = $"{i + 1}. {q.Text}";
                lblQ.Font = new Font("Century Gothic", 9.5f, FontStyle.Bold);
                lblQ.ForeColor = Color.Black;
                lblQ.Location = new Point(5, y);
                lblQ.MaximumSize = new Size(340, 0);
                lblQ.AutoSize = true;
                resultPanel.Controls.Add(lblQ);
                y += lblQ.Height + 5;

                // 🔹 User Answer
                Label lblUser = new Label();
                lblUser.Text = "Your answer: " + (userChoice.HasValue ? q.Options[userChoice.Value] : "(no answer)");
                lblUser.Font = new Font("Century Gothic", 8.5f);
                lblUser.ForeColor = isCorrect ? Color.Green : Color.Red;
                lblUser.Location = new Point(20, y);
                lblUser.MaximumSize = new Size(330, 0);
                lblUser.AutoSize = true;
                resultPanel.Controls.Add(lblUser);
                y += lblUser.Height + 3;

                // 🔹 Always show the correct answer
                Label lblCorrect = new Label();
                lblCorrect.Text = $"Correct: {q.Options[q.CorrectAnswer]}";
                lblCorrect.Font = new Font("Century Gothic", 8.5f, FontStyle.Bold);
                lblCorrect.ForeColor = Color.FromArgb(0, 120, 0);
                lblCorrect.Location = new Point(35, y);
                lblCorrect.MaximumSize = new Size(320, 0);
                lblCorrect.AutoSize = true;
                resultPanel.Controls.Add(lblCorrect);
                y += lblCorrect.Height + 3;

                // 🔹 Always show explanation (even if correct)
                Label lblExplain = new Label();
                lblExplain.Text = "Explanation: " + q.Explanation;
                lblExplain.Font = new Font("Century Gothic", 8f);
                lblExplain.ForeColor = Color.Gray;
                lblExplain.Location = new Point(35, y);
                lblExplain.MaximumSize = new Size(320, 0);
                lblExplain.AutoSize = true;
                resultPanel.Controls.Add(lblExplain);
                y += lblExplain.Height + 10;

                // 🔹 Separator line for clarity
                Label separator = new Label();
                separator.BackColor = Color.LightGray;
                separator.Location = new Point(10, y);
                separator.Size = new Size(340, 1);
                resultPanel.Controls.Add(separator);
                y += 12;
            }

            // 🔹 Calculate and show percentage
            double percentage = ((double)correctCount / questions.Count) * 100;
            lblScore.Text = $"You scored {correctCount}/{questions.Count} = {percentage:0}%";
        }


        private void BtnRetry_Click(object sender, EventArgs e)
        {
            QuizForm quizForm = new QuizForm();
            quizForm.Show();
            this.Hide();
        }

        private void BtnHome_Click(object sender, EventArgs e)
        {
            Form1 home = new Form1();
            home.Show();
            this.Hide();
        }
    }
}
