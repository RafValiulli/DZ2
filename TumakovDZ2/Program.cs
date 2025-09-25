using System;

namespace TumakovDZ2
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Упражнение 3.1");
            Bank Actual = Bank.Actual;
            Bank Saving = Bank.Saving;
            Console.WriteLine($"Текущий счёт: {Actual}\nСберегательный счёт: {Saving}");

            Console.WriteLine("Упражнение 3.2");
            BANK ak;
            ak.Type = "Текущий счёт";
            ak.number = 1371;
            ak.Balance = 1;
            Console.WriteLine($"Номер счёта : {ak.number}\nТип счёта : {ak.Type}\nБаланс счёта : {ak.Balance}");

            Console.WriteLine("Упражнение 3.3");
            Worker Unik;
            Console.WriteLine("Введите имя");
            Unik.Name = "Гена";
            Unik.univer = Univer.КГУ;
            Console.WriteLine($"Имя: {Unik.Name}\nВУЗ: {Unik.univer}");
        }
    }
}
