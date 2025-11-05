using System;

namespace Lab_Modul08
{
    public class Espresso : Beverage
    {
        public Espresso()
        {
            description = "Эспрессо";
        }

        public override double Cost()
        {
            return 500;
        }
    }
}