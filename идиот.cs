using System;
using System.IO;

namespace mk
{
    class Program
    {
        static void Main()
        {
            string[] questions = File.ReadAllLines("questions.txt");

            Console.WriteLine("Введите ФИО:");
            string name = Console.ReadLine()!;

            for (int choice = 0; choice != 5;)
            {
                Console.WriteLine();
                Console.WriteLine("1. Пройти тест");
                Console.WriteLine("2. Посмотреть результаты");
                Console.WriteLine("3. Добавить вопрос");
                Console.WriteLine("4. Удалить вопрос");
                Console.WriteLine("5. Выход");

                choice = Convert.ToInt32(Console.ReadLine());

                if (choice == 1)
                {
                    StartTest(name, questions);
                }
                else if (choice == 2)
                {
                    ShowResults();
                }
                else if (choice == 3)
                {
                    Console.WriteLine("Введите вопрос:");
                    string newQuestion = Console.ReadLine()!;

                    Console.WriteLine("Введите ответ:");
                    int newAnswer = Convert.ToInt32(Console.ReadLine());

                    File.AppendAllText("question.txt",
                        $"{newQuestion};{newAnswer}{Environment.NewLine}");

                    questions = File.ReadAllLines("question.txt");

                    Console.WriteLine("Вопрос добавлен!");
                }
                else if (choice == 4)
                {
                    for (int i = 0; i < questions.Length; i++)
                    {
                        string[] parts = questions[i].Split(';');
                        Console.WriteLine($"{i + 1}. {parts[0]}");
                    }

                    Console.WriteLine("Введите номер вопроса:");
                    int number = Convert.ToInt32(Console.ReadLine());

                    if (number >= 1 && number <= questions.Length)
                    {
                        string[] newQuestions = new string[questions.Length - 1];

                        int j = 0;

                        for (int i = 0; i < questions.Length; i++)
                        {
                            if (i != number - 1)
                            {
                                newQuestions[j] = questions[i];
                                j++;
                            }
                        }

                        questions = newQuestions;

                        File.WriteAllLines("question.txt", questions);

                        Console.WriteLine("Вопрос удален!");
                    }
                    else
                    {
                        Console.WriteLine("Такого вопроса нет!");
                    }
                }
                else if (choice == 5)
                {
                    Console.WriteLine("До свидания!");
                }
                else
                {
                    Console.WriteLine("Неправильный выбор!");
                }
            }
        }

        static void StartTest(string name, string[] questions)
        {
            if (questions.Length == 0)
            {
                Console.WriteLine("Вопросов нет!");
                return;
            }

            Random random = new Random();

            for (string repeat = "да"; repeat == "да";)
            {
                int right = 0;

                int[] numbers = new int[questions.Length];

                for (int i = 0; i < numbers.Length; i++)
                {
                    numbers[i] = i;
                }

                for (int i = 0; i < numbers.Length; i++)
                {
                    int j = random.Next(i, numbers.Length);

                    int temp = numbers[i];
                    numbers[i] = numbers[j];
                    numbers[j] = temp;
                }

                for (int i = 0; i < numbers.Length; i++)
                {
                    int n = numbers[i]; string[] parts = questions[n].Split(';');

                    Console.WriteLine($"Вопрос №{i + 1}");
                    Console.WriteLine(parts[0]);

                    int answer = Convert.ToInt32(Console.ReadLine());

                    int correctAnswer = Convert.ToInt32(parts[1]);

                    if (answer == correctAnswer)
                    {
                        right++;
                        Console.WriteLine("Верно!");
                    }
                    else
                    {
                        Console.WriteLine($"Неверно. Правильный ответ: {correctAnswer}");
                    }
                }

                int percent = right * 100 / questions.Length;

                string diagnosis;

                if (percent == 100)
                    diagnosis = "Гений!";
                else if (percent >= 75)
                    diagnosis = "Талант!";
                else if (percent >= 50)
                    diagnosis = "Нормальный.";
                else if (percent >= 30)
                    diagnosis = "Дурак.";
                else if (percent > 0)
                    diagnosis = "Кретин.";
                else
                    diagnosis = "Идиот.";

                Console.WriteLine("Правильных ответов: " + right);
                Console.WriteLine("Диагноз: " + diagnosis);

                File.AppendAllText("results.txt",
                    name + ";" + right + ";" + diagnosis + Environment.NewLine);

                Console.WriteLine("Не хотите ли пройти тест еще раз? ДА/НЕТ");
                repeat = Console.ReadLine()!.ToLower();
            }
        }

        static void ShowResults()
        {
            if (!File.Exists("results.txt"))
            {
                Console.WriteLine("Результатов пока нет.");
                return;
            }

            string[] res = File.ReadAllLines("results.txt");

            Console.WriteLine("-----------------------------------------------");
            Console.WriteLine("{0,-20} {1,-25} {2}",
                "ФИО", "Кол-во правильных ответов", "Диагноз");
            Console.WriteLine("-----------------------------------------------");

            for (int i = 0; i < res.Length; i++)
            {
                string[] parts = res[i].Split(';');

                Console.WriteLine("{0,-20} {1,-25} {2}",
                    parts[0], parts[1], parts[2]);
            }

            Console.WriteLine("-----------------------------------------------");
        }
    }
}

