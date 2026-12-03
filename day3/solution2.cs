// Command to run: dotnet run .\day3\solution2.cs
using System.IO;
using System;

string[] lines = File.ReadAllLines("./inputs/day3_input.txt");
var points = new HashSet<(int X, int Y)>();

// Find points where #'s exist
for (int y = 0; y < lines.Length; y++)
{
    for (int x = 0; x < lines[y].Length; x++)
    {
        if (lines[y][x] == '#')
            points.Add((x, y));
    }
}

var pointList = points.ToArray();
var squares = new HashSet<string>();

// Treat each pair of points as a possible side
for (int i = 0; i < pointList.Length; i++)
{
    for (int j = i + 1; j < pointList.Length; j++)
    {
        var p = pointList[i];
        var q = pointList[j];

        int dx = q.X - p.X;
        int dy = q.Y - p.Y;

        foreach (int direction in new[] { -1, 1 })
        {
            // Rotate the side 90 degrees in either direction to get other corners
            var r = (X: p.X - direction * dy, Y: p.Y + direction * dx);
            var s = (X: q.X - direction * dy, Y: q.Y + direction * dx);

            if (!points.Contains(r) || !points.Contains(s))
                continue;

            var corners = new[] { p, q, r, s };
            Array.Sort(corners, (a, b) =>
            {
                int xComparison = a.X.CompareTo(b.X);
                return xComparison != 0
                    ? xComparison
                    : a.Y.CompareTo(b.Y);
            });

            // Sort the corners so the same square has the same key
            string key = string.Join(";", corners.Select(c => $"{c.X},{c.Y}"));
            squares.Add(key);
        }
    }
}

Console.WriteLine(squares.Count);