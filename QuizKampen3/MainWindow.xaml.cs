using System.Text;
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
using QuizKampen3.Views;

namespace QuizKampen3
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Quiz currentQuiz;
        private int currentQuestionIndex = 0;
        private int correctAnswers = 0;

        public MainWindow()
        {
            InitializeComponent();
            MainContent.Content = new WelcomeUser();  // <-- Visa välkomstvyn direkt!

        }
        private void ShowWelcome_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new WelcomeUser();
        }
        private void ShowPlayQuiz_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new PlayQuizUser();
        }

        private void ShowCreateQuiz_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new CreateQuizUser();
        }

        private void ShowEditQuiz_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new EditQuizUser();
        }


    }
}