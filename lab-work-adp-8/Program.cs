

using lab_work_adp_8.Task1;
using lab_work_adp_8.Task1.decorators;
using lab_work_adp_8.Task2;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

void TestTask1()
{
    // === Тест 1 ===
    Console.WriteLine("Тест 1: Кофе + Молоко + Сахар + Шоколад");
    IBeverage order1 = new Coffee();
    order1 = new MilkDecorator(order1);
    order1 = new SugarDecorator(order1);
    order1 = new ChocolateDecorator(order1);
    Console.WriteLine($"{order1.GetDescription()} → {order1.GetCost():F1} ₸");

    // === Тест 2 ===
    Console.WriteLine("\nТест 2: Кофе + Ваниль + Корица");
    IBeverage order2 = new Coffee();
    order2 = new VanillaDecorator(order2);
    order2 = new CinnamonDecorator(order2);
    Console.WriteLine($"{order2.GetDescription()} → {order2.GetCost():F1} ₸");

    // === Тест 3 ===
    Console.WriteLine("\nТест 3: Кофе + Молоко + Шоколад + Сахар + Ваниль");
    IBeverage order3 = new Coffee();
    order3 = new MilkDecorator(order3);
    order3 = new ChocolateDecorator(order3);
    order3 = new SugarDecorator(order3);
    order3 = new VanillaDecorator(order3);
    Console.WriteLine($"{order3.GetDescription()} → {order3.GetCost():F1} ₸");
}

void TestTask2()
{
    Console.WriteLine("=== Паттерн Адаптер: Платёжные системы ===\n");

    var amount = 25000.0;

    IPaymentProcessor internalProc = new InternalPaymentProcessor();
    ExecutePayment(internalProc, amount, "Внутренняя");

    IPaymentProcessor adapterA = new PaymentAdapterA(new ExternalPaymentSystemA());
    ExecutePayment(adapterA, amount, "Система A");

    IPaymentProcessor adapterB = new PaymentAdapterB(new ExternalPaymentSystemB());
    ExecutePayment(adapterB, amount, "Система B");
}

void ExecutePayment(IPaymentProcessor processor, double amount, string name)
{
    Console.WriteLine($"→ [{name}] Оплата {amount:F0} ₸:");
    processor.ProcessPayment(amount);
    processor.RefundPayment(amount * 0.5);
    Console.WriteLine();
}

TestTask1();
TestTask2();