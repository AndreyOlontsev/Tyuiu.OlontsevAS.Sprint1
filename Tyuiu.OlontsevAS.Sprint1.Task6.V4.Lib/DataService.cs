using tyuiu.cources.programming.interfaces.Sprint1;
namespace Tyuiu.OlontsevAS.Sprint1.Task6.V4.Lib
{
    public class DataService : ISprint1Task6V4
    {
        public string CheckDoubleN(string value)
        {
            value = value.Trim();

            if (string.IsNullOrEmpty(value))
                return "";

            char[] separators = { ' ', '.', ',', '!', '?', ';', ':', '-', '(', ')', '"', '\'' };

            string[] words = value.Split(separators, StringSplitOptions.RemoveEmptyEntries);

            var resultWords = words.Where(w => w.ToLower().Contains("нн"));

            return string.Join(" ", resultWords);
        }
    }
}