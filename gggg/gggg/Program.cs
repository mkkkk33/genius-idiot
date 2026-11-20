// See https://aka.ms/new-console-template for more information
using System;

namespace PROG1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите ваше имя:");
            string name = Console.ReadLine();

            string[] voprosy =
            {
                "Сколько будет 2 плюс 2, умноженное на 2?",
                "Бревно нужно распилить на 10 частей. Сколько надо сделать распилов?",
                "На двух руках 10 пальцев. Сколько пальцев на 5 руках?",
                "Укол делают каждые полчаса. Сколько нужно минут для трех уколов?",
                "5 свечей горело, 2 потухли. Сколько свечей осталось?"
            };

            int[] otvety = { 6, 9, 25, 60, 2 };

            Random random = new Random();

            string povtor;

            do
            {
                int kolvoPravilnyhOtvetov = 0;

                int[] nomera = { 0, 1, 2, 3, 4 };

                for (int i = 0; i < 5; i++)
                {
                    int j = random.Next(i, 5);

                    int temp = nomera[i];
                    nomera[i] = nomera[j];
                    nomera[j] = temp;
                }

                for (int i = 0; i < 5; i++)
                {
                    Console.WriteLine(voprosy[nomera[i]]);

                    int otvetPolzovatelya = int.Parse(Console.ReadLine());

                    if (otvetPolzovatelya == otvety[nomera[i]])
                    {
                        kolvoPravilnyhOtvetov++;
                    }
                }

                Console.WriteLine();
                Console.WriteLine("Количество правильных ответов: " + kolvoPravilnyhOtvetov);
                Console.WriteLine("Диагноз для " + name + ":");

                switch (kolvoPravilnyhOtvetov)
                {
                    case 5:
                        Console.WriteLine("Гений! 🧠");
                        break;

                    case 4:
                        Console.WriteLine("Талант! 🌟");
                        break;

                    case 3:
                        Console.WriteLine("Нормальный. 👍");
                        break;

                    case 2:
                        Console.WriteLine("Дурак. 🤔");
                        break;

                    case 1:
                        Console.WriteLine("Кретин. 😅");
                        break;

                    case 0:
                        Console.WriteLine("Идиот. 🙃");
                        break;
                }

                Console.WriteLine();
                Console.WriteLine(name + ", хотите пройти тест снова? (да/нет)");
                povtor = Console.ReadLine().ToLower();

            }
            while (povtor == "да");

            Console.WriteLine("Спасибо за прохождение теста, " + name + "!");
        }
    }
}
