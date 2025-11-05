using System;

namespace Lab_Modul08
{
    public class Cappuccino : Beverage
    {
        public Cappuccino()
        {
            description = "Капучино";
        }

        public override double Cost()
        {
            return 550;
        }
    }
}