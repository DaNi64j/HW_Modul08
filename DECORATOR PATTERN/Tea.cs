using System;

namespace Lab_Modul08
{
    public class Tea : Beverage
    {
        public Tea()
        {
            description = "Чай";
        }

        public override double Cost()
        {
            return 300;
        }
    }
}