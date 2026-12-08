using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.Task03
{
    public static class Task03
    {
        public static long Part1()
        {
            string filePath = "../../../Task03/Input.txt";

            using var reader = new StreamReader(filePath);
            string line;
            Dictionary<int, int> countDict = new();

            char[][] matrix = new char[0][];

            int lineIndex = 0;
            while ((line = reader.ReadLine()) != null)
            {
                var charArr = new char[line.Length];

                matrix = matrix.Append(line.ToCharArray()).ToArray();
                lineIndex++;
            }

            int[] possibleCorners = Array.Empty<int>();
            int numOfSquares = 0;

            for (int row = 0; row < matrix.Length; row++)
            {
                for (int col = 0; col < matrix[row].Length; col++)
                {
                    if (matrix[row][col] == '#')
                    {
                        for (int possibleCornerIndex = 0; possibleCornerIndex < possibleCorners.Length; possibleCornerIndex++)
                        {
                            int possibleCorner = possibleCorners[possibleCornerIndex];

                            // Check if there exists a square here
                            int dist = col - possibleCorner;

                            bool bottomLeftExists = row + dist < matrix.Length && matrix[row + dist][possibleCorner] == '#';
                            bool bottomRightExists = row + dist < matrix.Length && matrix[row + dist][col] == '#';

                            if (bottomLeftExists && bottomRightExists) numOfSquares++;

                        }

                        possibleCorners = possibleCorners.Append(col).ToArray();
                    }
                }
                possibleCorners = Array.Empty<int>();
            }

            return numOfSquares;
        }

        public static long Part2()
        {
            string filePath = "../../../Task03/Input.txt";

            using var reader = new StreamReader(filePath);
            string line;
            Dictionary<int, int> countDict = new();

            char[][] matrix = new char[0][];

            int lineIndex = 0;
            while ((line = reader.ReadLine()) != null)
            {
                var charArr = new char[line.Length];

                matrix = matrix.Append(line.ToCharArray()).ToArray();
                lineIndex++;
            }

            (int Y,int X)[] possibleCorners = Array.Empty<(int,int)>();
            int numOfSquares = 0;

            for (int row = 0; row < matrix.Length; row++)
            {
                for (int col = 0; col < matrix[row].Length; col++)
                {
                    if (matrix[row][col] == '#')
                    {
                        for (int possibleCornerIndex = 0; possibleCornerIndex < possibleCorners.Length; possibleCornerIndex++)
                        {
                            (int Y,int X) possibleCorner = possibleCorners[possibleCornerIndex];
                            
                            // Check if this can be the top left corner of the square
                            // It can be only if X is smaller than col
                            if (possibleCorner.X < col)
                            {
                                int vert = row - possibleCorner.Y;
                                int hor = col - possibleCorner.X;

                                bool isBottomLeft = (possibleCorner.X - vert) >= 0 && possibleCorner.Y + hor < matrix.Length && matrix[possibleCorner.Y + hor][possibleCorner.X - vert] == '#';
                                bool isBottomRight = (col - vert) >= 0 && row + hor < matrix.Length && matrix[row + hor][col - vert] == '#';

                                if (isBottomLeft && isBottomRight) numOfSquares++;
                            }

                        }

                        possibleCorners = possibleCorners.Append((row, col)).ToArray();
                    }
                }
            }

            return numOfSquares;
        }
    }
}
