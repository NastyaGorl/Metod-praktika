using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr_1
{
    internal class Program
    {
        static bool CheckLength(string password) 
        {
            List<char> md = new List<char>(password);
            if (md.Count >= 8)
            {
                return true;
            }
            else 
            {
                return false;
            }
        }
        static bool CheckSifra(string password) 
        {
            List<char> cd = new List<char>(password);
            bool a = false;
            foreach (var c in cd) 
            {
                if (c >= '\u0030' && c <= '\u0039') 
                {
                    a = true;
                    break;
                }
                else 
                {
                    a = false;
                }
            }
            return a;
        }
        static bool CheckUpper(string password) 
        {
            List<char> nw = new List<char>(password);
            bool a = false;
            foreach ( var n in nw) 
            {
                if (n >= '\u0041' && n <= '\u005A') 
                {
                    a = true;
                    break;
                }
                else 
                {
                    a = false;
                }
            }
            return a;
        }
        static bool IsPasswordStrong(string password) 
        {
            bool lenht = CheckLength(password);
            bool digit = CheckSifra(password);
            bool upper = CheckUpper(password);
            return lenht && digit && upper;
        }
        static void PrintPasswordReport(string password) 
        {
            bool lenht = CheckLength(password);
            bool digit = CheckSifra(password);
            bool upper = CheckUpper(password);
            bool over = IsPasswordStrong(password);
            Console.WriteLine("Отчет о проверке");
            if (lenht)
                Console.WriteLine("Длина: не менее 8 символов: да");
            else
                Console.WriteLine("Длина: меннее 8 символом: нет");
            if (digit)
                Console.WriteLine("Есть хотя бы одна цифра");
            else
                Console.WriteLine("Нет ни одной цифры");
            if (upper)
                Console.WriteLine("Есть хотя бы одна заглавная буква");
            else
                Console.WriteLine("Нет заглавных букв");
            Console.WriteLine();
            Console.WriteLine("");
            if (over)
                Console.WriteLine("Пароль надежный. Можно использовать");
            else
                Console.WriteLine("Пароль ненадежный.Придумайте другой");
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Введите ваш пароль: ");
            string password = Console.ReadLine();
            PrintPasswordReport(password);
        }
    }
}
