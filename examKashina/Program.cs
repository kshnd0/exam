using System;
using System.Globalization;
using System.IO;

namespace examKashina
{
    public class Programm
    {
        static void Main()
        {
            
            string mapPath = Path.Combine(AppContext.BaseDirectory, "map.txt");

            var edges = LoadMap(mapPath);
            if (edges.Count == 0)
            {
                Console.WriteLine("Карта не найдена или пуста.");
                return;
            }

            int maxVertex = 0;
            foreach (var e in edges)
            {
                if (e.From > maxVertex) maxVertex = e.From;
                if (e.To > maxVertex) maxVertex = e.To;
            }

            int n = maxVertex + 1;


            double[,] a = new double[n, n];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    a[i, j] = Double.MaxValue;


            for (int i = 0; i < n; i++)
                a[i, i] = 0.0;


            foreach (var e in edges)
            {
                if (e.Length < a[e.From, e.To])
                {
                    a[e.From, e.To] = e.Length;
                    a[e.To, e.From] = e.Length;
                }
            }


            while (true)
            {
                Console.Write("\nВведите точку A (или 0 для выхода): ");
                string? inputA = Console.ReadLine()?.Trim();

                if (inputA != null && inputA.Equals("0", StringComparison.OrdinalIgnoreCase))
                    break;

                if (!int.TryParse(inputA, out int start) || start < 1 || start >= n)
                {
                    Console.WriteLine("Ошибка! Неверный номер точки.");
                    continue;
                }


                double[] dist = DijkstraModule.Dijkstra(a, start);

                Console.WriteLine($"\nКратчайшие расстояния от точки {start}:");
                Console.WriteLine("Точка\tРасстояние");

                for (int i = 1; i < n; i++)
                {
                    if (i == start)
                        continue;

                    if (dist[i] == Double.MaxValue)
                        Console.WriteLine($"{i}\tнедостижима");
                    else
                        Console.WriteLine($"{i}\t{dist[i]:F2}");
                }
                Console.WriteLine("-----------------------------------------");
            }

            Console.WriteLine("Работа программы завершена.");
        }


        public static List<Edge> LoadMap(string path)
        {
            var result = new List<Edge>();

            if (!File.Exists(path))
                return result;

            foreach (var line in File.ReadAllLines(path))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                if (line.TrimStart().StartsWith("#")) continue;

                var parts = line.Split(new char[] { ' ', '\t' },
                                       StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != 3) continue;

                if (int.TryParse(parts[0], out int from) &&
                    int.TryParse(parts[1], out int to) &&
                    double.TryParse(parts[2],
                                    NumberStyles.Any,
                                    CultureInfo.InvariantCulture,
                                    out double len))
                {
                    result.Add(new Edge(from, to, len));
                }
            }

            return result;
        }
    }
}