using System.IO;
using System.Text.Json;

namespace QuizKampen3.Models
{
    public static class QuizStorage
    {
        public static void SaveQuizToJson(Quiz quiz, string filePath)
        {
            string jsonString = JsonSerializer.Serialize(quiz, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, jsonString);
        }

        public static Quiz LoadQuizFromJson(string filePath)
        {
            string jsonString = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<Quiz>(jsonString);
        }
    }
}
