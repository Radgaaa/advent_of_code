using System;
using System.IO;

namespace AdventOfCode2026
{
    public class Program
    {
        public static void Main(string[] args)
        {
            if (args.Length < 1)
            {
                Console.WriteLine("run: dotnet run -- <num of day>");
                return;
            }

            int day = int.Parse(args[0]);
            string dayNumber = day.ToString("D2");

            string inpPath = Path.Combine("inp", "day" + dayNumber + ".txt");
            if (!File.Exists(inpPath))
            {
                Console.WriteLine("404: inp not found: " + inpPath);
                return;
            }

            string typeName = "AdventOfCode2026.Days.Day" + dayNumber;
            Type solveType = Type.GetType(typeName);
            if (solveType == null)
            {
                Console.WriteLine("404: class " + typeName + " not found");
                return;
            }

            Solve solver = (Solve)Activator.CreateInstance(solveType);

            string inp = File.ReadAllText(inpPath);
            Console.WriteLine("Pt 1: " + solver.SolvePt1(inp));
            Console.WriteLine("Pt 2: " + solver.SolvePt2(inp));
        }
    }
}