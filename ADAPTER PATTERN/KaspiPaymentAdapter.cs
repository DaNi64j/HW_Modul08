using System;

namespace Lab_Modul08
{
    public class KaspiPaymentAdapter : IPaymentProcessor
    {
        private KaspiPaymentService kaspiService;
        private string phoneNumber;

        public KaspiPaymentAdapter(KaspiPaymentService kaspiService, string phoneNumber)
        {
            this.kaspiService = kaspiService;
            this.phoneNumber = phoneNumber;
        }

        public void ProcessPayment(double amount)
        {
            kaspiService.Pay(amount, phoneNumber);
        }
    }
}