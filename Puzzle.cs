using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace AdventOfCode2026;

public abstract class Puzzle
{
    private const string InputDirectoryPath = "inputs/";
    private const byte dayNumber = 31;
    private static readonly bool[] takenDays = new bool[dayNumber];

    public readonly byte day;
    public readonly string name;
    private readonly InputLoader loader;

    public Puzzle(byte day, string name)
    {
        if (takenDays[day])
        {
            throw new Exception("day " + day + " allready have a Puzzle.");
        }
        else
        {
            takenDays[day] = true;
        }
        this.day = day;
        this.name = name;
        this.loader = new InputLoader(InputDirectoryPath);
    }

    public abstract void Solve();

    protected T[] GetInput<T>(bool test = false) where T: IParsable<T>
    {
        return loader.Load<T>(day, test);
    }

    protected void Print(params object[] values)
    {
        StringBuilder builder = new StringBuilder();
        foreach(object v in values)
        {
            builder.AppendJoin(' ', v);
        }
        Console.WriteLine(builder.ToString());
    }

    protected void Print<T>(T[] array) where T: struct
    {
        if (array.Length == 0)
        {
            Console.WriteLine("0:()");
            return;
        }

        StringBuilder builder = new StringBuilder("(" + array[0].ToString());
        for(int i = 1; i < array.Length; i++)
        {
            builder.Append(", " + array[i].ToString());
        }
        Console.WriteLine(array.Length + ":" + builder.ToString() + ")");
    }

    public sealed override int GetHashCode()
    {
        return day;
    }

    public sealed override bool Equals(object? obj)
    {
        if (obj is Puzzle)
        {
            Puzzle p = (Puzzle)obj;
            return p.day == this.day;
        }
        return false;
    }
}