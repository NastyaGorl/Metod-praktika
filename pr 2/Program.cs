using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr_2
{
    internal class Program
    {
        static int coffee = 10;
        static int milk = 5;
        static int sugar = 15;
        static bool MakeExcpece() 
        {
            if (coffee >= 1)
            {
                coffee -= 1;
                Console.WriteLine("Экспрессо готово!");
                return true;
            }
            else 
            {
                Console.WriteLine("Не хватает кофе");
                return false;
            }
        }
        static bool MakeLatte() 
        {
            if (coffee >= 1 && milk >= 2)
            {
                coffee -= 1;
                milk -= 2;
                Console.WriteLine("Латте готово");
                return true;
            }
            else 
            {
                Console.WriteLine("Не достаточно ингредиентов");
                if (coffee < 1)
                    Console.WriteLine("Не хватает кофе");
                if (milk < 2)
                    Console.WriteLine("Не хватает молоко");
                return false;
            }
        }
        static bool MakeCappuccino() 
        {
            if (coffee >= 1 && milk >= 1) 
            {
                coffee -= 1;
                milk -= 1;
                Console.WriteLine("Капучино");
                return true;
            }
            else
            {
                Console.WriteLine("Недостаточно ингредиентов");
                if (coffee < 1)
                    Console.WriteLine("Не хватает кофе");
                if (milk < 1)
                    Console.WriteLine("Не хватает молоко");
                return false;
            }
        }
        static bool MakeSugarwithCoffee() 
        {
            if (coffee >= 1 && sugar >= 1)
            {
                coffee -= 1;
                sugar -= 1;
                Console.WriteLine("Кофе с сахаром готово");
                return true;
            }
            else 
            {
                Console.WriteLine("Недостаточно ингредиентов");
                if (coffee < 1)
                    Console.WriteLine("Не хватает кофе");
                if (sugar < 1)
                    Console.WriteLine("Не хватает сахара");
                return false;
            }
        }
        static void ShowSource() 
        {
            Console.WriteLine("Текущие остатки: ");
            Console.WriteLine($"Кофе: {coffee} порции");
            Console.WriteLine($"Молоко: {milk} порции");
            Console.WriteLine($"Сахар: {sugar} порции");
        }
        static void AddSource() 
        {
            Console.WriteLine("Пополнение запасов");
            coffee += 10;
            milk += 5;
            sugar += 15;
            Console.WriteLine("Добавлено: +10 кофе, +5 молока, +15 сахара");
            ShowSource();
        }
        static void Main(string[] args)
        {
            int a = 0;
            while (a != 7) 
            {
                Console.WriteLine("Меню:");
                Console.WriteLine("1. Эксперссо(1 кофе, 0 молока, 0 сахара");
                Console.WriteLine("2. Латте(1 кофе, 2 молока, 0 сахара)");
                Console.WriteLine("3. Капучино(1 кофе, 1 молоко , 0 сахара)");
                Console.WriteLine("4. Добавить сахар(опционально, можно добавить 1 сахар)");
                Console.WriteLine("5. Показать остатки");
                Console.WriteLine("6. Заправить кофемашину");
                Console.WriteLine("7. Выход");
                Console.Write("Выберите дейтсвие: ");
                a = Convert.ToInt32(Console.ReadLine());
                switch (a) 
                {
                    case 1:
                        MakeExcpece();
                        break;
                    case 2:
                        MakeLatte();
                        break;
                    case 3:
                        MakeCappuccino();
                        break;
                    case 4:
                        MakeSugarwithCoffee();
                        break;
                    case 5:
                        ShowSource();
                        break;
                    case 6:
                        AddSource();
                        break;
                    case 7:
                        Console.WriteLine("Выход из программы");
                        break;




                }
            }
        }
    }
}
