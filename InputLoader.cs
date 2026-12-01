using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace AdventOfCode2026;

internal class InputLoader
{
    private readonly string directory;

    public InputLoader(string inputDirectory)
    {
        this.directory = inputDirectory;
    }

    public T[] Load<T>(int id, bool test = false) where T : IParsable<T>
    {
        StreamReader file = new StreamReader(
             directory + id + (test ? "test" : "") + ".txt");

        List<T> result = new List<T>();
        string? data;

        do
        {
            data = file.ReadLine();
            if (data is not null)
            {
                result.Add(T.Parse(data, null));
            }
        }
        while (data is not null);

        return result.ToArray();
    }
}
