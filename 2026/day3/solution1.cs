// Command to run: dotnet run .\day3\solution1.cs

/*
Idea:
- Find # (matrix of 0s and 1s), find distance to next #, is there another # that distance down from each, if yes, square, else move on 
- Check all # in a row/col (I think can do this in either direction)

*/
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

int count = 0;

for (int y = 0; y < lines.Length; y++)
{
    var xsOnRow = new List<int>();

    foreach (var point in points)
    {
        if (point.Y == y)
            xsOnRow.Add(point.X);
    }

    for (int i = 0; i < xsOnRow.Count; i++)
    {
        for (int j = i + 1; j < xsOnRow.Count; j++)
        {
            int leftX = xsOnRow[i];
            int rightX = xsOnRow[j];
            int bottomY = y + (rightX - leftX);

            if (bottomY < lines.Length &&
                points.Contains((leftX, bottomY)) &&
                points.Contains((rightX, bottomY)))
            {
                count++;
            }
        }
    }
}

Console.WriteLine(count);