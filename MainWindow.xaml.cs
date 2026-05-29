using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Microsoft.Win32;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace pr17_Yanitzki
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        string filePath = "";
        public MainWindow()
        {
            InitializeComponent();
        }

        private void OpenFile_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Text files (*.txt)|*.txt";

            if (dialog.ShowDialog() == true)
            {
                filePath = dialog.FileName;
                FilePathTextBox.Text = filePath;
                FilePathTextBox.Foreground = System.Windows.Media.Brushes.Black;
            }

        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            OutputBox.Clear();

            if (string.IsNullOrEmpty(filePath))
            {
                OutputBox.Text = "Выберите текстовый файл!";
                return;
            }

            if (string.IsNullOrWhiteSpace(WordBox.Text))
            {
                OutputBox.Text = "Введите слово для поиска!";
                return;
            }

            string text = File.ReadAllText(filePath);
            string word = WordBox.Text;
            int count = text.ToLower()
                .Split(new char[] { ' ', '.', ',', '!', '?' },
                       StringSplitOptions.RemoveEmptyEntries)
                .Count(w => w == word.ToLower());
            OutputBox.Text = $"Найдено {count} вхождений слова \"{word}\"";
        }

        private void MenuItem_Click_1(object sender, RoutedEventArgs e)
        {
            OutputBox.Clear();

            if (string.IsNullOrWhiteSpace(InputBox.Text))
            {
                OutputBox.Text = "Введите строки через пробел и символ '/'";
                return;
            }

            string[] arr = InputBox.Text.Split(new char[] { ' ', '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            if (!arr.Contains("/"))
            {
                OutputBox.Text = "Нет символа '/' в массиве!";
                return;
            }

            var digits = arr.SelectMany(s => s.Where(char.IsDigit));
            OutputBox.Text = "Цифры: " + string.Join(", ", digits);
            OutputBox.Text += "\nКоличество: " + digits.Count();

            int slashIndex = Array.IndexOf(arr, "/");
            var before = arr.Take(slashIndex);
            OutputBox.Text += "\n\nДо '/':\n" + string.Join(", ", before);

            var after = arr.Skip(slashIndex + 1).Select(x => new string(x.Select(c => char.IsLower(c) ? char.ToUpper(c) : char.ToLower(c)).ToArray())).ToList();

            OutputBox.Text += "\n\nПосле '/':\n" + string.Join(", ", after);

            File.WriteAllLines("result.txt", after);
        }


        /*var freq = numbers.GroupBy(n => n)
                                  .Select(g => new { Number = g.Key, Count = g.Count() })
                                  .ToList();*/

        //вывести числа начиная со второго элемента кратное пяти которое больше 3 и отсортировать в обратном порядке
        private void MenuItem_Click_2(object sender, RoutedEventArgs e)
        {
            OutputBox.Clear();

            try
            {
                double[] numbers = InputBox.Text
                    .Split(new char[] { ' ', ',', ';', '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(double.Parse)
                    .ToArray();

                if (numbers.Length == 0)
                {
                    OutputBox.Text = "Введите числа!";
                    return;
                }

                var result = numbers
                    .Skip(1)                                
                    .Where(n => n % 5 == 0 && n > 3)      
                    .OrderByDescending(n => n)                                   
                    .ToList();

                if (result.Count > 0)
                {
                    OutputBox.Text += string.Join(", ", result);
                }
                else
                {
                    OutputBox.Text += "Нет чисел, соответствующих условиям.";
                }

/*                OutputBox.Text = "Число - Частота\n";
                foreach (var f in freq)
                {
                    OutputBox.Text += $"{f.Number} - {f.Count}\n";
                }

                var newArray = numbers.Select(n => n * freq.FirstOrDefault(f => f.Number == n).Count).ToArray();

                OutputBox.Text += "\nНовый массив (число * частоту):\n";
                OutputBox.Text += string.Join(", ", newArray);*/
            }
            catch (FormatException)
            {
                OutputBox.Text = "Ошибка: Введите числа через пробел!\nПример: 5,1 1,3 9,2 2 3 5,1 3";
            }
            catch (Exception ex)
            {
                OutputBox.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void MenuItem_Click_3(object sender, RoutedEventArgs e)
        {
            OutputBox.Clear();

            if (string.IsNullOrEmpty(filePath))
            {
                OutputBox.Text = "Выберите текстовый файл!";
                return;
            }

            if (!long.TryParse(InputBox.Text, out long n))
            {
                OutputBox.Text = "Введите число в поле ввода!";
                return;
            }

            try
            {
                string[] lines = File.ReadAllLines(filePath);
                var countries = new List<dynamic>();

                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    string cleanLine = System.Text.RegularExpressions.Regex.Replace(line, @"[^\w\s]", "");
                    string[] parts = cleanLine.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

                    string name = parts[0];

                    string popString = System.Text.RegularExpressions.Regex.Replace(string.Concat(parts.Skip(1)), @"[^0-9]", "");

                    if (string.IsNullOrEmpty(popString))
                    {
                        OutputBox.Text += $"Ошибка: нет числа в строке: {line}\n";
                        continue;
                    }

                    long population = long.Parse(popString);
                    countries.Add(new { Name = name, Population = population });
                }

                var result = countries
                    .Where(c => c.Population > n)
                    .OrderBy(c => c.Name.Length)
                    .ThenBy(c => c.Name)
                    .ToList();

                if (result.Count == 0)
                {
                    OutputBox.Text = $"Нет стран с населением больше {n}";
                    return;
                }

                OutputBox.Text = $"Страны с населением больше {n}:\n";
                foreach (var c in result)
                {
                    OutputBox.Text += $"{c.Name} {c.Population}\n";
                }
            }
            catch (Exception ex)
            {
                OutputBox.Text = $"Ошибка: {ex.Message}";
            }
        }
    }
}
