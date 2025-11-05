using System;

namespace Lab_Modul08
{
    public abstract class Beverage
    {
        protected string description = "Неизвестный напиток";

        public virtual string GetDescription()
        {
            return description;
        }

        public abstract double Cost();
    }
}