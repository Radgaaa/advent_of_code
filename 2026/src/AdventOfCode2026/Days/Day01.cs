using System;
using System.Linq;

namespace AdventOfCode2026.Days
{
    public class Day01 : Solve
    {
        private int[] CountIDs(string inp)
        {
            int[] counter = new int[1000];
            string[] lines = inp.Split("\r\n");

            foreach (string line in lines)
            {
                int id = int.Parse(line);
                counter[id]++;
            }

            return counter;
        }

        private int[] FindThree(int[] counter, bool largest)
        {
            int idx;
            int num;
            int[] nums = new int[3];
            int[] lookingFor = largest ? new int[3] : new[] { 999, 999, 999 };
            int threshold = largest ? 0 : 999;

            for (int i = 99; i < counter.Length; i++)
            {
                num = counter[i];

                if(largest)
                {
                    if (num < threshold)
                    {
                        continue;
                    }


                    if (num > threshold)
                    {
                        idx = Array.IndexOf(lookingFor, threshold);
                        lookingFor[idx] = num;
                        nums[idx] = i;
                        threshold = lookingFor.Min();
                    }
                }
                else
                {
                    if (num > threshold || num == 0)
                    {
                        continue;
                    }


                    if (num < threshold)
                    {
                        idx = Array.IndexOf(lookingFor, threshold);
                        lookingFor[idx] = num;
                        nums[idx] = i;
                        threshold = lookingFor.Max();
                    }
                }   
            }

            return nums;    
        }

    
        public string SolvePt1(string inp)
        {
            int[] counter = CountIDs(inp);
            int[] nums = FindThree(counter, largest : true);
            return (nums[0] * nums[1] * nums[2]).ToString();
        }

        public string SolvePt2(string inp)
        {
            int[] counter = CountIDs(inp);
            int[] nums = FindThree(counter, largest : false);
            return (nums[0] * nums[1] * nums[2]).ToString();
        }

    }
}