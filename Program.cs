using System;

namespace Lab_Modul08
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\nВЫБЕРИТЕ ПАТТЕРН ДЛЯ ТЕСТИРОВАНИЯ:");
                Console.WriteLine("1. Decorator (Кафе - напитки с добавками)");
                Console.WriteLine("2. Adapter (Система оплаты)");
                Console.WriteLine("0. Выход");
                Console.Write("\nВаш выбор: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        TestDecorator();
                        break;
                    case "2":
                        TestAdapter();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор");
                        break;
                }
            }
        }

        static void TestDecorator()
        {
            Console.WriteLine("\n=== ТЕСТ DECORATOR (КАФЕ) ===");

            // Заказ 1: Простой эспрессо
            Console.WriteLine("\n--- Заказ 1 ---");
            Beverage beverage1 = new Espresso();
            Console.WriteLine($"{beverage1.GetDescription()}");
            Console.WriteLine($"Стоимость: {beverage1.Cost()} тг");

            // Заказ 2: Эспрессо с молоком
            Console.WriteLine("\n--- Заказ 2 ---");
            Beverage beverage2 = new Espresso();
            beverage2 = new Milk(beverage2);
            Console.WriteLine($"{beverage2.GetDescription()}");
            Console.WriteLine($"Стоимость: {beverage2.Cost()} тг");

            // Заказ 3: Эспрессо с молоком и сахаром
            Console.WriteLine("\n--- Заказ 3 ---");
            Beverage beverage3 = new Espresso();
            beverage3 = new Milk(beverage3);
            beverage3 = new Sugar(beverage3);
            Console.WriteLine($"{beverage3.GetDescription()}");
            Console.WriteLine($"Стоимость: {beverage3.Cost()} тг");

            // Заказ 4: Латте с взбитыми сливками и ванильным сиропом
            Console.WriteLine("\n--- Заказ 4 ---");
            Beverage beverage4 = new Latte();
            beverage4 = new WhippedCream(beverage4);
            beverage4 = new Syrup(beverage4, "ванильный");
            Console.WriteLine($"{beverage4.GetDescription()}");
            Console.WriteLine($"Стоимость: {beverage4.Cost()} тг");

            // Заказ 5: Мокка с шоколадом, взбитыми сливками и корицей
            Console.WriteLine("\n--- Заказ 5 ---");
            Beverage beverage5 = new Mocha();
            beverage5 = new Chocolate(beverage5);
            beverage5 = new WhippedCream(beverage5);
            beverage5 = new Cinnamon(beverage5);
            Console.WriteLine($"{beverage5.GetDescription()}");
            Console.WriteLine($"Стоимость: {beverage5.Cost()} тг");

            // Заказ 6: Чай с молоком, сахаром и ванилью
            Console.WriteLine("\n--- Заказ 6 ---");
            Beverage beverage6 = new Tea();
            beverage6 = new Milk(beverage6);
            beverage6 = new Sugar(beverage6);
            beverage6 = new Vanilla(beverage6);
            Console.WriteLine($"{beverage6.GetDescription()}");
            Console.WriteLine($"Стоимость: {beverage6.Cost()} тг");

            // Заказ 7: Капучино с карамельным сиропом, молоком и сахаром
            Console.WriteLine("\n--- Заказ 7 ---");
            Beverage beverage7 = new Cappuccino();
            beverage7 = new Syrup(beverage7, "карамельный");
            beverage7 = new Milk(beverage7);
            beverage7 = new Sugar(beverage7);
            Console.WriteLine($"{beverage7.GetDescription()}");
            Console.WriteLine($"Стоимость: {beverage7.Cost()} тг");

            // Заказ 8: Латте с максимальным количеством добавок
            Console.WriteLine("\n--- Заказ 8 (премиум) ---");
            Beverage beverage8 = new Latte();
            beverage8 = new Milk(beverage8);
            beverage8 = new Chocolate(beverage8);
            beverage8 = new WhippedCream(beverage8);
            beverage8 = new Syrup(beverage8, "лесной орех");
            beverage8 = new Vanilla(beverage8);
            beverage8 = new Cinnamon(beverage8);
            beverage8 = new Sugar(beverage8);
            Console.WriteLine($"{beverage8.GetDescription()}");
            Console.WriteLine($"Стоимость: {beverage8.Cost()} тг");

            Console.WriteLine("\nНажмите Enter...");
            Console.ReadLine();
        }

        static void TestAdapter()
        {
            Console.WriteLine("\n=== ТЕСТ ADAPTER (СИСТЕМА ОПЛАТЫ) ===");

            double orderAmount = 5000;

            // Оплата через PayPal
            Console.WriteLine("\n--- Оплата через PayPal ---");
            IPaymentProcessor paypalProcessor = new PayPalPayment();
            paypalProcessor.ProcessPayment(orderAmount);

            // Оплата через Stripe (используем адаптер)
            Console.WriteLine("\n--- Оплата через Stripe ---");
            StripePaymentService stripeService = new StripePaymentService();
            IPaymentProcessor stripeProcessor = new StripePaymentAdapter(stripeService);
            stripeProcessor.ProcessPayment(orderAmount);

            // Оплата через Square (используем адаптер)
            Console.WriteLine("\n--- Оплата через Square ---");
            SquarePaymentService squareService = new SquarePaymentService();
            IPaymentProcessor squareProcessor = new SquarePaymentAdapter(squareService);
            squareProcessor.ProcessPayment(orderAmount);

            // Оплата через Kaspi (используем адаптер)
            Console.WriteLine("\n--- Оплата через Kaspi ---");
            KaspiPaymentService kaspiService = new KaspiPaymentService();
            IPaymentProcessor kaspiProcessor = new KaspiPaymentAdapter(kaspiService, "+77051234567");
            kaspiProcessor.ProcessPayment(orderAmount);

            // Демонстрация единого интерфейса
            Console.WriteLine("\n--- Демонстрация единого интерфейса ---");
            Console.WriteLine("Обработка нескольких платежей через единый интерфейс:");

            IPaymentProcessor[] processors = new IPaymentProcessor[]
            {
                new PayPalPayment(),
                new StripePaymentAdapter(new StripePaymentService()),
                new SquarePaymentAdapter(new SquarePaymentService()),
                new KaspiPaymentAdapter(new KaspiPaymentService(), "+77001234567")
            };

            double testAmount = 1500;
            foreach (var processor in processors)
            {
                Console.WriteLine();
                processor.ProcessPayment(testAmount);
            }

            Console.WriteLine("\nНажмите Enter...");
            Console.ReadLine();
        }
    }
}