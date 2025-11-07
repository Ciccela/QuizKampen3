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

namespace QuizKampen3.Views
{
    /// <summary>
    /// Interaction logic for PlayQuizUser.xaml
    /// </summary>
    public partial class PlayQuizUser : UserControl
    {
        private Quiz currentQuiz;
        private int currentQuestionIndex = 0;
        private int correctAnswers = 0;
        private List<Question> questionsShuffled;


        public PlayQuizUser()
        {
            InitializeComponent();
            SkapaStandardQuiz(); // <-- Lägg in frågor här
            ShuffleQuestions();
            ShowQuestion();      // <-- Visar första frågan direkt


        }

        private void SkapaStandardQuiz()
        {
            currentQuiz = new Quiz("Sverigefrågor");

            currentQuiz.AddQuestion(new Question(
                "Vad heter Sveriges huvudstad?",
                new List<string> { "Göteborg", "Stockholm", "Uppsala" }, 1
            ));
            currentQuiz.AddQuestion(new Question(
                "Vilket år gick Sverige med i EU?",
                new List<string> { "1995", "2001", "1989" }, 0
            ));
            currentQuiz.AddQuestion(new Question(
                "Vilket årtionde infördes allmän rösträtt i Sverige?",
                new List<string> { "1920-talet", "1940-talet", "1960-talet" }, 0
            ));
        }

        private void ShuffleQuestions()
        {
            // Slumpar frågorna när quizet laddats/skapats
            var rnd = new Random();
            questionsShuffled = currentQuiz.Questions.OrderBy(q => rnd.Next()).ToList();
        }

        private void ShowQuestion()
        {
            // Visa fråga (index = 0,1,2 ...)
            if (questionsShuffled == null || questionsShuffled.Count == 0 || currentQuiz == null)
            {
                QuestionText.Text = "Ingen fråga att visa.";
                QuizName.Text = "";
                Choice1.Content = "";
                Choice2.Content = "";
                Choice3.Content = "";
                return;
            }
            if (currentQuestionIndex >= questionsShuffled.Count)
            {
                // Inga fler frågor kvar!
                QuestionText.Text = "";
                Choice1.Content = "";
                Choice2.Content = "";
                Choice3.Content = "";
                QuizName.Text = "";
                return;
            }

            var question = questionsShuffled[currentQuestionIndex];
            QuizName.Text = currentQuiz.Name;
            QuestionText.Text = question.Text;
            Choice1.Content = question.Choices.ElementAtOrDefault(0) ?? "";
            Choice2.Content = question.Choices.ElementAtOrDefault(1) ?? "";
            Choice3.Content = question.Choices.ElementAtOrDefault(2) ?? "";

            // Rensa ev gammalt svar
            Choice1.IsChecked = false;
            Choice2.IsChecked = false;
            Choice3.IsChecked = false;
        }


        private void LoadQuiz_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "JSON files (*.json)|*.json",
                Title = "Välj quiz-fil"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    currentQuiz = QuizStorage.LoadQuizFromJson(openFileDialog.FileName);
                    if (currentQuiz?.Questions == null || currentQuiz.Questions.Count == 0)
                    {
                        MessageBox.Show("Quizet saknar frågor!");
                        return;
                    }
                    currentQuestionIndex = 0;
                    correctAnswers = 0;
                    ResultText.Text = "";
                    ShuffleQuestions();
                    ShowQuestion();
                }
                catch
                {
                    MessageBox.Show("Kunde inte läsa quiz-fil!");
                }
            }
        }

        private void NextQuestion_Click(object sender, RoutedEventArgs e)
        {
            if (questionsShuffled == null || currentQuestionIndex >= questionsShuffled.Count)
                return;

            int selectedIndex = -1;
            if (Choice1.IsChecked == true) selectedIndex = 0;
            else if (Choice2.IsChecked == true) selectedIndex = 1;
            else if (Choice3.IsChecked == true) selectedIndex = 2;

            if (selectedIndex == -1)
            {
                MessageBox.Show("Välj ett svar!");
                return;
            }

            var question = questionsShuffled[currentQuestionIndex];
            if (selectedIndex == question.CorrectAnswerIndex) correctAnswers++;

            int besvarade = currentQuestionIndex + 1;
            double procentRätt = besvarade > 0 ? 100.0 * correctAnswers / besvarade : 0;
            ResultText.Text = $"Rätt: {correctAnswers} av {besvarade} ({procentRätt:F0}%)";

            currentQuestionIndex++;

            if (currentQuestionIndex < questionsShuffled.Count)
            {
                ShowQuestion();
            }
            else
            {
                // Alla frågor besvarade
                ResultText.Text = $"Klart! Rätt svar: {correctAnswers} av {questionsShuffled.Count} "
                    + $"({(questionsShuffled.Count > 0 ? (correctAnswers * 100.0 / questionsShuffled.Count) : 0):F0}%)";
                QuestionText.Text = "";
                Choice1.Content = "";
                Choice2.Content = "";
                Choice3.Content = "";
                QuizName.Text = "";
                Choice1.IsChecked = false;
                Choice2.IsChecked = false;
                Choice3.IsChecked = false;
            }

        }
    }
}