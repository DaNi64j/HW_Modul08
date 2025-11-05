using System;

namespace Lab_Modul08
{
    public class StripePaymentService
    {
        public void MakeTransaction(double totalAmount)
        {
            Console.WriteLine($"Проведение транзакции через Stripe: {totalAmount} тг");
            Console.WriteLine("Транзакция успешно завершена через Stripe");
        }
    }
}