using System;

namespace Lab_Modul08
{
    public class Latte : Beverage
    {
        public Latte()
        {
            description = "Латте";
        }

        public override double Cost()
        {
            return 600;
        }
    }
}