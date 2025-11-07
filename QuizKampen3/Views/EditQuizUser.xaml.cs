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
    /// Interaction logic for EditQuizUser.xaml
    /// </summary>
    public partial class EditQuizUser : UserControl
    {
        private Quiz currentQuiz;
        private int selectedQuestionIndex = -1;


        public EditQuizUser()
        {
            InitializeComponent();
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
                currentQuiz = QuizStorage.LoadQuizFromJson(openFileDialog.FileName);
                QuizNameBox.Text = currentQuiz.Name;
                UpdateQuestionsList();
                ClearQuestionEditor();
                StatusText.Text = "";
            }
        }

        private void UpdateQuestionsList()
        {
            QuestionsListBox.Items.Clear();
            foreach (var q in currentQuiz.Questions)
            {
                QuestionsListBox.Items.Add(q.Text);
            }
        }

        private void ClearQuestionEditor()
        {
            QuestionTextBox.Text = "";
            Choice1TextBox.Text = "";
            Choice2TextBox.Text = "";
            Choice3TextBox.Text = "";
            CorrectComboBox.SelectedIndex = -1;
        }

        private void QuestionsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            selectedQuestionIndex = QuestionsListBox.SelectedIndex;
            if (selectedQuestionIndex < 0 || selectedQuestionIndex >= currentQuiz?.Questions.Count)
            {
                ClearQuestionEditor();
                return;
            }

            var q = currentQuiz.Questions[selectedQuestionIndex];
            QuestionTextBox.Text = q.Text;
            Choice1TextBox.Text = q.Choices[0];
            Choice2TextBox.Text = q.Choices[1];
            Choice3TextBox.Text = q.Choices[2];
            CorrectComboBox.SelectedIndex = q.CorrectAnswerIndex;
        }

        private void SaveQuestion_Click(object sender, RoutedEventArgs e)
        {
            if (currentQuiz == null || selectedQuestionIndex < 0 || selectedQuestionIndex >= currentQuiz.Questions.Count)
            {
                MessageBox.Show("Ingen fråga vald.");
                return;
            }

            string text = QuestionTextBox.Text;
            string ch1 = Choice1TextBox.Text;
            string ch2 = Choice2TextBox.Text;
            string ch3 = Choice3TextBox.Text;
            int correct = CorrectComboBox.SelectedIndex;

            if (string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(ch1) ||
                string.IsNullOrWhiteSpace(ch2) || string.IsNullOrWhiteSpace(ch3) || correct == -1)
            {
                MessageBox.Show("Fyll i allt för frågan!");
                return;
            }

            currentQuiz.Questions[selectedQuestionIndex] = new Question(text, new List<string> { ch1, ch2, ch3 }, correct);
            UpdateQuestionsList();
            QuestionsListBox.SelectedIndex = selectedQuestionIndex;
            StatusText.Text = "Fråga uppdaterad!";
        }

        private void DeleteQuestion_Click(object sender, RoutedEventArgs e)
        {
            if (currentQuiz == null || selectedQuestionIndex < 0 || selectedQuestionIndex >= currentQuiz.Questions.Count)
            {
                MessageBox.Show("Ingen fråga vald.");
                return;
            }

            currentQuiz.Questions.RemoveAt(selectedQuestionIndex);
            UpdateQuestionsList();
            ClearQuestionEditor();
            StatusText.Text = "Fråga borttagen!";
        }

        private void SaveQuiz_Click(object sender, RoutedEventArgs e)
        {
            if (currentQuiz == null || currentQuiz.Questions.Count == 0)
            {
                MessageBox.Show("Ladda ett quiz först och se till att det finns minst en fråga.");
                return;
            }

            var saveDialog = new SaveFileDialog
            {
                Filter = "JSON files (*.json)|*.json",
                Title = "Spara quiz"
            };

            if (saveDialog.ShowDialog() == true)
            {
                QuizStorage.SaveQuizToJson(currentQuiz, saveDialog.FileName);
                StatusText.Text = "Quiz sparat!";
            }
        }
    }
}
