using System;

namespace Lab_Modul08
{
    public class StripePaymentAdapter : IPaymentProcessor
    {
        private StripePaymentService stripeService;

        public StripePaymentAdapter(StripePaymentService stripeService)
        {
            this.stripeService = stripeService;
        }

        public void ProcessPayment(double amount)
        {
            stripeService.MakeTransaction(amount);
        }
    }
}