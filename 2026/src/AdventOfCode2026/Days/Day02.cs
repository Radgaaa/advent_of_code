using System;
using System.Linq;


namespace AdventOfCode2026.Days
{
    public class Day02 : Solve
    {
        private int Mod(int x, int m)
        {
            return ((x % m) + m) % m;
        }

        private int TileColor(char Tile)
        {
            switch(Tile)
            {
                case 'r':
                    return 0;
                case 'o':
                    return 1;
                case 'y':
                    return 2;
                case 'g':
                    return 3;
                case 'b':
                    return 4;
                case 'v':
                    return 5;
                default:
                    throw new ArgumentException("404 not found:" + Tile);
            }
        }
        
        public string SolvePt1(string inp)
        {
            int res = 0;
            string program = inp.Trim();
            int lastVar = 0; //'r'
            int currVar;

            foreach (char var in program)
            {
                currVar = TileColor(var);
                int steps = currVar - lastVar;
                if (steps == 0)
                    res += 6;
                
                res += Mod(steps, 6);
                lastVar = currVar;
            }
            return res.ToString();

        }

        public string SolvePt2(string inp)
        {
            int[] counter = new int[6];
            string program = inp.Trim();
    
            foreach (char var in program)
            {
                counter[TileColor(var)]++;
            }

            int currTile = 0;
            int res = 0;
            for (int i = 0; i < program.Length; i++)
            {

                for (int j = 6; j >= 1; j--)
                {
                    int best = Mod(currTile + j, 6);
                    if (counter[best] > 0)
                    {
                        res += j;
                        currTile = best;
                        counter[best]--;
                        break;
                    }
                }
            }
            return res.ToString();
        }
    }
}