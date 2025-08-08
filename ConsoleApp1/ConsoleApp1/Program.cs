
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Добро пожаловать в казино!");
        int money = 1000;

        Random i = new Random();
        var randombetween0and36 = i.Next(0, 37);
        //uneven red
        //even black


        for (int j = 0; j < 100; j++)
        {

            randombetween0and36 = i.Next(0, 37);
            Console.Write("Ваш баланс: ");
            Console.WriteLine(money);

            Console.WriteLine("0-green;1-black;2-red");
            Console.Write("Цвет:");

            int n = Convert.ToInt32(Console.ReadLine());
            Console.Write("Ставка:");
            int stavka = Convert.ToInt32(Console.ReadLine());

            Console.Write("Ставка:");
            Console.Write(stavka);

            Console.WriteLine();
            Console.WriteLine();
            Console.Write("number: ");
            Console.WriteLine(randombetween0and36);

            Console.Write("color: ");

            if (randombetween0and36 == 0)
                Console.WriteLine("green");

            if (randombetween0and36 % 2 == 0)
                Console.WriteLine("black");

            if ((randombetween0and36 % 2 != 0) && (randombetween0and36 != 0))
                Console.WriteLine("red");

            if ((n == 1) && (randombetween0and36 % 2 == 0))
            {
                Console.WriteLine("Вы выиграли!");
                Console.WriteLine("Ваш баланс: ");
                Console.Write(money + stavka);
                money = money + stavka;
            }

            if ((n == 2) && (randombetween0and36 % 2 != 0) && (randombetween0and36 != 0))
            {
                Console.WriteLine("Вы выиграли!");
                Console.WriteLine("Ваш баланс: ");
                Console.Write(money + stavka);
                money = money + stavka;
            }

            if ((n == 0) && (randombetween0and36 == 0))
            {
                Console.WriteLine("Вы выиграли!");
                Console.WriteLine("Ваш баланс: ");
                Console.Write(money + stavka);
                money = money + stavka;
            }

            if ((n == 1) && (randombetween0and36 % 2 != 0))
            {
                Console.WriteLine("Вы проиграли!");
                Console.WriteLine("Ваш баланс: ");
                Console.Write(money - stavka);
                money = money - stavka;
            }

            if ((n == 2) && (randombetween0and36 % 2 == 0 || randombetween0and36 == 0))
            {
                Console.WriteLine("Вы проиграли!");
                Console.WriteLine("Ваш баланс: ");
                Console.Write(money - stavka);
                money = money - stavka;
            }

            if ((n == 0) && (randombetween0and36 != 0))
            {
                Console.WriteLine("Вы проиграли!");
                Console.WriteLine("Ваш баланс: ");
                Console.Write(money - stavka);
                money = money - stavka;
            }

            Console.WriteLine();
            Console.WriteLine();
        }
    }
}