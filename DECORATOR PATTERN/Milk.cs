using System;

namespace Lab_Modul08
{
    public class Milk : BeverageDecorator
    {
        public Milk(Beverage beverage) : base(beverage)
        {
        }

        public override string GetDescription()
        {
            return beverage.GetDescription() + ", Молоко";
        }

        public override double Cost()
        {
            return beverage.Cost() + 50;
        }
    }
}