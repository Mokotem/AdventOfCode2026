using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AdventOfCode2026.Puzzles;

public class Day2 : Puzzle
{
    public Day2() : base(2, "Fulminating Farmland") { }

    private const string loop = "roygbv";

    void Swap(char[] data, int i, int j)
    {
        char temp = data[i];
        data[i] = data[j];
        data[j] = temp;
    }

    int Contains(char[] data, char value, int from)
    {
        for(int i = from; i < data.Length; i++)
        {
            if (data[i] == value)
                return i;
        }
        return -1;
    }

    private int Cursor
    {
        get; 
        set
        {
            while(value >= loop.Length)
            {
                value -= loop.Length;
            }
            while(value < 0)
            {
                value += loop.Length;
            }
            field = value;
        }
    }

    public char Loop(int index)
    {
        while (index >= loop.Length)
        {
            index -= loop.Length;
        }
        while (index < 0)
        {
            index += loop.Length;
        }
        return loop[index];
    }

    int Distance(char[] buffer)
    {
        Cursor = 0;
        int dist = 0;
        int i;

        for (i = 0; i < buffer.Length; i++)
        {
            do
            {
                dist++;
                Cursor++;
            }
            while (buffer[i] != loop[Cursor]);
        }

        return dist;
    }

    public override void Solve()
    {
        char[] data = GetInput<string>()[0].ToCharArray();

        Print(data);

        int dist;

        dist = Distance(data);

        Print(dist);

        Cursor = 0;
        char[] buffer = data;
        int j, k, lastFound;

        lastFound = 0;
        int i;

        for (i = 0; i < buffer.Length; i++)
        {
            j = loop.Length;

            do
            {
                k = Contains(buffer, Loop(Cursor + j), i);
                if (k < 0)
                {
                    j--;
                }
                else
                {
                    lastFound = k;
                }
            } while (k < 0);

            Swap(buffer, i, lastFound);
        }


        Print(buffer);
        Print(Distance(buffer));
    }
}
