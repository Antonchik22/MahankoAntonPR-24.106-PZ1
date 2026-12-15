using System;
using System.Linq;

class Program
{
    static void Main()
    {
        var a = Console.ReadLine();
        var b = Console.ReadLine();
        var x = string.Concat(a.OrderBy(c => c));
        var y = string.Concat(b.OrderBy(c => c));
        Console.WriteLine(x == y ? "ДА" : "НЕТ");
    }
}