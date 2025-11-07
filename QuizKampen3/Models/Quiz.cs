using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuizKampen3.Models
{
    public class Quiz
    {
        public string Name { get; set; }
        public List<Question> Questions { get; set; }

        
        public Quiz()
        {
            Questions = new List<Question>();
        }

        public Quiz(string name)
        {
            Name = name;
            Questions = new List<Question>();
        }

        public void AddQuestion(Question question)
        {
            Questions.Add(question);
        }
    }
}
