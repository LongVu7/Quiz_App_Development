using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Windows.Forms;

namespace Final_Coursework
{
    public partial class PlayQuestionForm : Form
    {
        //List to hold the questions
        private List<Question> questionsList;
        //Track the current question index and score 
        private int currentQuestionIndex = 0;
        private int score = 0;
        private Stopwatch stopwatch;
        //Constructor to initialize the form with a list of questions
        public PlayQuestionForm(List<Question> questions)
        {
            InitializeComponent();
            questionsList = questions ?? new List<Question>();
            stopwatch = new Stopwatch();
            stopwatch.Start();
            DisplayQuestion();
        }
        //Show 
        
        private void PlayQuestionForm_Load(object sender, EventArgs e)
        {

        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            // Check if the user has answered the question before proceeding
            var question = questionsList[currentQuestionIndex];
            bool isCorrect = false;
            // Check the answer based on the question type
            if (question is MultipleChoice mcq)
            {
                if (rbPlayOption1.Checked && mcq.CheckAnswer(rbPlayOption1.Text))
                    isCorrect = true;
                else if (rbPlayOption2.Checked && mcq.CheckAnswer(rbPlayOption2.Text))
                    isCorrect = true;
                else if (rbPlayOption3.Checked && mcq.CheckAnswer(rbPlayOption3.Text))
                    isCorrect = true;
                else if (rbPlayOption4.Checked && mcq.CheckAnswer(rbPlayOption4.Text))
                    isCorrect = true;
            }
            // Check if the question is of type True/False or Open-ended
            else if (question is TrueFalse tf)
            {
                if ((rbPlayTrue.Checked && tf.CheckAnswer("True")) || (rbPlayFalse.Checked && tf.CheckAnswer("False")))
                    isCorrect = true;
            }
            // Check if the question is of type Open-ended
            else if (question is OpenEnded open)
            {
                if (open.CheckAnswer(tbPlayAnswer.Text))
                    isCorrect = true;
            }
            // If the answer is correct, increment the score
            if (isCorrect) 
                score++;

            //Increment the question index to move to the next question
            currentQuestionIndex++;

            if (currentQuestionIndex < questionsList.Count)
            {
                DisplayQuestion();
            }
            else
            {
                // If no more questions, stop the timer and show the final score
                stopwatch.Stop();
                MessageBox.Show($"You scored {score}/{questionsList.Count}" +
                    $"\nTime Spent: {stopwatch.Elapsed.Minutes} minutes {stopwatch.Elapsed.Seconds} seconds", "Time Out");
                //Open the ShowQuestionForm to display all questions with answers 
                ShowQuestionForm showQuestionForm = new ShowQuestionForm(questionsList);
                showQuestionForm.ShowDialog();

                this.Close();
            }
        }

        private void DisplayQuestion()
        {
            //Check if the current question index is valid
            if (currentQuestionIndex >= 0 && currentQuestionIndex < questionsList.Count)
            {
                var question = questionsList[currentQuestionIndex];
                lbPlayQuestionText.Text = question.QuestionText;
                //Hide all group boxes 
                gbOpen.Visible = false;
                gbTF.Visible = false;
                gbMC.Visible = false;

                if (question is MultipleChoice mcq)
                {
                    // Display Multiple Choice options
                    gbMC.Visible = true;
                    rbPlayOption1.Text = mcq.Options[0];
                    rbPlayOption2.Text = mcq.Options[1];
                    rbPlayOption3.Text = mcq.Options[2];
                    rbPlayOption4.Text = mcq.Options[3];

                    //Reset previous selections
                    rbPlayOption1.Checked = false;
                    rbPlayOption2.Checked = false;
                    rbPlayOption3.Checked = false;
                    rbPlayOption4.Checked = false;
                }
                else if (question is TrueFalse tf)
                {
                    // Display True/False options
                    gbTF.Visible = true;
                    rbPlayTrue.Text = "True";
                    rbPlayFalse.Text = "False";

                    //Reset previous selections
                    rbPlayTrue.Checked = false;
                    rbPlayFalse.Checked = false;
                }
                else if (question is OpenEnded open)
                {
                    //Display Open-ended answer box
                    gbOpen.Visible = true;
                    tbPlayAnswer.Clear(); // Clear previous answer
                }
            }
            else
            {
                // If no more questions, display game over message
                MessageBox.Show("No more questions available.");
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void lbPlayQuestionText_Click(object sender, EventArgs e)
        {

        }
    }

}
