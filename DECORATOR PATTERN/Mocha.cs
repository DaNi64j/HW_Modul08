using System;

namespace Lab_Modul08
{
    public class Mocha : Beverage
    {
        public Mocha()
        {
            description = "Мокка";
        }

        public override double Cost()
        {
            return 650;
        }
    }
}