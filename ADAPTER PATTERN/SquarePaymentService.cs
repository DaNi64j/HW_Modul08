using System;

namespace Lab_Modul08
{
    public class SquarePaymentService
    {
        public void ExecutePayment(double price, string currency)
        {
            Console.WriteLine($"Выполнение платежа через Square: {price} {currency}");
            Console.WriteLine("Платеж через Square успешно выполнен");
        }
    }
}