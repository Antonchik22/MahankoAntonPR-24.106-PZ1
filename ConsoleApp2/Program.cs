using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var stack = new Stack<double>();

        foreach (var x in Console.ReadLine().Split(' '))
        {
            if (double.TryParse(x, out double n))
            {
                stack.Push(n);
            }
            else
            {
                var b = stack.Pop();
                var a = stack.Pop();
                if (x == "+")
                {
                    stack.Push(a + b);
                }
                else if (x == "-")
                {
                    stack.Push(a - b);
                }
                else if (x == "*")
                {
                    stack.Push(a * b);
                }
                else if (x == "/")
                {
                    stack.Push(a / b);
                }
                else 
                {
                    stack.Push(Math.Pow(a, b));
                }
            }
        }

        Console.WriteLine(stack.Pop());
    }
}