using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.Task06
{
    public static class Task06
    {
        public static long Part1()
        {
            string filePath = "../../../Task06/Input.txt";

            using var reader = new StreamReader(filePath);
            string line;

            Dictionary<int, List<int>> IntoKey = new();
            Dictionary<int, List<int>> FromKey = new();

            while ((line = reader.ReadLine()) != null)
            {
                var parts = line.Split('-');
                var nodes = parts[1].Split(',');

                var node1 = int.Parse(parts[0]);

                for (int i = 0; i < nodes.Length; i++)
                {
                    var node2 = int.Parse(nodes[i]);

                    // Add into 1 from 2
                    if (IntoKey.ContainsKey(node1))
                    {
                        if (!IntoKey[node1].Contains(node2)) IntoKey[node1].Add(node2);
                    }
                    else
                    {
                        IntoKey.Add(node1, new List<int> { node2 });
                    }

                    // Add into 2 from 1
                    if (IntoKey.ContainsKey(node2))
                    {
                        if (!IntoKey[node2].Contains(node1)) IntoKey[node2].Add(node1);
                    }
                    else
                    {
                        IntoKey.Add(node2, new List<int> { node1 });
                    }

                    // Add from 1 to 2
                    if (FromKey.ContainsKey(node1))
                    {
                        if (!FromKey[node1].Contains(node2)) FromKey[node1].Add(node2);
                    }
                    else
                    {
                        FromKey.Add(node1, new List<int> { node2 });
                    }

                    // Add into 2 from 1
                    if (FromKey.ContainsKey(node2))
                    {
                        if (!FromKey[node2].Contains(node1)) FromKey[node2].Add(node1);
                    }
                    else
                    {
                        FromKey.Add(node2, new List<int> { node1 });
                    }
                }
            }

            FromKey = FromKey.OrderBy(kv => kv.Value.Count).ToDictionary();
            IntoKey = IntoKey.OrderBy(kv => kv.Value.Count).ToDictionary();

            int n = Convert.ToInt32(Math.Sqrt(FromKey.Count));
            int[][] matrix = new int[n][];

            for (int i = 0; i < n; i++)
            {
                matrix[i] = new int[n];
            }

            // First element can be any from the corner - lets put one.
            matrix[0][0] = FromKey.First().Key;
            matrix[0][1] = FromKey.First().Value[0];
            matrix[1][0] = FromKey.First().Value[1];

            List<int> alreadyPlaced = new List<int>() { matrix[0][0], matrix[1][0], matrix[0][1] };

            for (int i = 2; i < n; i++)
            {
                for (int j = i / 2; j >= 0; j--)
                {
                    //OutputMatrix(matrix);
                    //Console.WriteLine($"Filling ({i - j},{j})");

                    if (j != 0)
                    {
                        // Not an edge element!
                        var potential = IntoKey.Where(kv => kv.Value.Contains(matrix[i - j - 1][j])
                                                            && kv.Value.Contains(matrix[i - j][j - 1])
                                                            && !alreadyPlaced.Contains(kv.Key)).ToDictionary();
                        if (potential.Count() != 1) throw new Exception("There should be only one!");

                        matrix[i - j][j] = potential.First().Key;
                        alreadyPlaced.Add(potential.First().Key);

                    }
                    else
                    {
                        // Handle left edge of board
                        var above = matrix[i - j - 1][j];
                        var potential = FromKey[above].Where(el => !alreadyPlaced.Contains(el)).ToList();

                        if (potential.Count != 1) throw new Exception("Only one must remain!");

                        matrix[i - j][j] = potential[0];
                        alreadyPlaced.Add(potential[0]);

                    }

                    //OutputMatrix(matrix);
                    //Console.WriteLine($"Filling ({j},{i - j})");

                    // Check if hasn't yet been filled
                    if (matrix[j][i - j] == 0)
                    {
                        if (j != 0)
                        {
                            // Not an edge element!
                            var potential = IntoKey.Where(kv => kv.Value.Contains(matrix[j][i - j - 1])
                                                                && kv.Value.Contains(matrix[j - 1][i - j])
                                                                && !alreadyPlaced.Contains(kv.Key)).ToDictionary();
                            if (potential.Count() != 1) throw new Exception("There should be only one!");

                            matrix[j][i - j] = potential.First().Key;
                            alreadyPlaced.Add(potential.First().Key);
                        }
                        else
                        {
                            // Handle top edge of board
                            var right = matrix[j][i - j - 1];
                            var potential = FromKey[right].Where(el => !alreadyPlaced.Contains(el)).ToList();

                            if (potential.Count != 1) throw new Exception("Only one must remain!");

                            matrix[j][i - j] = potential[0];
                            alreadyPlaced.Add(potential[0]);
                        }
                    }
                }
            }

            return matrix[n / 2][n / 2];
        }

        private static void OutputMatrix(int[][] matrix)
        {
            for (int i = 0; i < matrix.Length; i++)
            {
                for (int j = 0; j < matrix[i].Length; j++)
                {
                    Console.Write("{0,-5}", matrix[i][j]);
                }
                Console.WriteLine();
            }
        }



        public static string Part2()
        {
            string filePath = "../../../Task06/Input.txt";

            using var reader = new StreamReader(filePath);
            string line;

            Dictionary<int, List<int>> IntoKey = new();
            Dictionary<int, List<int>> FromKey = new();

            while ((line = reader.ReadLine()) != null)
            {
                var parts = line.Split('-');
                var nodes = parts[1].Split(',');

                var node1 = int.Parse(parts[0]);

                for (int i = 0; i < nodes.Length; i++)
                {
                    var node2 = int.Parse(nodes[i]);

                    // Add into 1 from 2
                    if (IntoKey.ContainsKey(node1))
                    {
                        if (!IntoKey[node1].Contains(node2)) IntoKey[node1].Add(node2);
                    }
                    else
                    {
                        IntoKey.Add(node1, new List<int> { node2 });
                    }

                    // Add into 2 from 1
                    if (IntoKey.ContainsKey(node2))
                    {
                        if (!IntoKey[node2].Contains(node1)) IntoKey[node2].Add(node1);
                    }
                    else
                    {
                        IntoKey.Add(node2, new List<int> { node1 });
                    }

                    // Add from 1 to 2
                    if (FromKey.ContainsKey(node1))
                    {
                        if (!FromKey[node1].Contains(node2)) FromKey[node1].Add(node2);
                    }
                    else
                    {
                        FromKey.Add(node1, new List<int> { node2 });
                    }

                    // Add into 2 from 1
                    if (FromKey.ContainsKey(node2))
                    {
                        if (!FromKey[node2].Contains(node1)) FromKey[node2].Add(node1);
                    }
                    else
                    {
                        FromKey.Add(node2, new List<int> { node1 });
                    }
                }
            }

            FromKey = FromKey.OrderBy(kv => kv.Value.Count).ToDictionary();
            IntoKey = IntoKey.OrderBy(kv => kv.Value.Count).ToDictionary();

            int n = Convert.ToInt32(Math.Sqrt(FromKey.Count));
            int[][] matrix = new int[n][];

            for (int i = 0; i < n; i++)
            {
                matrix[i] = new int[n];
            }

            (int, int) el1 = (-1, -1);
            (int, int) el2 = (-1, -1);
            (int, int) el3 = (-1, -1);
            (int, int) seekedElement = (-1, -1);
            int seekedIndex = 2026;

            // First element can be any from the corner - lets put one.
            matrix[0][0] = FromKey.First().Key;
            matrix[0][1] = FromKey.First().Value[0];
            matrix[1][0] = FromKey.First().Value[1];

            if (matrix[0][0] == 1) el1 = (0, 0);
            if (matrix[0][1] == 1) el1 = (0, 1);
            if (matrix[1][0] == 1) el1 = (1, 0);

            if (matrix[0][0] == 2) el2 = (0, 0);
            if (matrix[0][1] == 2) el2 = (0, 1);
            if (matrix[1][0] == 2) el2 = (1, 0);

            if (matrix[0][0] == 3) el3 = (0, 0);
            if (matrix[0][1] == 3) el3 = (0, 1);
            if (matrix[1][0] == 3) el3 = (1, 0);

            if (matrix[0][0] == seekedIndex) seekedElement = (0, 0);
            if (matrix[0][1] == seekedIndex) seekedElement = (0, 1);
            if (matrix[1][0] == seekedIndex) seekedElement = (1, 0);


            List<int> alreadyPlaced = new List<int>() { matrix[0][0], matrix[1][0], matrix[0][1] };

            for (int i = 2; i < 2 * n; i++)
            {
                for (int j = i / 2; j >= 0; j--)
                {
                    //OutputMatrix(matrix);
                    //Console.WriteLine($"Filling ({i - j},{j})");

                    if (i - j < n && j < n)
                    {
                        if (j != 0)
                        {
                            // Not an edge element!
                            var potential = IntoKey.Where(kv => kv.Value.Contains(matrix[i - j - 1][j])
                                                                && kv.Value.Contains(matrix[i - j][j - 1])
                                                                && !alreadyPlaced.Contains(kv.Key)).ToDictionary();
                            if (potential.Count() != 1) throw new Exception("There should be only one!");

                            matrix[i - j][j] = potential.First().Key;
                            alreadyPlaced.Add(potential.First().Key);
                        }
                        else
                        {
                            // Handle left edge of board
                            var above = matrix[i - j - 1][j];
                            var potential = FromKey[above].Where(el => !alreadyPlaced.Contains(el)).ToList();

                            if (potential.Count != 1) throw new Exception("Only one must remain!");

                            matrix[i - j][j] = potential[0];
                            alreadyPlaced.Add(potential[0]);

                        }

                        if (matrix[i - j][j] == 1) el1 = (i - j, j);
                        if (matrix[i - j][j] == 2)
                        {
                            el2 = (i - j, j);
                        }
                        if (matrix[i - j][j] == 3) el3 = (i - j, j);
                        if (matrix[i - j][j] == seekedIndex) seekedElement = (i - j, j);
                    }

                    //OutputMatrix(matrix);
                    //Console.WriteLine($"Filling ({j},{i - j})");

                    if (i - j < n && j < n)
                        // Check if hasn't yet been filled
                        if (matrix[j][i - j] == 0)
                        {
                            if (j != 0)
                            {
                                // Not an edge element!
                                var potential = IntoKey.Where(kv => kv.Value.Contains(matrix[j][i - j - 1])
                                                                    && kv.Value.Contains(matrix[j - 1][i - j])
                                                                    && !alreadyPlaced.Contains(kv.Key)).ToDictionary();
                                if (potential.Count() != 1) throw new Exception("There should be only one!");

                                matrix[j][i - j] = potential.First().Key;
                                alreadyPlaced.Add(potential.First().Key);
                            }
                            else
                            {
                                // Handle top edge of board
                                var right = matrix[j][i - j - 1];
                                var potential = FromKey[right].Where(el => !alreadyPlaced.Contains(el)).ToList();

                                if (potential.Count != 1) throw new Exception("Only one must remain!");

                                matrix[j][i - j] = potential[0];
                                alreadyPlaced.Add(potential[0]);
                            }

                            if (matrix[j][i - j] == 1) el1 = (j, i - j);
                            if (matrix[j][i - j] == 2)
                            {
                                el2 = (j, i - j);
                            }
                            if (matrix[j][i - j] == 3) el3 = (j, i - j);
                            if (matrix[j][i - j] == seekedIndex) seekedElement = (j, i - j);

                        }
                }
            }
            //OutputMatrix(matrix);

            (int, int)[] arrayOfElements = new (int, int)[4] { el1, el2, el3, seekedElement };
            //(int, int)[] controlElements = new (int, int)[3] { (11, 20), (10, 22), (12, 20) };        // Demo
            (int, int)[] controlElements = new (int, int)[3] { (47, 30), (29, 59), (56, 35) };      // Production

            (int, int) finalCoordiantes = Verify(arrayOfElements, controlElements, n);

            return finalCoordiantes.Item1.ToString().Trim() + "," + finalCoordiantes.Item2.ToString().Trim();
        }

        private static (int, int) Verify((int, int)[] arrayOfElements, (int, int)[] controlElements, int n)
        {
            (int, int) coordinates = (-1,-1);

            int deltaY = -1;
            int deltaX = -1;
            bool isDeltaSame;
            for (int i = 0; i < 4; i++)
            {
                // Try current state
                (isDeltaSame, deltaY, deltaX) = VerifyThreeElements(arrayOfElements, controlElements);
                if (isDeltaSame)
                {
                    coordinates = (arrayOfElements[3].Item1 - deltaY,  arrayOfElements[3].Item2 - deltaX);
                    break;
                }

                // Try transposition over diagonal
                var transposeOverDiagonal = new (int, int)[4];
                for (int j = 0; j < 4; j++)
                {
                    transposeOverDiagonal[j] = (arrayOfElements[j].Item2, arrayOfElements[j].Item1);
                }
                (isDeltaSame, deltaY, deltaX) = VerifyThreeElements(transposeOverDiagonal, controlElements);
                if (isDeltaSame)
                {
                    coordinates = (transposeOverDiagonal[3].Item1 - deltaY, transposeOverDiagonal[3].Item2 - deltaX);
                    break;
                }

                // Try transposition over other diagonal :(
                var transposeOverOtherDiagonal = new (int, int)[4];
                for (int j = 0; j < 4; j++)
                {
                    transposeOverOtherDiagonal[j] = (n - arrayOfElements[j].Item2 - 1, n - arrayOfElements[j].Item1 - 1);
                }
                (isDeltaSame, deltaY, deltaX) = VerifyThreeElements(transposeOverOtherDiagonal, controlElements);
                if (isDeltaSame)
                {
                    coordinates = (transposeOverOtherDiagonal[3].Item1 - deltaY, transposeOverOtherDiagonal[3].Item2 - deltaX);
                    break;
                }


                // Try flip horizontal
                var flipHorizontal = new (int, int)[4];
                for (int j = 0; j < 4; j++)
                {
                    flipHorizontal[j] = (arrayOfElements[j].Item1, n - arrayOfElements[j].Item2 - 1);
                }
                (isDeltaSame, deltaY, deltaX) = VerifyThreeElements(flipHorizontal, controlElements);
                if (isDeltaSame)
                {
                    coordinates = (flipHorizontal[3].Item1 - deltaY, flipHorizontal[3].Item2 - deltaX);
                    break;
                }

                // Try flip vertical
                var flipVertical = new (int, int)[4];
                for (int j = 0; j < 4; j++)
                {
                    flipVertical[j] = (n - arrayOfElements[j].Item1 - 1, arrayOfElements[j].Item1);
                }
                (isDeltaSame, deltaY, deltaX) = VerifyThreeElements(flipVertical, controlElements);
                if (isDeltaSame)
                {
                    coordinates = (flipVertical[3].Item1 - deltaY, flipVertical[3].Item2 - deltaX);
                    break;
                }

                // Rotate 90
                for (int j = 0; j < 4; j++)
                {
                    var newRow = n - arrayOfElements[j].Item2 - 1;
                    var newCol = arrayOfElements[j].Item1;
                    arrayOfElements[j] = (newRow, newCol);
                }
            }
            
            return coordinates;
        }

        private static (bool, int, int) VerifyThreeElements((int, int)[] a, (int, int)[] b)
        {
            bool isDeltaSame = true;
            int deltaY = a[0].Item1 - b[0].Item1;
            int deltaX = a[0].Item2 - b[0].Item2;
            for (int i = 1; i < 3; i++)
            {
                if (a[i].Item1 - b[i].Item1 != deltaY) isDeltaSame = false;
                if (a[i].Item2 - b[i].Item2 != deltaX) isDeltaSame = false;
            }
            return (isDeltaSame, deltaY, deltaX);
        }
    }
}
