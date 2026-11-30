using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026;

public abstract class Puzzle
{
    private const byte dayNumber = 31;
    private static readonly bool[] takenDays = new bool[dayNumber];
    public readonly byte day;
    public readonly string name;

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
    }

    public abstract void Start();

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

public static class Program
{
    private static readonly Puzzle[] puzzles = new Puzzle[]
    {
        new Day1()
    };

    public static void Main(string[] args)
    {
        int day = DateTime.Now.Day;
        
        foreach(Puzzle p in puzzles)
        {
            if (p.day == day)
            {
                Console.WriteLine("Starting Puzzle day " + day + ": " + p.name);
                p.Start();
                return;
            }
        }

        Console.WriteLine("Day " + day + " has no Puzzle yet.");
    }
}
