using System;
using System.IO;
using System.Linq;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.ShurlyginDS.Sprint6.Task6.V27.Lib
{
    public class DataService : ISprint6Task6V27
    {
        public string CollectTextFromFile(string path)
        {
            string text = File.ReadAllText(path);
            string[] words = text.Split(new[] { ' ', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            var filteredWords = words.Where(w => w.Contains('Н') || w.Contains('H'));

            return string.Join(" ", filteredWords);
        }
    }
}
