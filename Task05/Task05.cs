using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks.Dataflow;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AdventOfCode2026.Task05
{
    public static class Task05
    {
        public static long Part1()
        {
            string filePath = "../../../Task05/Input.txt";

            using var reader = new StreamReader(filePath);
            string line;
            Dictionary<int, string> countDict = new()
            {
                { 0, string.Empty }
            };

            long s = 0;
            int currentLvl1 = 0;
            int currentLvl2 = 0;
            int currentLvl3 = 0;

            line = reader.ReadLine();
            var parts = line.Split(' ');

            for (int i = 0; i < parts.Length; i++)
            {
                // Add just I
                currentLvl1 = Transform(0, parts[i]);
                if(countDict.TryAdd(currentLvl1, parts[i])) s += currentLvl1;
                
                for (int j = 0; j < parts.Length; j++)
                {
                    // Add I & J
                    currentLvl2 = Transform(currentLvl1, parts[j]);
                    if(countDict.TryAdd(currentLvl2, parts[i] +  parts[j])) s += currentLvl2;

                    for (int k = 0; k < parts.Length; k++)
                    {
                        // add I J  K
                        currentLvl3 = Transform(currentLvl2, parts[k]);
                        if (countDict.TryAdd(currentLvl3, parts[i] + parts[j] + parts[k])) s += currentLvl3;
                    }
                }
            }

            //// Debug printout
            //foreach (var kv in countDict.OrderBy(k => k.Key))
            //{
            //    Console.WriteLine($"{kv.Key}: {kv.Value}");
            //}

            return s;
        }

        private static int Transform(int val, string command)
        {
            string cmd = command.Trim().TrimStart('[').TrimEnd(']');
            if (cmd.IndexOf("oct") != -1)
            {
                // Octal
                string octal = Convert.ToString(val, 8);
                val = int.Parse(octal);
            }
            else if (cmd.IndexOf("bksp") != -1)
            {
                // Backspace
                val /= 10;
            }
            else if (cmd.IndexOf('*') != -1)
            {
                // Multiply
                val = val * int.Parse(cmd.TrimStart('*'));
            }
            else if (cmd.IndexOf('/') != -1)
            {
                // Division
                val = val / int.Parse(cmd.TrimStart('/'));
            }
            else if (cmd.IndexOf("->") != -1)
            {
                // Replace
                var parts = cmd.Split("->");
                val = int.Parse(val.ToString().Replace(parts[0], parts[1]));
            }
            else
            {
                // Adding a new digit to the right
                val = val * 10 + int.Parse(cmd);
            }

            return val;
        }

        public static long Part2()
        {
            string filePath = "../../../Task05/Input.txt";

            using var reader = new StreamReader(filePath);
            string line;
            Dictionary<int, string> countDict = new()
            {
                { 0, string.Empty }
            };

            long s = 0;
            
            line = reader.ReadLine();
            var parts = line.Split(' ');

            RecurseUntilDone(parts, countDict, 0);

            s = countDict.Keys.Sum(x => x);


            //// Debug printout
            //foreach (var kv in countDict.OrderBy(k => k.Key))
            //{
            //    Console.WriteLine($"{kv.Key}: {kv.Value}");
            //}

            return s;
        }

        private static void RecurseUntilDone(string[] parts, Dictionary<int, string> countDict, int oldVal)
        {
            // First get results of first level. If all of them are done, then we're done!
            List<int> numbersToContinue = new List<int>();
            foreach (string part in parts)
            {
                int n = Transform(oldVal, part);

                if (n <= 9999 && !countDict.ContainsKey(n))
                {
                    countDict.Add(n, part);
                    numbersToContinue.Add(n);
                }
            }

            if (numbersToContinue.Count == 0) return;

            bool isDone = false;

            // Go into the options for each suboption
            foreach (int n in numbersToContinue)
            {
                RecurseUntilDone(parts, countDict, n);
            }
        }
    }
}
