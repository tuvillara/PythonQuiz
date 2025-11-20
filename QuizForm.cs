using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PythonQuiz
{
    public partial class QuizForm : Form
    {
        private Label lblQuestion;
        private RadioButton[] options;
        private Button btnNext, btnPrev, btnSubmit, btnBack;
        private int currentQuestionIndex = 0;

        private List<Question> questions;
        private Dictionary<int, int> userAnswers = new Dictionary<int, int>();

        public QuizForm()
        {
            InitializeComponent();
            LoadQuestions();
            DisplayQuestion(0);
        }

        private void InitializeComponent()
        {
            this.Text = "Quiz Application ";
            this.ClientSize = new Size(452, 490);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.DoubleBuffered = true; // smoother gradient drawing
            this.BackColor = Color.White;

            this.MaximizeBox = false;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;

            // 🔹 Back Button
            btnBack = new Button();
            btnBack.Text = "←";
            btnBack.Font = new Font("Century Gothic", 14, FontStyle.Bold);
            btnBack.Size = new Size(40, 35);
            btnBack.Location = new Point(10, 10);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.BackColor = Color.Transparent;
            btnBack.ForeColor = Color.Black;
            btnBack.Cursor = Cursors.Hand;
            btnBack.Click += (s, e) =>
            {
                Form1 form1 = new Form1();
                form1.Show();
                this.Hide();
            };
            this.Controls.Add(btnBack);

            // 🔹 Question Label
            lblQuestion = new Label();
            lblQuestion.Font = new Font("Century Gothic", 11.5f, FontStyle.Bold);
            lblQuestion.Location = new Point(30, 60);
            lblQuestion.Size = new Size(370, 80);
            lblQuestion.AutoSize = false;
            this.Controls.Add(lblQuestion);

            // 🔹 Options
            options = new RadioButton[4];
            for (int i = 0; i < 4; i++)
            {
                options[i] = new RadioButton();
                options[i].Font = new Font("Century Gothic", 9.5f);
                options[i].Location = new Point(45, 150 + i * 40);
                options[i].Size = new Size(350, 30);
                options[i].AutoSize = false;
                int index = i;
                options[i].CheckedChanged += (s, e) =>
                {
                    if (options[index].Checked)
                    {
                        userAnswers[currentQuestionIndex] = index;
                        UpdateSubmitButtonState();
                    }
                };
                this.Controls.Add(options[i]);
            }

            // 🔹 Navigation Buttons
            btnPrev = new Button();
            btnPrev.Text = "Previous";
            btnPrev.Font = new Font("Century Gothic", 9.5f, FontStyle.Bold);
            btnPrev.Size = new Size(90, 38);
            btnPrev.Location = new Point(55, 380);
            btnPrev.FlatStyle = FlatStyle.Flat;
            btnPrev.BackColor = Color.FromArgb(230, 230, 230);
            btnPrev.ForeColor = Color.Black;
            btnPrev.Click += BtnPrev_Click;
            this.Controls.Add(btnPrev);

            btnNext = new Button();
            btnNext.Text = "Next";
            btnNext.Font = new Font("Century Gothic", 9.5f, FontStyle.Bold);
            btnNext.Size = new Size(90, 38);
            btnNext.Location = new Point(175, 380);
            btnNext.FlatStyle = FlatStyle.Flat;
            btnNext.BackColor = Color.FromArgb(230, 230, 230);
            btnNext.ForeColor = Color.Black;
            btnNext.Click += BtnNext_Click;
            this.Controls.Add(btnNext);

            btnSubmit = new Button();
            btnSubmit.Text = "Submit";
            btnSubmit.Font = new Font("Century Gothic", 9.5f, FontStyle.Bold);
            btnSubmit.Size = new Size(90, 38);
            btnSubmit.Location = new Point(295, 380);
            btnSubmit.Enabled = false;
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.BackColor = Color.FromArgb(230, 230, 230);
            btnSubmit.ForeColor = Color.Black;
            btnSubmit.Click += BtnSubmit_Click;
            this.Controls.Add(btnSubmit);
        }

        // 🔹 Gradient Border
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

                // Outer gradient border
                e.Graphics.FillRectangle(brush, this.ClientRectangle);

                // Inner white area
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

        private void LoadQuestions()
        {
            var allQuestions = new List<Question>()
            {
                new Question("What does the 'len()' function do in Python?",
                    new string[] {"Returns the length of an object", "Adds two numbers", "Prints a string", "Counts number of functions"},
                    0, "The 'len()' function returns the number of items in an object."),

                new Question("What keyword is used to define a function in Python?",
                    new string[] {"define", "function", "def", "fun"},
                    2, "Functions are defined using the 'def' keyword in Python."),

                new Question("Which of the following is a valid list in Python?",
                    new string[] {"(1, 2, 3)", "[1, 2, 3]", "{1, 2, 3}", "<1, 2, 3>"},
                    1, "Lists in Python are written with square brackets: [1, 2, 3]."),

                new Question("What symbol is used for comments in Python?",
                    new string[] {"//", "#", "/* */", "--"},
                    1, "Python uses '#' to start a comment line."),

                new Question("What will 'print(type([]))' display?",
                    new string[] {"<class 'tuple'>", "<class 'list'>", "<class 'dict'>", "<class 'set'>"},
                    1, "Empty square brackets [] create a list, so type([]) is <class 'list'>."),

                new Question("What does 'int(\"5\")' return?",
                    new string[] {"5", "'5'", "Error", "None"},
                    0, "int('5') converts the string '5' into an integer value 5."),

                new Question("Which function displays text to the console?",
                    new string[] {"write()", "display()", "print()", "show()"},
                    2, "The 'print()' function outputs text to the console."),

                new Question("What does '==' do in Python?",
                    new string[] {"Assigns a value", "Compares equality", "Checks type", "None of these"},
                    1, "'==' compares two values for equality."),

                new Question("What is the output of 'bool(0)'?",
                    new string[] {"True", "False", "0", "None"},
                    1, "0 is considered False in Python, so bool(0) returns False."),

                new Question("Which data type is immutable in Python?",
                    new string[] {"List", "Dictionary", "Set", "Tuple"},
                    3, "Tuples are immutable; they cannot be changed after creation.")
            };

            var rnd = new Random();
            questions = allQuestions.OrderBy(q => rnd.Next()).Take(10).ToList();
        }

        private void DisplayQuestion(int index)
        {
            var q = questions[index];
            lblQuestion.Text = $"{index + 1}. {q.Text}";

            for (int i = 0; i < 4; i++)
            {
                options[i].Text = q.Options[i];
                options[i].Checked = userAnswers.ContainsKey(index) && userAnswers[index] == i;
            }

            btnPrev.Enabled = index > 0;
            btnNext.Enabled = index < questions.Count - 1;
            UpdateSubmitButtonState();
        }

        private void BtnPrev_Click(object sender, EventArgs e)
        {
            if (currentQuestionIndex > 0)
            {
                currentQuestionIndex--;
                DisplayQuestion(currentQuestionIndex);
            }
        }

        private void BtnNext_Click(object sender, EventArgs e)
        {
            if (currentQuestionIndex < questions.Count - 1)
            {
                currentQuestionIndex++;
                DisplayQuestion(currentQuestionIndex);
            }
        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            ResultForm resultForm = new ResultForm(questions, userAnswers);
            resultForm.Show();
            this.Hide();
        }

        private void UpdateSubmitButtonState()
        {
            btnSubmit.Enabled = userAnswers.Count == questions.Count;
        }
    }

    public class Question
    {
        public string Text { get; set; }
        public string[] Options { get; set; }
        public int CorrectAnswer { get; set; }
        public string Explanation { get; set; }

        public Question(string text, string[] options, int correctAnswer, string explanation)
        {
            Text = text;
            Options = options;
            CorrectAnswer = correctAnswer;
            Explanation = explanation;
        }
    }
}
