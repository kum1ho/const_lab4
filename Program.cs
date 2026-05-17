using Lab4.Task1;
using Lab4.Task2;
using Lab4.Task3;
using Lab4.Task5;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== Task 1: Chain of Responsibility ===");
SupportMenu.RunDemo(Console.Out);

Console.WriteLine();
Console.WriteLine("=== Task 2: Mediator ===");
MediatorDemo.Run(Console.Out);

Console.WriteLine();
Console.WriteLine("=== Task 3: Observer ===");
ObserverDemo.Run(Console.Out);

Console.WriteLine();
Console.WriteLine("=== Task 5: Memento ===");
MementoDemo.Run(Console.Out);
