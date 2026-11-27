// See https://aka.ms/new-console-template for more information
using System;
using System.IO;
using System.Collections.Generic;

namespace PROG1
{
    internal class Program
    {
        class Question
        {
            public string text;
            public int answer;

            public Question(string text, int answer)
            {
                this.text = text;
                this.answer = answer;
            }
        }

        static void Main(string[] args)
        {
            List<Question> questions = Load();

            Console.WriteLine("Введите ваше ФИО:");
            string name = Console.ReadLine();

            int choice = 0;

            while (choice != 5)
            {
                Console.WriteLine();
                Console.WriteLine("1. Пройти тест");
                Console.WriteLine("2. Посмотреть результаты");
                Console.WriteLine("3. Добавить вопрос");
                Console.WriteLine("4. Удалить вопрос");
                Console.WriteLine("5. Выход");
                Console.WriteLine("Выберите действие:");

                while (!int.TryParse(Console.ReadLine(), out choice) ||
                       choice < 1 || choice > 5)
                {
                    Console.WriteLine("Пожалуйста, введите число от 1 до 5!");
                }

                if (choice == 1)
                {
                    StartTest(name, questions);
                }
                else if (choice == 2)
                {
                    Show();
                }
                else if (choice == 3)
                {
                    Add(questions);
                }
                else if (choice == 4)
                {
                    Delete(questions);
                }
                else if (choice == 5)
                {
                    Console.WriteLine("До свидания, " + name + "!");
                }
            }
        }

        static List<Question> Load()
        {
            List<Question> questions = new List<Question>();

            if (File.Exists("questions.txt"))
            {
                string[] lines = File.ReadAllLines("questions.txt");

                for (int i = 0; i < lines.Length; i++)
                {
                    string[] data = lines[i].Split('|');
                    int answer;

                    if (data.Length == 2 && int.TryParse(data[1], out answer))
                    {
                        questions.Add(new Question(data[0], answer));
                    }
                }
            }
            else
            {
                questions.Add(new Question("Сколько будет 2 плюс 2, умноженное на 2?", 6));
                questions.Add(new Question("Бревно нужно распилить на 10 частей. Сколько надо сделать распилов?", 9));
                questions.Add(new Question("На двух руках 10 пальцев. Сколько пальцев на 5 руках?", 25));
                questions.Add(new Question("Укол делают каждые полчаса. Сколько нужно минут для трех уколов?", 60));
                questions.Add(new Question("5 свечей горело, 2 потухли. Сколько свечей осталось?", 2));

                Save(questions);
            }

            return questions;
        }

        static void Save(List<Question> questions)
        {
            List<string> lines = new List<string>();

            for (int i = 0; i < questions.Count; i++)
            {
                lines.Add(questions[i].text + "|" + questions[i].answer);
            }

            File.WriteAllLines("questions.txt", lines);
        }

        static void StartTest(string name, List<Question> questions)
        {
            if (questions.Count == 0)
            {
                Console.WriteLine("Вопросов пока нет!");
                return;
            }

            string repeat = "да";
            Random random = new Random();

            while (repeat == "да")
            {
                int right = 0;

                List<int> numbers = new List<int>();

                for (int i = 0; i < questions.Count; i++)
                {
                    numbers.Add(i);
                }

                for (int i = 0; i < numbers.Count; i++)
                {
                    int j = random.Next(i, numbers.Count);

                    int temp = numbers[i];
                    numbers[i] = numbers[j];
                    numbers[j] = temp;
                }

                for (int i = 0; i < numbers.Count; i++)
                {
                    int number = numbers[i];

                    Console.WriteLine();
                    Console.WriteLine(questions[number].text);
                    int answerUser;

                    while (!int.TryParse(Console.ReadLine(), out answerUser))
                    {
                        Console.WriteLine("Пожалуйста, введите число!");
                    }

                    if (answerUser == questions[number].answer)
                    {
                        right++;
                    }
                }

                string diagnosis = GetDiagnosis(right, questions.Count);

                Console.WriteLine();
                Console.WriteLine("Количество правильных ответов: " + right);
                Console.WriteLine("Диагноз для " + name + ": " + diagnosis);

                SaveResult(name, right, diagnosis);

                Console.WriteLine();
                Console.WriteLine(name + ", хотите пройти тест снова? (да/нет)");

                repeat = Console.ReadLine().Trim().ToLower();

                while (repeat != "да" && repeat != "нет")
                {
                    Console.WriteLine("Введите да или нет!");
                    repeat = Console.ReadLine().Trim().ToLower();
                }
            }
        }

        static string GetDiagnosis(int right, int total)
        {
            int percent = right * 100 / total;

            if (percent == 100)
            {
                return "Гений!";
            }
            else if (percent >= 75)
            {
                return "Талант!";
            }
            else if (percent >= 50)
            {
                return "Нормальный.";
            }
            else if (percent >= 30)
            {
                return "Дурак.";
            }
            else if (percent > 0)
            {
                return "Кретин.";
            }
            else
            {
                return "Идиот.";
            }
        }

        static void SaveResult(string name, int right, string diagnosis)
        {
            if (!File.Exists("results.txt") ||
                new FileInfo("results.txt").Length == 0)
            {
                File.WriteAllText("results.txt",
                    "ФИО|Кол-во правильных ответов|Диагноз" +
                    Environment.NewLine);
            }

            File.AppendAllText("results.txt",
                name + "|" + right + "|" + diagnosis +
                Environment.NewLine);
        }

        static void Show()
        {
            if (!File.Exists("results.txt"))
            {
                Console.WriteLine("Результатов пока нет!");
                return;
            }

            string[] lines = File.ReadAllLines("results.txt");

            Console.WriteLine();
            Console.WriteLine("ФИО | Кол-во правильных ответов | Диагноз");
            Console.WriteLine("-----------------------------------------");

            for (int i = 1; i < lines.Length; i++)
            {
                string[] data = lines[i].Split('|');

                if (data.Length == 3)
                {
                    Console.WriteLine(data[0] + " | " +
                        data[1] + " | " + data[2]);
                }
            }
        }

        static void Add(List<Question> questions)
        {
            Console.WriteLine("Введите вопрос:");
            string text = Console.ReadLine();

            while (text.Trim() == "" || text.Contains("|"))
            {
                Console.WriteLine("Введите вопрос без символа |:");
                text = Console.ReadLine();
            }

            Console.WriteLine("Введите правильный ответ:");

            int answer;

            while (!int.TryParse(Console.ReadLine(), out answer))
            {
                Console.WriteLine("Пожалуйста, введите число!");
            }

            questions.Add(new Question(text, answer));

            Save(questions);

            Console.WriteLine("Вопрос добавлен!");
        }

        static void Delete(List<Question> questions)
        {
            if (questions.Count == 0)
            {
                Console.WriteLine("Вопросов нет!");
                return;
            }

            Console.WriteLine("Список вопросов:");

            for (int i = 0; i < questions.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + questions[i].text);
            }

            Console.WriteLine("Введите номер вопроса для удаления:");

            int number;

            while (!int.TryParse(Console.ReadLine(), out number) ||
                   number < 1 || number > questions.Count)
            {
                Console.WriteLine("Введите правильный номер!");
            }

            questions.RemoveAt(number - 1);

            Save(questions);

            Console.WriteLine("Вопрос удален!");
        }
    }
} 

