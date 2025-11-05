using System;

namespace Lab_Modul08
{
    public class KaspiPaymentService
    {
        public bool Pay(double sum, string phoneNumber)
        {
            Console.WriteLine($"Оплата через Kaspi на номер {phoneNumber}: {sum} тг");
            Console.WriteLine("Оплата через Kaspi прошла успешно");
            return true;
        }
    }
}