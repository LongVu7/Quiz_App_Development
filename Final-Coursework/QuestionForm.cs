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
    public partial class QuestionForm : Form
    {

        public List<Question> questionsList = new List<Question>();
        string filePath = @"C:\Users\longvu\source\repos\Coursework-Test\Final-Coursework\questions.txt";

        public QuestionForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        

        private void lstQuestions_SelectedIndexChanged(object sender, EventArgs e)
        {

        }


        private void btnLoad_Click(object sender, EventArgs e)
        {
            //
            if (!File.Exists(filePath))
            {
                MessageBox.Show("File not found.");
                return;
            }
            // Clear the ListBox and the questions list before loading new data
            lbQuestion.Items.Clear();
            questionsList.Clear(); 

            // Reload all questions from the file
            foreach (string line in File.ReadAllLines(filePath))
            {
                //Skip empty lines and split the line by ':' to get question type and text
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] parts = line.Split(':'); 

                string questionType = parts[0];
                string questionText = parts[1];

                // Add the question to the list and ListBox
                Question newQuestion = CreateQuestionFromFile(parts);
                questionsList.Add(newQuestion);
                lbQuestion.Items.Add($"[{questionType}] {questionText}");
            }
        }
        public static Question CreateQuestionFromFile(string[] parts)
        {
            string questionType = parts[0];
            string questionText = parts[1];

            if (questionType == "MultipleChoice" && parts.Length == 7)
            {
                var options = parts.Skip(2).Take(4).ToList();
                int correctOptionIndex = int.Parse(parts[6]);
                return new MultipleChoice(questionText, options, correctOptionIndex);
            }
            else if (questionType == "TrueFalse" && parts.Length == 3)
            {
                bool correctAnswer = bool.Parse(parts[2]);
                return new TrueFalse(questionText, correctAnswer);
            }
            else if (questionType == "OpenEnded" && parts.Length == 4)
            {
                var acceptableAnswers = new List<string> { parts[2], parts[3] };
                return new OpenEnded(questionText, acceptableAnswers);
            }
            return null;
        }



        private void btnDelete_Click(object sender, EventArgs e)
        {
            int index = lbQuestion.SelectedIndex;
            if (index >= 0)
            {
                questionsList.RemoveAt(index);
                RefreshList();
            }
            SaveToTextFile();

        }

        private void btnCreateQuestion_Click(object sender, EventArgs e)
        {

            CreateQuestionForm createQuestionForm = new CreateQuestionForm();
            createQuestionForm.ShowDialog();
        }

        public void SaveToTextFile()
        {
            var lines = new List<string>();
            foreach (var q in questionsList)
            {
                // Check if the question is null before processing
                if (q is MultipleChoice mcq)
                {
                    lines.Add($"MultipleChoice:{mcq.QuestionText}:{string.Join(":", mcq.Options)}:{mcq.CorrectOptionIndex}");
                }
                else if (q is TrueFalse tf)
                {
                    lines.Add($"TrueFalse:{tf.QuestionText}:{tf.CorrectAnswer}");
                }
                else if (q is OpenEnded open)
                {
                    lines.Add($"OpenEnded:{open.QuestionText}:{string.Join(":", open.AcceptableAnswers)}");
                }
            }

            // Write the updated list to the file
            File.WriteAllLines(filePath, lines);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            int index = lbQuestion.SelectedIndex; // Get the selected index of the question to edit
            if (index >= 0 && index < questionsList.Count)
            {
                // Get the selected question
                Question selectedQuestion = questionsList[index];

                // Create an instance of the EditQuestionForm and pass the selected question
                EditQuestionForm editForm = new EditQuestionForm(selectedQuestion);
                editForm.ShowDialog();

                // After editing, refresh the list to reflect the changes
                RefreshList();

                // Save the updated questions list to the file
                SaveToTextFile();
            }
        }
        private void RefreshList()
        {
            lbQuestion.Items.Clear();
            foreach (var q in questionsList)
            {
                if (q == null) continue;

                // Gets the class name (e.g., "MultipleChoice", "TrueFalse", "OpenEnded")
                string questionType = q.GetType().Name;
                lbQuestion.Items.Add($"[{questionType}] {q.QuestionText}");
            }
        }
    }
}
