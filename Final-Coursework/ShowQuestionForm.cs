using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Final_Coursework
{
    public partial class ShowQuestionForm : Form
    {
        private List<Question> questionsList;
        public ShowQuestionForm(List<Question> questions)
        {
            InitializeComponent();
            questionsList = questions;
            DisplayQuestions();
        }

        private void DisplayQuestions()
        {
            //Clear the list box before displaying questions
            lbShowCorrectAnswer.Items.Clear();
            //Show the questions and their correct answers
            foreach (var question in questionsList)
            {
                string questionText = question.QuestionText;

                if (question is MultipleChoice mcq)
                {
                    string correctAnswer = mcq.Options[mcq.CorrectOptionIndex];
                    lbShowCorrectAnswer.Items.Add($"{questionText} - Answer: {correctAnswer}");
                }
                else if (question is TrueFalse tf)
                {
                    string correctAnswer = tf.CorrectAnswer ? "True" : "False";
                    lbShowCorrectAnswer.Items.Add($"{questionText} - Answer: {correctAnswer}");
                }
                else if (question is OpenEnded open)
                {
                    string correctAnswer = string.Join(", ", open.AcceptableAnswers);
                    lbShowCorrectAnswer.Items.Add($"{questionText} - Answer: {correctAnswer}");
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            //Exit the application
            Application.Exit();
            MessageBox.Show("Thank you for using the Geography app", "Exit", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            //Restart the game by creating a new instance of PlayQuestionForm
            PlayQuestionForm playForm = new PlayQuestionForm(questionsList);
            playForm.ShowDialog();
            this.Close();
        }

        private void ShowQuestionForm_Load(object sender, EventArgs e)
        {

        }
    }
}
