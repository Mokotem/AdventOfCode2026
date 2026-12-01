


using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Runtime.ConstrainedExecution;

namespace AdventOfCode2026;

public class Day1 : Puzzle
{
    public Day1() : base(1, "Dusty Shed") { }

    int[] Frequency(int[] data)
    {
        int[] occs = new int[1000];
        foreach (int n in data)
        {
            occs[n]++;
        }

        return occs;
    }

    delegate bool NumberSorter(int a, int b);

    int[] TopN(ImmutableArray<int> occs, int top, NumberSorter sorter)
    {
        bool[] select = new bool[occs.Length];
        int[] top3 = new int[top];

        int n, i, maxid, max;


        for (n = 0; n < top; n++)
        {
            maxid = -1;
            max = -1;

            for (i = 0; i < occs.Length; i++)
            {
                if (occs[i] > 0 && !select[i] && (maxid < 0 || sorter(occs[i], max)))
                {
                    max = occs[i];
                    maxid = i;
                }
            }

            top3[n] = maxid;
            select[maxid] = true;
        }

        return top3;
    }

    int[] TopN(ImmutableArray<int> occs, int top)
    {
        return TopN(occs, top, (int a, int b) => a > b);
    }
    int[] BottomN(ImmutableArray<int> occs, int top)
    {
        return TopN(occs, top, (int a, int b) => a < b);
    }

    int Multiply(int[] tab)
    {
        int result = 1;
        foreach(int value in tab)
        {
            result *= value;
        }
        return result;
    }

    public override void Solve()
    {
        int[] input = GetInput<int>(test: false);

        Print(input);

        int[] occs = Frequency(input);
        Print(occs);
        int[] top3 = TopN(occs.ToImmutableArray(), 3);
        Print(top3);
        int result = Multiply(top3);

        Print(result);

        // part 2
        Print(Multiply(BottomN(occs.ToImmutableArray(), 3)));
    }
}