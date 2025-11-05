using System;

namespace Lab_Modul08
{
    public class Syrup : BeverageDecorator
    {
        private string flavor;

        public Syrup(Beverage beverage, string flavor) : base(beverage)
        {
            this.flavor = flavor;
        }

        public override string GetDescription()
        {
            return beverage.GetDescription() + ", Сироп " + flavor;
        }

        public override double Cost()
        {
            return beverage.Cost() + 60;
        }
    }
}