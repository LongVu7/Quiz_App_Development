using Final_Coursework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_Coursework
{
    public abstract class Question
    {
        public string QuestionText { get; set; }
        //Constructor 
        public Question(string questionText)
        {
            QuestionText = questionText;
        }
        //Abstract method 
        public abstract bool CheckAnswer(string userAnswer);

    }

    public class MultipleChoice : Question
    {
        public List<string> Options { get; set; }
        public int CorrectOptionIndex { get; set; }
        // Constructor for MultipleChoice question
        public MultipleChoice(string questionText, List<string> options, int correctIndex)
            : base(questionText)
        {
            Options = options;
            CorrectOptionIndex = correctIndex;
        }
        //Method 
        public override bool CheckAnswer(string userAnswer)
        {
            return Options[CorrectOptionIndex].Equals(userAnswer, StringComparison.OrdinalIgnoreCase);
        }
    }


    public class TrueFalse : Question
    {
        public bool CorrectAnswer { get; set; }
        // Constructor for TrueFalse question
        public TrueFalse(string questionText, bool correctAnswer)
            : base(questionText)
        {
            CorrectAnswer = correctAnswer;
        }

        public override bool CheckAnswer(string userAnswer)
        {
            return bool.TryParse(userAnswer.Trim(), out bool parsedAnswer) && parsedAnswer == CorrectAnswer;
        }
    }

    public class OpenEnded : Question
    {
        //Property
        public List<string> AcceptableAnswers { get; set; }
        // Constructor for OpenEnded question
        public OpenEnded(string questionText, List<string> acceptableAnswers)
            : base(questionText)
        {
            AcceptableAnswers = acceptableAnswers;
        }
        //Method 
        public override bool CheckAnswer(string userAnswer)
        {
            return AcceptableAnswers.Contains(userAnswer.Trim(), StringComparer.OrdinalIgnoreCase);
        }
    }

}
