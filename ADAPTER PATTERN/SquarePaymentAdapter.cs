using System;

namespace Lab_Modul08
{
    public class SquarePaymentAdapter : IPaymentProcessor
    {
        private SquarePaymentService squareService;

        public SquarePaymentAdapter(SquarePaymentService squareService)
        {
            this.squareService = squareService;
        }

        public void ProcessPayment(double amount)
        {
            squareService.ExecutePayment(amount, "тг");
        }
    }
}