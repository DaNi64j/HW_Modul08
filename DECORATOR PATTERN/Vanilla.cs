using System;

namespace Lab_Modul08
{
    public class Vanilla : BeverageDecorator
    {
        public Vanilla(Beverage beverage) : base(beverage)
        {
        }

        public override string GetDescription()
        {
            return beverage.GetDescription() + ", Ваниль";
        }

        public override double Cost()
        {
            return beverage.Cost() + 40;
        }
    }
}