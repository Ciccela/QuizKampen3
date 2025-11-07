using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Win32;
using QuizKampen3.Models;

namespace QuizKampen3
{
    /// <summary>
    /// Interaction logic for CreateQuizUser.xaml
    /// </summary>
    public partial class CreateQuizUser : UserControl
    {
        private Quiz currentQuiz = null;


        public CreateQuizUser()
        {
            InitializeComponent();
        }
        private void AddQuestion_Click(object sender, RoutedEventArgs e)
        {
            // Validera quiznamn vid första frågan
            if (currentQuiz == null)
            {
                string quizName = QuizNameBox.Text.Trim();
                if (string.IsNullOrEmpty(quizName))
                {
                    MessageBox.Show("Du måste ange ett namn på quizet.");
                    return;
                }
                currentQuiz = new Quiz(quizName);
            }

            // Validera fråga + svarsalternativ
            string questionText = QuestionBox.Text.Trim();
            string choice1 = ChoiceBox1.Text.Trim();
            string choice2 = ChoiceBox2.Text.Trim();
            string choice3 = ChoiceBox3.Text.Trim();

            if (string.IsNullOrEmpty(questionText) ||
                string.IsNullOrEmpty(choice1) ||
                string.IsNullOrEmpty(choice2) ||
                string.IsNullOrEmpty(choice3))
            {
                MessageBox.Show("Du måste ange frågetext och minst tre svarsalternativ.");
                return;
            }

            int correctIndex = -1;
            if (ChoiceRadio1.IsChecked == true) correctIndex = 0;
            else if (ChoiceRadio2.IsChecked == true) correctIndex = 1;
            else if (ChoiceRadio3.IsChecked == true) correctIndex = 2;

            if (correctIndex < 0)
            {
                MessageBox.Show("Markera rätt svar med en radioknapp.");
                return;
            }

            // Lägg till fråga
            var question = new Question(
                questionText,
                new List<string> { choice1, choice2, choice3 },
                correctIndex);

            currentQuiz.AddQuestion(question);
            QuestionListBox.Items.Add($"{questionText} (Rätt: {question.Choices[correctIndex]})");

            // Rensa frågefälten för nästa fråga
            QuestionBox.Text = "";
            ChoiceBox1.Text = "";
            ChoiceBox2.Text = "";
            ChoiceBox3.Text = "";
            ChoiceRadio1.IsChecked = false;
            ChoiceRadio2.IsChecked = false;
            ChoiceRadio3.IsChecked = false;
        }

        // Spara quiz som JSON, CSV eller XML
        private void SaveJson_Click(object sender, RoutedEventArgs e)
        {
            SaveQuiz("JSON");
        }

        private void SaveCsv_Click(object sender, RoutedEventArgs e)
        {
            SaveQuiz("CSV");
        }

        private void SaveXml_Click(object sender, RoutedEventArgs e)
        {
            SaveQuiz("XML");
        }

        private void SaveQuiz(string format)
        {
            if (currentQuiz == null || currentQuiz.Questions.Count == 0)
            {
                MessageBox.Show("Du har inte skapat något quiz med frågor.");
                return;
            }

            var dlg = new SaveFileDialog();
            if (format == "JSON") dlg.Filter = "JSON-fil (*.json)|*.json";
            if (format == "CSV") dlg.Filter = "CSV-fil (*.csv)|*.csv";
            if (format == "XML") dlg.Filter = "XML-fil (*.xml)|*.xml";

            if (dlg.ShowDialog() != true)
                return;

            string filename = dlg.FileName;

            try
            {
                if (format == "JSON")
                    QuizStorage.SaveQuizToJson(currentQuiz, filename);

                MessageBox.Show($"Quiz sparat som {format}!");
            }
            catch
            {
                MessageBox.Show("Misslyckades med att spara filen.");
            }


        }
    }
}