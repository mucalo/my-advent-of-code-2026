using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.Task02
{
    public static class Task02
    {
        public static long Part1()
        {
            string filePath = "../../../Task02/Input.txt";

            using var reader = new StreamReader(filePath);
            string line;
            Dictionary<int, int> countDict = new();

            line = reader.ReadLine();

            int s = 0;
            string pattern = "roygbv";
            string currentString = "oygbv";

            for(int i = 0;i < line.Length; i++)
            {
                var chr = line[i];
                int position = currentString.IndexOf(chr);
                if (position == -1)
                {
                    currentString += pattern;
                    position = currentString.IndexOf(chr);
                }
                position++;

                s += position;
                currentString = currentString.Substring(position);

            }

            return s;
        }

        public static long Part2()
        {
            string filePath = "../../../Task02/Input.txt";

            using var reader = new StreamReader(filePath);
            string line;
            Dictionary<int, int> countDict = new();

            line = reader.ReadLine();
            //line = "roygbvroygbvroygbv";

            int s = 0;
            string pattern = "roygbv";
            char currChar = 'r';

            // Make a Dict from the input sequence so we can see which letter can work best!
            Dictionary<char, int> cnt = new();
            for (int i = 0; i < line.Length; i++)
            {
                if (!cnt.TryAdd(line[i], 1)) cnt[line[i]]++;
            }

            for (int i = 0; i < line.Length; i++)
            {
                bool foundFarthestChar = false;
                int pos = pattern.IndexOf(currChar);
                int dist = pattern.Length;
                while (!foundFarthestChar)
                {
                    if (cnt.ContainsKey(pattern[pos]) && cnt[pattern[pos]] > 0) {
                        // Found
                        foundFarthestChar = true;
                        currChar  = pattern[pos];
                        cnt[currChar]--;
                    }
                    else
                    {
                        dist--;
                        pos--;
                        if (pos < 0) pos = pattern.Length - 1;
                    }
                }

                s += dist;
            }

            return s;
        }
    }
}
