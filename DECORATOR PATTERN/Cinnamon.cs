using System;

namespace Lab_Modul08
{
    public class Cinnamon : BeverageDecorator
    {
        public Cinnamon(Beverage beverage) : base(beverage)
        {
        }

        public override string GetDescription()
        {
            return beverage.GetDescription() + ", Корица";
        }

        public override double Cost()
        {
            return beverage.Cost() + 30;
        }
    }
}