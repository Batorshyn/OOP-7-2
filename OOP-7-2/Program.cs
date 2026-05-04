
using System.Text;

using OOP_7_2;


Console.OutputEncoding = Encoding.UTF8;

Mammal bear = new Mammal("Ведмідь", 300.5, "Ліс", true, true, 37.5);
Console.WriteLine(bear.PrintInfo());

Fish shark = new Fish("Акула", 800.0, "Океан", true);
Console.WriteLine(shark.PrintInfo());

Bird chicken = new Bird("Курка", 2.5, "Ферма", false, false);
Console.WriteLine(chicken.PrintInfo());