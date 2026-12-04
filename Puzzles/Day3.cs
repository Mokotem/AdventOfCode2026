

namespace AdventOfCode2026.Puzzles;

public class Day3 : Puzzle
{
    public Day3() : base(3, "Foggy Forest") { }

    struct Point
    {
        public int x, y;
        public Point(int x, int y)
        {
            this.x = x;
            this.y = y;
        }
    }

    bool IsSquare(bool[,] data, int x, int y, int size)
    {
        return data[x, y]
            && data[x + size, y]
            && data[x + size, y + size]
            && data[x, y + size];
    }

    public override void Solve()
    {
        string[] array = GetInput<string>();

        bool[,] data = new bool[array.Length, array[0].Length];

        int i, j, w, h;
        w = array.Length;
        h = array[0].Length;

        for (i = 0; i < w; i++)
        {
            for (j = 0; j < h; j++)
            {
                data[i, j] = array[i][j] == '#';
            }
        }

        int count = 0;

        for (i = 0; i < w - 1; i++)
        {
            for (j = 0; j < h - 1; j++)
            {
                for (int t = 1; t < w - i && t < h - j; t++)
                {
                    if (i == 1 && j == 1 && t == 1)
                    {

                    }

                    if (IsSquare(data, i, j, t))
                    {
                        count++;
                    }
                }
            }
        }

        Print(count);
    }
}
