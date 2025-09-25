using System;

namespace FileDZ2
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Задание 1"); // вывести на экран типы данных, мин и макс значения
            Console.WriteLine($"byte - {byte.MaxValue} - {byte.MinValue}");
            Console.WriteLine($"sbyte - {sbyte.MaxValue} - {sbyte.MinValue}");
            Console.WriteLine($"short - {short.MaxValue} - {short.MinValue}");
            Console.WriteLine($"ushort - {ushort.MaxValue} - {ushort.MinValue}");
            Console.WriteLine($"int - {int.MaxValue} - {int.MinValue}");
            Console.WriteLine($"uint - {uint.MaxValue} - {uint.MinValue}");
            Console.WriteLine($"long - {long.MaxValue} - {long.MinValue}");
            Console.WriteLine($"ulong - {ulong.MaxValue} - {ulong.MinValue}");
            Console.WriteLine($"float - {float.MaxValue} - {float.MinValue}");
            Console.WriteLine($"double - {double.MaxValue} - {double.MinValue}");
            Console.WriteLine($"decimal - {decimal.MaxValue} - {decimal.MinValue}");
            Console.WriteLine("bool - нет максимального значения - нет минимального значения");
            Console.WriteLine("char - нет максимального значения - нет минимального значения");
            Console.WriteLine("string - нет максимального значения - нет минимального значения");
            Console.WriteLine("object - нет максимального значения - нет минимального значения");

            Console.WriteLine("Задание 2"); // вывести информацию про человека: имя, город, возраст, пин-код
            Console.WriteLine("Введите имя:");
            string name = Console.ReadLine();
            Console.WriteLine("Введите город:");
            string city = Console.ReadLine();
            Console.WriteLine("Введите возраст:");
            string age = Console.ReadLine();
            Console.WriteLine("Введите пин-код:");
            string pinkod = Console.ReadLine();
            Console.WriteLine($"Ваше имя - {name}\nВаш город - {city}\nВаш возраст - {age}\nВаш пин-код - {pinkod}");

            Console.WriteLine("Задание 3"); // задача про замену букв в строке (строчные - в залавные, заглавные - в строчные)
            Console.WriteLine("Введите буквенную строку:");
            string str = Console.ReadLine();
            string strnew = "";
            for (int i = 0; i < str.Length; i++)
            {
                char a = str[i];
                if (char.IsLower(a))
                    strnew += char.ToUpper(a);
                else
                    strnew += char.ToLower(a);
            }
            Console.WriteLine(strnew);

            Console.WriteLine("Задание 4"); // задача про входящую строку
            Console.Write("Введите строку: ");
            string str1 = Console.ReadLine();
            Console.Write("Введите подстрoку:");
            string str2 = Console.ReadLine();
            Console.WriteLine((str1.Length - str1.Replace(str2, "").Length) / str2.Length);

            Console.WriteLine("Задание 5"); // задача про виски
            Console.WriteLine("Введите среднюю цену бутылки виски:");
            int price = int.Parse(Console.ReadLine());
            Console.WriteLine("Введите скидку:");
            int sale = int.Parse(Console.ReadLine());
            Console.WriteLine("Введите стоимость отпуска:");
            int priceChill = int.Parse(Console.ReadLine());
            priceChill /= price * sale;
            Console.WriteLine($"Количество бутылок виски, которые надо купить по скидке, чтобы закрыть расходы на отпуск: {(int)(priceChill * 100)}");

            Console.WriteLine("Задание 6");
            Console.WriteLine("*_*");
        }
    }
}