using AdventOfCode2026.Puzzles;
using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026;

public static class Program
{
    private static readonly Puzzle[] puzzles = new Puzzle[]
    {
        new Day1(),
        new Day2(),
        new Day3()
    };

    public static void Main(string[] args)
    {
        int day = DateTime.Now.Day;
        day = 3;
        
        foreach(Puzzle p in puzzles)
        {
            if (p.day == day)
            {
                Console.WriteLine("Starting Puzzle day " + day + ": " + p.name);
                p.Solve();
                return;
            }
        }

        Console.WriteLine("Day " + day + " has no Puzzle yet.");
    }
}
