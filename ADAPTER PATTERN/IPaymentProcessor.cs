using System;

namespace Lab_Modul08
{
    public interface IPaymentProcessor
    {
        void ProcessPayment(double amount);
    }
}