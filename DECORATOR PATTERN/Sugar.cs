using System;

namespace Lab_Modul08
{
    public class Sugar : BeverageDecorator
    {
        public Sugar(Beverage beverage) : base(beverage)
        {
        }

        public override string GetDescription()
        {
            return beverage.GetDescription() + ", Сахар";
        }

        public override double Cost()
        {
            return beverage.Cost() + 20;
        }
    }
}