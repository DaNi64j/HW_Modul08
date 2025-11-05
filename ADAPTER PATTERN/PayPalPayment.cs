using System;

namespace Lab_Modul08
{
    public class PayPalPayment : IPaymentProcessor
    {
        public void ProcessPayment(double amount)
        {
            Console.WriteLine($"Обработка платежа через PayPal: {amount} тг");
            Console.WriteLine("Платеж успешно обработан через PayPal");
        }
    }
}