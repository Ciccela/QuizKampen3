using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuizKampen3.Models
{
    public class Question
    {
        public string Text { get; set; }
        public List<string> Choices { get; set; }
        public int CorrectAnswerIndex { get; set; }
        public string ImagePath { get; set; }

    
        public Question() { }

        public Question(string text, List<string> choices, int correctAnswerIndex)
        {
            Text = text;
            Choices = choices;
            CorrectAnswerIndex = correctAnswerIndex;
           
        }
    }
}
