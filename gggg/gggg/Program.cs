namespace mk
{
    class Program
    {
        static void Main()
        {
            if (File.Exists("questions.txt") == false)
            {
                List<string> startQuestions =
                [
                    "Укол делается раз в 30 минут, сколько времени надо на 3 укола?60",
                    "На 2 руках 10 пальцев, сколько пальцев на 5 руках?25",
                    "Горело 5 свечей, 2 потухли, сколько осталось?2",
                    "2 + 2 * 2?6",
                    "Сколько распилов нужно сделать, чтобы распилить бревно на 10 частей?9"
                ];
                foreach (string question in startQuestions)
                {
                    File.AppendAllText("questions.txt", question + "\n");
                }
            }

            List<string> questions = File.ReadAllLines("questions.txt").Where(line => !string.IsNullOrWhiteSpace(line)).ToList();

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
                    string newQuestion = Console.ReadLine().Trim().TrimEnd('?') + "?";

                    Console.WriteLine("Введите ответ:");
                    int newAnswer = Convert.ToInt32(Console.ReadLine());

                    File.AppendAllText("questions.txt",
                        $"{newQuestion}{newAnswer}{Environment.NewLine}");

                    questions = File.ReadAllLines("questions.txt").ToList();

                    Console.WriteLine("Вопрос добавлен!");
                }
                else if (choice == 4)
                {
                    for (int i = 0; i < questions.Count; i++)
                    {
                        string[] parts = questions[i].Split('?');
                        Console.WriteLine($"{i + 1}. {parts[0]} ?");
                    }

                    Console.WriteLine("Введите номер вопроса:");
                    int number = Convert.ToInt32(Console.ReadLine());

                    if (number >= 1 && number <= questions.Count)
                    {
                        List<string> newQuestions = [];

                        int j = 0;

                        for (int i = 0; i < questions.Count; i++)
                        {
                            if (i != number - 1)
                            {
                                newQuestions.Add(questions[i]);
                                j++;
                            }
                        }

                        questions = newQuestions;

                        File.WriteAllLines("questions.txt", questions);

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

        static void StartTest(string name, List<string> questions)
        {
            if (questions.Count == 0)
            {
                Console.WriteLine("Вопросов нет!");
                return;
            }

            Random random = new Random();

            for (string repeat = "да"; repeat == "да";)
            {
                int right = 0;

                int[] numbers = new int[questions.Count];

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
                    int n = numbers[i];
                    string[] parts = questions[n].Split('?');

                    Console.WriteLine($"Вопрос №{i + 1}");
                    Console.WriteLine(parts[0] + "?");

                    int answer = GetUserAnswer();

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

                int percent = right * 100 / questions.Count;

                string diagnosis;

                if (percent == 100)
                    diagnosis = "Гений";
                else if (percent >= 75)
                    diagnosis = "Талант";
                else if (percent >= 50)
                    diagnosis = "Нормальный";
                else if (percent >= 30)
                    diagnosis = "Дурак";
                else if (percent > 0)
                    diagnosis = "Кретин";
                else
                    diagnosis = "Идиот";

                Console.WriteLine("Правильных ответов: " + right);
                Console.WriteLine("Диагноз: " + diagnosis);

                File.AppendAllText("results.txt",
                    name + ";" + right + ";" + diagnosis + Environment.NewLine);

                Console.WriteLine("Не хотите ли пройти тест еще раз? ДА/НЕТ");
                repeat = Console.ReadLine()!.ToLower();
            }
        }

        static int GetUserAnswer()
        {
            while (true)
            {
                string data = Console.ReadLine();
                if (int.TryParse(data, out int guess))
                {
                    return guess;
                }
                Console.Write("Неверный формат входных данных, введите число ");
            }
        }
        static void ShowResults()
        {
            if (File.Exists("results.txt"))
            {
                Console.WriteLine();
                Console.WriteLine(string.Format("|{0, -10}|{1, -25}|{2, -10}|", "Имя", "Число верных ответов", "Диагноз"));
                Console.WriteLine("-------------------------------------------------");
                string[] result = File.ReadAllLines("results.txt");
                foreach (string line in result)
                {
                    string[] parts = line.Split(';');
                    Console.WriteLine(string.Format("|{0, -10}|{1, -25}|{2, -10}|", parts[0], parts[1], parts[2]));
                    Console.WriteLine("-------------------------------------------------");
                }
            }
            else
            {
                Console.WriteLine("Результатов пока нет");
            }
        }
    }
}