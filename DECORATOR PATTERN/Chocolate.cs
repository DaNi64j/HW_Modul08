using System;

namespace Lab_Modul08
{
    public class Chocolate : BeverageDecorator
    {
        public Chocolate(Beverage beverage) : base(beverage)
        {
        }

        public override string GetDescription()
        {
            return beverage.GetDescription() + ", Шоколад";
        }

        public override double Cost()
        {
            return beverage.Cost() + 80;
        }
    }
}