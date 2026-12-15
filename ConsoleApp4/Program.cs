using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var size = Console.ReadLine().Split(' ');
        int m = int.Parse(size[0]), n = int.Parse(size[1]);

        int[,] maze = new int[m, n];
        for (int i = 0; i < m; i++)
        {
            var row = Console.ReadLine().Split(' ');
            for (int j = 0; j < n; j++)
                maze[i, j] = int.Parse(row[j]);
        }

        var s = Console.ReadLine().Split(' ');
        var f = Console.ReadLine().Split(' ');

        var path = Go(maze, int.Parse(s[0]), int.Parse(s[1]),
                      int.Parse(f[0]), int.Parse(f[1]));

  
        if (path == null)
            Console.WriteLine("None");
        else
            Console.WriteLine(string.Join(" ", path));
    }

    static List<string> Go(int[,] maze, int x, int y, int fx, int fy)
    {
        if (x < 0 || x >= maze.GetLength(0) ||
            y < 0 || y >= maze.GetLength(1) ||
            maze[x, y] == 1)
            return null;
        if (x == fx && y == fy)
            return new List<string> { $"({x},{y})" };

        maze[x, y] = 1;
        var up = Go(maze, x - 1, y, fx, fy);
        if (up != null)
        {
            up.Insert(0, $"({x},{y})");
            return up;
        }

        var down = Go(maze, x + 1, y, fx, fy);
        if (down != null)
        {
            down.Insert(0, $"({x},{y})");
            return down;
        }

        var left = Go(maze, x, y - 1, fx, fy);
        if (left != null)
        {
            left.Insert(0, $"({x},{y})");
            return left;
        }

        var right = Go(maze, x, y + 1, fx, fy);
        if (right != null)
        {
            right.Insert(0, $"({x},{y})");
            return right;
        }

        return null;
    }
}