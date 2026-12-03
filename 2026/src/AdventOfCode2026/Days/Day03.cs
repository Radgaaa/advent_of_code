using System;
using System.Linq;

namespace AdventOfCode2026.Days
{
    public class Day03 : Solve
    {
        private string[] ParseInput(string inp)
        {
            return inp.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
        }

        private bool inBounds(int currX, int currY, int maxX, int maxY)
        {
            return (currX >= 0 && currX < maxX && currY >=0 && currY < maxY);
        }
        
        private bool IsSquare(string[] rows, int x, int y, int dx, int dy, int maxX, int maxY)
        {
            int x1, x2, x3;
            int y1, y2, y3;
            
            x1 = x + dx;
            y1 = y + dy;
            x2 = x + dx - dy;
            y2 = y + dy + dx;
            x3 = x - dy; 
            y3 = y + dx;

            if (!inBounds(x1, y1, maxX, maxY) || !inBounds(x2, y2, maxX, maxY) || !inBounds(x3, y3, maxX, maxY))
                return false;
            
            return (rows[x1][y1] == '#' && rows[x2][y2] == '#' && rows[x3][y3] == '#');
        }

        public string SolvePt1(string inp)
        {
            string[] rows = ParseInput(inp);
            int maxY = rows[0].Length;
            int maxX = rows.Length;
            int count = 0;

            for (int x = 0; x < maxX; x++)
            {
                for (int y = 0; y < maxY; y++)
                {
                    if (rows[x][y] != '#')
                        continue;    

                int maxD = Math.Min(maxX - x - 1, maxY - y - 1);

                    for (int d = 1; d <= maxD; d++)
                    {
                        if (IsSquare(rows, x, y, d, 0, maxX, maxY))
                            count++;

                    }
                }
            }
            return count.ToString();
        }

        public string SolvePt2(string inp)
        {
            string[] rows = ParseInput(inp);            
            int maxY = rows[0].Length;
            int maxX = rows.Length;
            int count = 0;

            for (int x = 0; x < maxX; x++)
            {
                for (int y = 0; y < maxY; y++)
                {
                    if (rows[x][y] != '#')
                        continue;
                    
                    for (int dx = 1; dx < maxX; dx++)
                    {
                        for (int dy = 0; dy < maxY; dy++)
                        {
                            if (IsSquare(rows, x, y, dx, dy, maxX, maxY))
                                count++;
                        }
                    }
                }
            }
            return count.ToString();
        }
    }
}