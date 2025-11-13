using System;

namespace CSP_MapColoring
{
    /// Реалізує розв'язання задачі розфарбовування графу (карти)
    /// з використанням алгоритму повернення з відкатом (Backtracking)
    /// та евристики MRV (Minimum Remaining Values).
    public class GraphColoringSolver
    {
        private int V;          // Кількість вершин (регіонів)
        private int m;          // Кількість доступних кольорів
        private int[,] graph;   // Матриця суміжності
        private int[] color;    // Масив кольорів

        /// Конструктор
        public GraphColoringSolver(int[,] adjacencyMatrix, int numColors)
        {
            this.graph = adjacencyMatrix;
            this.V = graph.GetLength(0);
            this.m = numColors;
            this.color = new int[V];
        }

        /// Головний метод
        public void Solve()
        {
            if (!SolveColoringUtil())
            {
                Console.WriteLine($"❌ Рішення не знайдено для {m} кольорів.");
            }
            else
            {
                Console.WriteLine($"✅ Рішення знайдено для {m} кольорів!");
                PrintSolution();
            }
        }

        /// === ЕВРИСТИКА MRV ===
        /// Вибирає вершину з найменшою кількістю допустимих кольорів.
        private int SelectNextVertex()
        {
            int minRemaining = int.MaxValue;
            int selected = -1;

            for (int v = 0; v < V; v++)
            {
                if (color[v] == 0) // якщо вершина ще не розфарбована
                {
                    int available = 0;
                    for (int c = 1; c <= m; c++)
                        if (IsSafe(v, c))
                            available++;

                    if (available < minRemaining)
                    {
                        minRemaining = available;
                        selected = v;
                    }
                }
            }
            return selected;
        }

        /// Рекурсивна функція з евристикою MRV
        private bool SolveColoringUtil()
        {
            int v = SelectNextVertex(); // вибираємо вершину за MRV
            if (v == -1)
                return true; // всі вершини розфарбовані

            for (int c = 1; c <= m; c++)
            {
                if (IsSafe(v, c))
                {
                    color[v] = c;

                    if (SolveColoringUtil())
                        return true;

                    color[v] = 0; // відкат
                }
            }

            return false;
        }

        /// Перевірка безпеки (чи можна фарбувати вершину v у колір c)
        private bool IsSafe(int v, int c)
        {
            for (int i = 0; i < V; i++)
            {
                if (graph[v, i] == 1 && color[i] == c)
                    return false;
            }
            return true;
        }

        /// Вивід результату
        private void PrintSolution()
        {
            Console.WriteLine("\nРозподіл кольорів по регіонах:");
            string[] colorNames = { "Немає", "Червоний", "Зелений", "Синій", "Жовтий", "Фіолетовий" };

            for (int i = 0; i < V; i++)
            {
                string colorName = (color[i] < colorNames.Length) ? colorNames[color[i]] : $"Колір {color[i]}";
                Console.WriteLine($"Регіон {i + 1} → {colorName}");
            }
        }

        /// Точка входу в програму
        static void Main(string[] args)
        {
            Console.WriteLine("--- Лабораторна Робота: CSP (Розфарбовування Карти з Евристикою MRV) ---\n");

            // Матриця суміжності для 5 регіонів
            int[,] adjacencyMatrix = new int[,]
            {
                // R1(0), R2(1), R3(2), R4(3), R5(4)
                { 0, 1, 1, 1, 0 }, // R1
                { 1, 0, 1, 0, 0 }, // R2
                { 1, 1, 0, 0, 1 }, // R3
                { 1, 0, 0, 0, 1 }, // R4
                { 0, 0, 1, 1, 0 }  // R5
            };

            int m = 3; // кількість кольорів

            GraphColoringSolver solver = new GraphColoringSolver(adjacencyMatrix, m);
            solver.Solve();

            Console.WriteLine("\n--- Експеримент: 2 кольори ---");
            GraphColoringSolver solver2 = new GraphColoringSolver(adjacencyMatrix, 2);
            solver2.Solve();
        }
    }
}
