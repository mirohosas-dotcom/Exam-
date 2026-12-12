using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
namespace Dictionaries
{
    class Word
    {
        public string Name { get; set; }
        public List<string> Translations { get; set; }

        public Word()
        {
            Name = "";
            Translations = new List<string>();
        }
    }

    class DictionaryData
    {
        public string Type { get; set; }
        public List<Word> Words { get; set; }

        public DictionaryData()
        {
            Type = "";
            Words = new List<Word>();
        }
    }
    internal class Program
    {
        static List<DictionaryData> dictionaries = new List<DictionaryData>();
        static string folder = "Dictionaries";

        static void Main(string[] args)
        {
            Directory.CreateDirectory(folder);
            LoadDictionaries();

            if (dictionaries.Count == 0)
            {
                CreateExampleDictionaries();
            }

            while (true)
            {
                Console.WriteLine("\n===== СЛОВНИКИ =====");
                Console.WriteLine("1. Створити словник");
                Console.WriteLine("2. Вибрати словник");
                Console.WriteLine("3. Переглянути словники");
                Console.WriteLine("0. Вихід");

                Console.Write("Ваш вибір: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                    CreateDictionary();
                else if (choice == "2")
                    SelectDictionary();
                else if (choice == "3")
                    ShowDictionaries();
                else if (choice == "0")
                    break;
                else
                    Console.WriteLine("Неправильний вибір!");
            }
        }

        static void CreateExampleDictionaries()
        {
            DictionaryData english = new DictionaryData();
            english.Type = "Англо-Український";
            AddExampleWord(english, "Apple", "Яблуко");
            AddExampleWord(english, "Book", "Книга", "Підручник");
            AddExampleWord(english, "House", "Будинок", "Дім");
            AddExampleWord(english, "Water", "Вода");
            AddExampleWord(english, "School", "Школа");
            dictionaries.Add(english);
            SaveDictionary(english);

            DictionaryData ukrainian = new DictionaryData();
            ukrainian.Type = "Українсько-Англійський";
            AddExampleWord(ukrainian, "Привіт", "Hello", "Hi");
            AddExampleWord(ukrainian, "Дякую", "Thank you");
            AddExampleWord(ukrainian, "Будинок", "House", "Home");
            AddExampleWord(ukrainian, "Машина", "Car");
            AddExampleWord(ukrainian, "Книга", "Book");
            dictionaries.Add(ukrainian);
            SaveDictionary(ukrainian);

            DictionaryData german = new DictionaryData();
            german.Type = "Німецько-Український";
            AddExampleWord(german, "Hallo", "Привіт");
            AddExampleWord(german, "Danke", "Дякую");
            AddExampleWord(german, "Wasser", "Вода");
            AddExampleWord(german, "Haus", "Будинок");
            AddExampleWord(german, "Buch", "Книга");
            dictionaries.Add(german);
            SaveDictionary(german);

            DictionaryData french = new DictionaryData();
            french.Type = "Французько-Український";
            AddExampleWord(french, "Bonjour", "Добрий день");
            AddExampleWord(french, "Merci", "Дякую");
            AddExampleWord(french, "Maison", "Будинок");
            AddExampleWord(french, "Livre", "Книга");
            AddExampleWord(french, "Eau", "Вода");
            dictionaries.Add(french);
            SaveDictionary(french);

            DictionaryData russian = new DictionaryData();
            russian.Type = "Російсько-Український";
            AddExampleWord(russian, "Привет", "Привіт");
            AddExampleWord(russian, "Спасибо", "Дякую");
            AddExampleWord(russian, "Книга", "Книга");
            AddExampleWord(russian, "Вода", "Вода");
            AddExampleWord(russian, "Дом", "Будинок", "Дім");
            dictionaries.Add(russian);
            SaveDictionary(russian);
        }

        static void AddExampleWord(DictionaryData dictionary, string name, params string[] translations)
        {
            Word word = new Word();
            word.Name = name;

            foreach (string translation in translations)
            {
                word.Translations.Add(translation);
            }

            dictionary.Words.Add(word);
        }

        static void CreateDictionary()
        {
            Console.Write("Введіть тип словника: ");
            string type = Console.ReadLine();

            DictionaryData dictionary = new DictionaryData();
            dictionary.Type = type;

            dictionaries.Add(dictionary);
            SaveDictionary(dictionary);

            Console.WriteLine("Словник створено!");
        }

        static void ShowDictionaries()
        {
            if (dictionaries.Count == 0)
            {
                Console.WriteLine("Словників поки немає.");
                return;
            }

            for (int i = 0; i < dictionaries.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + dictionaries[i].Type);
            }
        }

        static void SelectDictionary()
        {
            ShowDictionaries();

            if (dictionaries.Count == 0)
                return;

            Console.Write("Виберіть номер словника: ");

            if (!int.TryParse(Console.ReadLine(), out int number))
                return;

            if (number < 1 || number > dictionaries.Count)
                return;

            DictionaryData dictionary = dictionaries[number - 1];

            while (true)
            {
                Console.WriteLine("\n===== " + dictionary.Type + " =====");
                Console.WriteLine("1. Додати слово");
                Console.WriteLine("2. Замінити слово");
                Console.WriteLine("3. Замінити переклад");
                Console.WriteLine("4. Видалити слово");
                Console.WriteLine("5. Видалити переклад");
                Console.WriteLine("6. Знайти переклад");
                Console.WriteLine("7. Переглянути всі слова");
                Console.WriteLine("8. Експортувати слово у файл");
                Console.WriteLine("0. Назад");

                Console.Write("Ваш вибір: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                    AddWord(dictionary);
                else if (choice == "2")
                    EditWord(dictionary);
                else if (choice == "3")
                    EditTranslation(dictionary);
                else if (choice == "4")
                    DeleteWord(dictionary);
                else if (choice == "5")
                    DeleteTranslation(dictionary);
                else if (choice == "6")
                    SearchWord(dictionary);
                else if (choice == "7")
                    ShowWords(dictionary);
                else if (choice == "8")
                    ExportWord(dictionary);
                else if (choice == "0")
                    break;
                else
                    Console.WriteLine("Неправильний вибір!");
            }
        }

        static void AddWord(DictionaryData dictionary)
        {
            Console.Write("Введіть слово: ");
            string name = Console.ReadLine();

            Word word = FindWord(dictionary, name);

            if (word == null)
            {
                word = new Word();
                word.Name = name;
                dictionary.Words.Add(word);
            }

            Console.Write("Введіть переклад: ");
            string translation = Console.ReadLine();

            if (!word.Translations.Contains(translation))
                word.Translations.Add(translation);

            SaveDictionary(dictionary);
            Console.WriteLine("Слово та переклад додано!");
        }

        static void EditWord(DictionaryData dictionary)
        {
            Console.Write("Яке слово потрібно замінити? ");
            string oldName = Console.ReadLine();

            Word word = FindWord(dictionary, oldName);

            if (word == null)
            {
                Console.WriteLine("Слово не знайдено!");
                return;
            }

            Console.Write("Введіть нове слово: ");
            word.Name = Console.ReadLine();

            SaveDictionary(dictionary);
            Console.WriteLine("Слово замінено!");
        }

        static void EditTranslation(DictionaryData dictionary)
        {
            Console.Write("Введіть слово: ");
            string name = Console.ReadLine();

            Word word = FindWord(dictionary, name);

            if (word == null)
            {
                Console.WriteLine("Слово не знайдено!");
                return;
            }

            ShowTranslations(word);

            Console.Write("Введіть старий переклад: ");
            string oldTranslation = Console.ReadLine();

            int index = word.Translations.IndexOf(oldTranslation);

            if (index == -1)
            {
                Console.WriteLine("Переклад не знайдено!");
                return;
            }

            Console.Write("Введіть новий переклад: ");
            word.Translations[index] = Console.ReadLine();

            SaveDictionary(dictionary);
            Console.WriteLine("Переклад замінено!");
        }

        static void DeleteWord(DictionaryData dictionary)
        {
            Console.Write("Введіть слово для видалення: ");
            string name = Console.ReadLine();

            Word word = FindWord(dictionary, name);

            if (word == null)
            {
                Console.WriteLine("Слово не знайдено!");
                return;
            }

            dictionary.Words.Remove(word);
            SaveDictionary(dictionary);

            Console.WriteLine("Слово та всі його переклади видалено!");
        }

        static void DeleteTranslation(DictionaryData dictionary)
        {
            Console.Write("Введіть слово: ");
            string name = Console.ReadLine();

            Word word = FindWord(dictionary, name);

            if (word == null)
            {
                Console.WriteLine("Слово не знайдено!");
                return;
            }

            if (word.Translations.Count <= 1)
            {
                Console.WriteLine("Не можна видалити останній переклад!");
                return;
            }

            ShowTranslations(word);

            Console.Write("Введіть переклад для видалення: ");
            string translation = Console.ReadLine();

            if (word.Translations.Remove(translation))
            {
                SaveDictionary(dictionary);
                Console.WriteLine("Переклад видалено!");
            }
            else
            {
                Console.WriteLine("Переклад не знайдено!");
            }
        }

        static void SearchWord(DictionaryData dictionary)
        {
            Console.Write("Введіть слово для пошуку: ");
            string name = Console.ReadLine();

            Word word = FindWord(dictionary, name);

            if (word == null)
            {
                Console.WriteLine("Слово не знайдено!");
                return;
            }

            ShowTranslations(word);
        }

        static void ShowWords(DictionaryData dictionary)
        {
            if (dictionary.Words.Count == 0)
            {
                Console.WriteLine("Словник порожній.");
                return;
            }

            foreach (Word word in dictionary.Words)
            {
                ShowTranslations(word);
            }
        }

        static void ShowTranslations(Word word)
        {
            Console.WriteLine("\nСлово: " + word.Name);

            foreach (string translation in word.Translations)
            {
                Console.WriteLine("Переклад: " + translation);
            }
        }

        static void ExportWord(DictionaryData dictionary)
        {
            Console.Write("Введіть слово для експорту: ");
            string name = Console.ReadLine();

            Word word = FindWord(dictionary, name);

            if (word == null)
            {
                Console.WriteLine("Слово не знайдено!");
                return;
            }

            string result = "Слово: " + word.Name + "\n";

            foreach (string translation in word.Translations)
            {
                result += "Переклад: " + translation + "\n";
            }

            string fileName = "Result_" + Guid.NewGuid().ToString("N") + ".txt";

            File.WriteAllText(fileName, result);

            Console.WriteLine("Результат збережено у файлі " + fileName);
        }

        static Word FindWord(DictionaryData dictionary, string name)
        {
            foreach (Word word in dictionary.Words)
            {
                if (word.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                    return word;
            }

            return null;
        }

        static void SaveDictionary(DictionaryData dictionary)
        {
            string json = JsonSerializer.Serialize(dictionary);

            string fileName = Path.Combine(
                folder,
                dictionaries.IndexOf(dictionary) + ".json");

            File.WriteAllText(fileName, json);
        }
        static void LoadDictionaries()
        {
            string[] files = Directory.GetFiles(folder, "*.json");

            foreach (string file in files)
            {
                string json = File.ReadAllText(file);
                DictionaryData dictionary = JsonSerializer.Deserialize<DictionaryData>(json);
                if (dictionary != null)
                    dictionaries.Add(dictionary);
            }
        }
    }
}