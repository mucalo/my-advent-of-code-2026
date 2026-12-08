using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.Task04
{
    public static class Task04
    {
        public static long Part1()
        {
            string filePath = "../../../Task04/Input.txt";

            using var reader = new StreamReader(filePath);
            string line;
            long sum = 0;

            while ((line = reader.ReadLine()) != null)
            {
                string originalLine = line;
                int lineResult = 0;
                // Remove trailing ?
                line = line.TrimEnd('?');

                if (line == string.Empty)
                {
                    lineResult = 1;
                    sum += lineResult;
                }
                else
                {
                    int len = 1;    // Length of the cheapest sequence
                    bool isSequencePossible = false;

                    while (!isSequencePossible)
                    {
                        string originalPattern = line.Substring(0, len);
                        for (int i = 0 + len; i < line.Length; i += len)
                        {
                            string nextPattern = string.Empty;
                            // Set the next pattern and/or original pattern depending on the lenght of the string
                            if (i + len > line.Length)
                            {
                                nextPattern = line.Substring(i);
                                originalPattern = originalPattern.Substring(0, nextPattern.Length);
                            }
                            else
                            {
                                nextPattern = line.Substring(i, len);
                            }

                            // Compare char by char with modifying the original pattern where possible
                            bool isMatch = true;
                            for (int j = 0; j < originalPattern.Length; j++)
                            {
                                if (originalPattern[j] == '?')
                                {
                                    // It's always a match, but two cases

                                    if (nextPattern[j] == '?')
                                    {
                                        // It's still a match, nothing is changed
                                    }
                                    else
                                    {
                                        // It's still a match but the ? in the original needs to be replaced
                                        var arr = originalPattern.ToCharArray();
                                        arr[j] = nextPattern[j];
                                        originalPattern = new string(arr);
                                    }
                                }
                                else if (nextPattern[j] == '?' || nextPattern[j] == originalPattern[j])
                                {
                                    // It's a match, no changes
                                }
                                else
                                {
                                    isMatch = false;
                                    break;
                                }
                            }


                            // If this is a match, then we go to the next one
                            // If not, we need to increase the len and start from the beginning
                            if (!isMatch)
                            {
                                len++;
                                originalPattern = originalLine.Substring(0, len);
                                i = 0;
                            }
                        }
                        lineResult = len;
                        isSequencePossible = true;
                        sum += len;
                    }
                }

                Console.WriteLine(originalLine + " ==> " + lineResult + " (" + originalLine.Substring(0, lineResult) + ")");
            }

            return sum;
        }

        public static long Part2()
        {
            string filePath = "../../../Task04/Input.txt";

            using var reader = new StreamReader(filePath);
            string line;
            long sum = 0;

            string fullLine = string.Empty;

            while ((line = reader.ReadLine()) != null)
            {
                fullLine += line;
            }


            string originalLine = fullLine;
            int lineResult = 0;
            // Remove trailing ?
            originalLine = originalLine.TrimEnd('?');

            if (originalLine == string.Empty)
            {
                lineResult = 1;
            }
            else
            {
                int len = 1;    // Length of the cheapest sequence
                bool isSequencePossible = false;

                while (!isSequencePossible)
                {
                    string originalPattern = originalLine.Substring(0, len);
                    for (int i = 0 + len; i < originalLine.Length; i += len)
                    {
                        string nextPattern = string.Empty;
                        // Set the next pattern and/or original pattern depending on the lenght of the string
                        if (i + len > originalLine.Length)
                        {
                            nextPattern = originalLine.Substring(i);
                            originalPattern = originalPattern.Substring(0, nextPattern.Length);
                        }
                        else
                        {
                            nextPattern = originalLine.Substring(i, len);
                        }

                        // Compare char by char with modifying the original pattern where possible
                        bool isMatch = true;
                        for (int j = 0; j < originalPattern.Length; j++)
                        {
                            if (originalPattern[j] == '?')
                            {
                                // It's always a match, but two cases

                                if (nextPattern[j] == '?')
                                {
                                    // It's still a match, nothing is changed
                                }
                                else
                                {
                                    // It's still a match but the ? in the original needs to be replaced
                                    var arr = originalPattern.ToCharArray();
                                    arr[j] = nextPattern[j];
                                    originalPattern = new string(arr);
                                }
                            }
                            else if (nextPattern[j] == '?' || nextPattern[j] == originalPattern[j])
                            {
                                // It's a match, no changes
                            }
                            else
                            {
                                isMatch = false;
                                break;
                            }
                        }


                        // If this is a match, then we go to the next one
                        // If not, we need to increase the len and start from the beginning
                        if (!isMatch)
                        {
                            len++;
                            originalPattern = originalLine.Substring(0, len);
                            i = 0;
                        }
                    }
                    lineResult = len;
                    isSequencePossible = true;
                }
            }

            //Console.WriteLine(originalLine + " ==> " + lineResult + " (" + originalLine.Substring(0, lineResult) + ")");


            return lineResult;
        }
    }
}
