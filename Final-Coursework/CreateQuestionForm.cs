using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Final_Coursework
{
    public partial class CreateQuestionForm : Form
    {
        public List<Question> questionsList = new List<Question>();

        //Constructor to initialize the form and set up the question type selection
        public CreateQuestionForm()
        {
            InitializeComponent();

            gbMultipleChoice.Visible = false;
            gbOpenEnded.Visible = false;
            gbTrueFalse.Visible = false;

            cbQuestionType.Items.Clear();
            cbQuestionType.Items.AddRange(new string[] { "MultipleChoice", "TrueFalse", "OpenEnded" });
            cbQuestionType.SelectedIndexChanged += cbQuestionType_SelectedIndexChanged;
        }

        private void CreateQuestionForm_Load(object sender, EventArgs e)
        {

        }

        //Event handler for when the question type is changed in the ComboBox
        private void cbQuestionType_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedQuestionType = cbQuestionType.SelectedItem.ToString();
            gbMultipleChoice.Visible = false;
            gbOpenEnded.Visible = false;
            gbTrueFalse.Visible = false;

            //Show the group box for the selected question type
            if (selectedQuestionType == "MultipleChoice")
            {
                gbMultipleChoice.Visible = true;
                //Optionally, reset the inputs for multiple choice
                tbOption1.Clear();
                tbOption2.Clear();
                tbOption3.Clear();
                tbOption4.Clear();
                cbCorrectOptionIndex.SelectedIndex = -1;
            }
            else if (selectedQuestionType == "TrueFalse")
            {
                gbTrueFalse.Visible = true;
                //Optionally, reset the inputs for true/false
            }
            else if (selectedQuestionType == "OpenEnded")
            {
                gbOpenEnded.Visible = true;
                // Reset the inputs for open-ended questions
                tbAnswer1.Clear();
                tbAnswer2.Clear();
            }

        }
        private void btnAddQuestion_Click(object sender, EventArgs e)
        {
            string selectedType = cbQuestionType.SelectedItem.ToString();
            //Validate user input fields correctly and fully
            if (string.IsNullOrEmpty(selectedType))
            {
                MessageBox.Show("Please select a question type before adding a question.");
                return;
            }
            //Check if the user has entered a question text
            if (string.IsNullOrWhiteSpace(tbQuestionText.Text))
            {
                MessageBox.Show("Please enter the question statement before adding.");
                return;
            }

            //Get the question text and create a new question object
            string questionText = tbQuestionText.Text;
            Question newQuestion = null;

            //Check if user selected "Multiple Choice" question type and create the question object
            if (selectedType.ToString() == "MultipleChoice")
            {
                if (string.IsNullOrWhiteSpace(tbOption1.Text) || string.IsNullOrWhiteSpace(tbOption2.Text) || string.IsNullOrWhiteSpace(tbOption3.Text) || string.IsNullOrWhiteSpace(tbOption4.Text))
                {
                    MessageBox.Show("Please fill in all the options for the Multiple Choice question.");
                    return;
                }
                List<string> options = new List<string> { tbOption1.Text, tbOption2.Text, tbOption3.Text, tbOption4.Text };
                // Check if the user has selected a correct option index in the ComboBox
                int correctOptionIndex = cbCorrectOptionIndex.SelectedIndex;
                newQuestion = new MultipleChoice(questionText, options, correctOptionIndex);
            }
            else if (selectedType.ToString() == "TrueFalse")
            {
                //Check if the user has selected a correct answer (True/False)
                if (!rbTrue.Checked && !rbFalse.Checked)
                {
                    MessageBox.Show("Please select whether the answer is True or False.");
                    return;
                }
                //Create a new TrueFalse question object based on the selected answer
                bool correctAnswer = rbTrue.Checked;
                newQuestion = new TrueFalse(questionText, correctAnswer);
            }
            else if (selectedType.ToString() == "OpenEnded")
            {
                //Check if the user has entered at least one acceptable answer
                if (string.IsNullOrWhiteSpace(tbAnswer1.Text) && string.IsNullOrWhiteSpace(tbAnswer2.Text))
                {
                    MessageBox.Show("Please enter at least one acceptable answer for the Open Ended question.");
                    return;
                }
                List<string> acceptableAnswers = new List<string>
                {
                    tbAnswer1.Text,
                    tbAnswer2.Text,
                };
                newQuestion = new OpenEnded(questionText, acceptableAnswers);
            }
            //After the question object (newQuestion) is created, add it to the questionsList
            if (newQuestion != null)
            {
                //Add the new question to the list
                questionsList.Add(newQuestion);
            }
            //Proceed with adding the question if validation is passed
            AddQuestionToFile();

            
            this.Close();

        }
        //AddQuestionToFile method
        private void AddQuestionToFile()
        {
            string questionType = cbQuestionType.SelectedItem.ToString();
            string questionText = tbQuestionText.Text;
            string questionData = string.Empty;
            string filePath = @"C:\Users\longvu\source\repos\Coursework-Test\Final-Coursework\questions.txt";

            // Handle MultipleChoice questions
            if (questionType == "MultipleChoice")
            {
                string[] options = { tbOption1.Text, tbOption2.Text, tbOption3.Text, tbOption4.Text };
                int correctOptionIndex = cbCorrectOptionIndex.SelectedIndex;
                questionData = $"{questionType}:{questionText}:{string.Join(":", options)}:{correctOptionIndex}";
            }
            else if (questionType == "TrueFalse")
            {
                bool correctAnswer = rbTrue.Checked;
                questionData = $"{questionType}:{questionText}:{correctAnswer}";
            }
            else if (questionType == "OpenEnded")
            {
                string acceptableAnswers = $"{tbAnswer1.Text}:{tbAnswer2.Text}";
                questionData = $"{questionType}:{questionText}:{acceptableAnswers}";
            }

            // Append the question data to the file
            try
            {
                File.AppendAllText(filePath, questionData + Environment.NewLine);
                MessageBox.Show("Question added successfully.", "Success");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving question: {ex.Message}", "Error");
            }
        }

        private void rbTrue_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
