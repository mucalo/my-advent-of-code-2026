using System.Collections;
using System.Runtime.CompilerServices;

namespace AdventOfCode2026.Task01
{
    public static class Task01
    {
        public static long Part1()
        {
            string filePath = "../../../Task01/Input.txt";

            using var reader = new StreamReader(filePath);
            string line;
            Dictionary<int, int> countDict = new();

            while ((line = reader.ReadLine()) != null)
            {
                int num = int.Parse(line);
                if(!countDict.TryAdd(num, 1)) countDict[num]++;
            }

            var top3 = countDict.OrderByDescending(x => x.Value).Take(3).Select(x => x.Key).ToArray();
            long s = (long)top3[0] * top3[1] * top3[2];

            return s;
        }

        public static long Part2()
        {
            string filePath = "../../../Task01/Input.txt";

            using var reader = new StreamReader(filePath);
            string line;
            Dictionary<int, int> countDict = new();

            while ((line = reader.ReadLine()) != null)
            {
                int num = int.Parse(line);
                if (!countDict.TryAdd(num, 1)) countDict[num]++;
            }

            var top3 = countDict.OrderBy(x => x.Value).Take(3).Select(x => x.Key).ToArray();
            long s = (long)top3[0] * top3[1] * top3[2];

            return s;
        }
    }
}
