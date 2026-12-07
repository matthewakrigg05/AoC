string[] lines = File.ReadAllLines("./inputs/day7_input.txt");
var indexes = new Dictionary<string, int>();

int GetIndex(string name)
{
    if (!indexes.TryGetValue(name, out int index))
        indexes[name] = index = indexes.Count;

    return index;
}

foreach (string line in lines)
{
    string[] words = line.Split(' ');
    GetIndex(words[0]);

    if (words[2] == "between")
    {
        GetIndex(words[3]);
        GetIndex(words[5]);
    }
    else if (words[3] == "from")
        GetIndex(words[4]);
}

int count = indexes.Count;
var matrix = new double[lines.Length, count + 2];

// Turn each instruction into an equation for the X and Y coordinates.
for (int row = 0; row < lines.Length; row++)
{
    string[] words = lines[row].Split(' ');
    int name = GetIndex(words[0]);

    if (words[2] == "between")
    {
        // 2 * middle - first - second = 0
        matrix[row, name] += 2;
        matrix[row, GetIndex(words[3])]--;
        matrix[row, GetIndex(words[5])]--;
    }
    else if (words[3] == "from")
    {
        string[] offset = words[2].Split(',');
        matrix[row, name]++;
        matrix[row, GetIndex(words[4])]--;
        matrix[row, count] = long.Parse(offset[0]);
        matrix[row, count + 1] = long.Parse(offset[1]);
    }
    else
    {
        string[] coordinates = words[3].Split(',');
        matrix[row, name] = 1;
        matrix[row, count] = long.Parse(coordinates[0]);
        matrix[row, count + 1] = long.Parse(coordinates[1]);
    }
}

// Reduce the equations to find the coordinates for each location.
var pivotRows = new Dictionary<int, int>();
int pivotRow = 0;

for (int column = 0; column < count && pivotRow < lines.Length; column++)
{
    int bestRow = pivotRow;
    for (int row = pivotRow + 1; row < lines.Length; row++)
        if (Math.Abs(matrix[row, column]) > Math.Abs(matrix[bestRow, column]))
            bestRow = row;

    if (Math.Abs(matrix[bestRow, column]) < 1e-8)
        continue;

    for (int c = 0; c < count + 2; c++)
        (matrix[pivotRow, c], matrix[bestRow, c]) =
            (matrix[bestRow, c], matrix[pivotRow, c]);

    double pivot = matrix[pivotRow, column];
    for (int c = column; c < count + 2; c++)
        matrix[pivotRow, c] /= pivot;

    for (int row = 0; row < lines.Length; row++)
    {
        if (row == pivotRow)
            continue;

        double factor = matrix[row, column];
        for (int c = column; c < count + 2; c++)
            matrix[row, c] -= factor * matrix[pivotRow, c];
    }

    pivotRows[column] = pivotRow++;
}

(long X, long Y) GetCoordinates(string name)
{
    int row = pivotRows[indexes[name]];
    return ((long)Math.Round(matrix[row, count]),
            (long)Math.Round(matrix[row, count + 1]));
}

Console.WriteLine(GetCoordinates("SHOVEL"));
Console.WriteLine(GetCoordinates("X"));
