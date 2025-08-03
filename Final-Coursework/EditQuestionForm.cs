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
    public partial class EditQuestionForm : Form
    {
        private Question currentQuestion;
        public EditQuestionForm(Question question)
        {
            InitializeComponent();
            currentQuestion = question;
            LoadForm();


        }
        private void LoadForm()
        {
            //Display the current question text
            tbQuestionTextEdit.Text = currentQuestion.QuestionText;

            //Handle different question types and display the corresponding details
            if (currentQuestion is MultipleChoice mcq)
            {
                //Show multiple choice question type
                tbMCEditOption1.Text = mcq.Options[0];
                tbMCEditOption2.Text = mcq.Options[1];
                tbMCEditOption3.Text = mcq.Options[2];
                tbMCEditOption4.Text = mcq.Options[3];
                // Set the correct answer index
                cbEditCorrectIndex.SelectedIndex = mcq.CorrectOptionIndex;  

                tbMCEditOption1.Visible = true;
                tbMCEditOption2.Visible = true;
                tbMCEditOption3.Visible = true;
                tbMCEditOption4.Visible = true;
                cbEditCorrectIndex.Visible = true;
            }
            else if (currentQuestion is TrueFalse tf)
            {
                //Show true/false question type
                rbTrueEdit.Checked = tf.CorrectAnswer;
                rbFalseEdit.Checked = !tf.CorrectAnswer;
                rbTrueEdit.Visible = true;
                rbFalseEdit.Visible = true;
            }
            else if (currentQuestion is OpenEnded open)
            {
                //Show open-ended question type
                tbOpenEditAnswer1.Text = open.AcceptableAnswers[0];
                tbOpenEditAnswer2.Text = open.AcceptableAnswers.Count > 1 ? open.AcceptableAnswers[1] : string.Empty;
                tbOpenEditAnswer1.Visible = true;
                tbOpenEditAnswer2.Visible = true;
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            //Update the question based on the form inputs
            string updatedQuestionText = tbQuestionTextEdit.Text;

            if (currentQuestion is MultipleChoice mcq)
            {
                mcq.QuestionText = updatedQuestionText;
                mcq.Options = new List<string> { tbMCEditOption1.Text, tbMCEditOption2.Text, tbMCEditOption3.Text, tbMCEditOption4.Text };
                mcq.CorrectOptionIndex = cbEditCorrectIndex.SelectedIndex;
            }
            else if (currentQuestion is TrueFalse tf)
            {
                tf.QuestionText = updatedQuestionText;
                tf.CorrectAnswer = rbTrueEdit.Checked;
            }
            else if (currentQuestion is OpenEnded open)
            {
                open.QuestionText = updatedQuestionText;
                open.AcceptableAnswers = new List<string> { tbOpenEditAnswer1.Text, tbOpenEditAnswer2.Text };
            }

            //Update the question in the list and notify QuestionForm
            MessageBox.Show("Question updated successfully.", "Success");

            //Close the edit form
            this.Close(); 
        }



        private void tbQuestionTextEdit_TextChanged(object sender, EventArgs e)
        {

        }
        private void EditQuestionForm_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void tbMCEditOption4_TextChanged(object sender, EventArgs e)
        {

        }

        private void rbTrueEdit_CheckedChanged(object sender, EventArgs e)
        {

        }
        

        private void rbFalseEdit_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
