using System;

namespace Lab_Modul08
{
    public class WhippedCream : BeverageDecorator
    {
        public WhippedCream(Beverage beverage) : base(beverage)
        {
        }

        public override string GetDescription()
        {
            return beverage.GetDescription() + ", Взбитые сливки";
        }

        public override double Cost()
        {
            return beverage.Cost() + 70;
        }
    }
}