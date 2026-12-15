using System;
using System.Linq;

class Program
{
    static void Main()
    {
        var a = Console.ReadLine();
        var b = a.Split(' ');
        var c = b.Select(int.Parse);
        var d = c.GroupBy(n => (n / 10) * (n % 10));
        var e = d.OrderByDescending(g => g.Count());
        var f = e.First();
        Console.WriteLine(f.Count() + " " + string.Join(" ", f));

    }

}