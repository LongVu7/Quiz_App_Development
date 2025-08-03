using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_Coursework
{
    public static class QuestionLoader
    {
        // Method to load questions from a file
        public static List<Question> LoadQuestionsFromFile(string filePath)
        {
            List<Question> questionsList = new List<Question>();

            if (!File.Exists(filePath))
            {
                MessageBox.Show("File not found!");
                return questionsList;
            }

            foreach (string line in File.ReadLines(filePath))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                // Split the line by colon to get question type and text
                string[] parts = line.Split(':'); 
                Question question = CreateQuestionFromFile(parts);
                if (question != null)
                {
                    questionsList.Add(question);
                }
            }

            return questionsList;
        }

        // Method to create question objects from file parts
        private static Question CreateQuestionFromFile(string[] parts)
        {
            string questionType = parts[0];
            string questionText = parts[1];

            if (questionType == "MultipleChoice" && parts.Length == 7)
            {
                var options = new List<string> { parts[2], parts[3], parts[4], parts[5] };
                int correctOptionIndex = int.Parse(parts[6]);
                return new MultipleChoice(questionText, options, correctOptionIndex);
            }
            else if (questionType == "TrueFalse" && parts.Length == 3)
            {
                bool correctAnswer = bool.Parse(parts[2]);
                return new TrueFalse(questionText, correctAnswer);
            }
            else if (questionType == "OpenEnded" && parts.Length >= 3)
            {
                var acceptableAnswers = new List<string> { parts[2] };
                if (parts.Length > 3) acceptableAnswers.Add(parts[3]);
                return new OpenEnded(questionText, acceptableAnswers);
            }

            return null; // Return null if invalid format
        }
    }
}
