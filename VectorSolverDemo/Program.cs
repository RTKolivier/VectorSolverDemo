using System.Numerics;

namespace VectorSolverDemo;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.WriteLine("=== Демонстрация работы с векторами ===\n");

            // 1. Создание векторов разными способами
            Console.WriteLine("1. Создание векторов:");

            // Через конструктор
            Vector v1 = new Vector(new double[] { 1, 2, 3 });
            Vector v2 = new Vector(new double[] { 4, 5, 6 });

            // Генерация случайного вектора
            Vector v3 = Vector.GenerateRandom(3, 0, 5);

            Console.WriteLine($"v1 = {v1}");
            Console.WriteLine($"v2 = {v2}");
            Console.WriteLine($"v3 (случайный) = {v3}");

            // 2. Операции с векторами
            Console.WriteLine("\n2. Операции с векторами:");
            Console.WriteLine($"Длина v1: {v1.Magnitude:F3}");
            Console.WriteLine($"Координата v1[1]: {v1[1]}");
            Console.WriteLine($"Скалярное произведение v1·v2: {v1.DotProduct(v2)}");
            Console.WriteLine($"Расстояние между v1 и v2: {v1.DistanceTo(v2):F3}");

            Vector sum = v1 + v2;
            Vector diff = v1 - v2;
            Vector scaled = v1 * 2.5;

            Console.WriteLine($"v1 + v2 = {sum}");
            Console.WriteLine($"v1 - v2 = {diff}");
            Console.WriteLine($"v1 * 2.5 = {scaled}");

            // 3. Работа с Solver
            Console.WriteLine("\n3. Работа с решателем (Solver):");

            Solver solver = new Solver();
            solver.AddVector(v1);
            solver.AddVector(v2);
            solver.AddVector(v3);

            // Добавляем еще несколько случайных векторов
            for (int i = 0; i < 3; i++)
                solver.AddVector(Vector.GenerateRandom(3, -5, 5));

            Console.WriteLine($"Добавлено {solver.Count} векторов");

            // 4. Средний вектор
            Vector mean = solver.CalculateMedium();
            Console.WriteLine($"\n4. Средний вектор всех векторов: {mean}");

            // 5. Поиск ближайшего и самого далекого
            Vector target = new Vector(new double[] { 0, 0, 0 });
            Vector nearest = solver.FindNearest(target);
            Vector farthest = solver.FindFarthest(target);

            Console.WriteLine($"\n5. Поиск относительно точки {target}:");
            Console.WriteLine($"Ближайший вектор: {nearest}, расстояние: {target.DistanceTo(nearest):F3}");
            Console.WriteLine($"Самый далекий вектор: {farthest}, расстояние: {target.DistanceTo(farthest):F3}");

            // 6. Нормализация всех векторов
            Console.WriteLine("\n6. Нормализация всех векторов:");
            Console.WriteLine("До нормализации:");
            var vectorsBefore = solver.GetVectors();
            for (int i = 0; i < Math.Min(3, vectorsBefore.Count); i++)
                Console.WriteLine($"  Вектор {i + 1}: {vectorsBefore[i]}, длина: {vectorsBefore[i].Magnitude:F3}");

            solver.NormalizeAll();

            Console.WriteLine("\nПосле нормализации (все длины должны быть 1):");
            var vectorsAfter = solver.GetVectors();
            for (int i = 0; i < Math.Min(3, vectorsAfter.Count); i++)
                Console.WriteLine($"  Вектор {i + 1}: {vectorsAfter[i]}, длина: {vectorsAfter[i].Magnitude:F3}");

            // Проверка, что все векторы нормализованы
            bool allNormalized = vectorsAfter.All(v => Math.Abs(v.Magnitude - 1.0) < 1e-10);
            Console.WriteLine($"\nВсе векторы нормализованы: {allNormalized}");

            // 7. Демонстрация обработки ошибок
            Console.WriteLine("\n7. Демонстрация обработки ошибок:");

            try
            {
                Vector nullVector = null;
                Console.WriteLine("Попытка создать вектор с null...");
                // Vector badVector = new Vector(null);
            }
            catch (ArgumentNullException ex)
            {
                Console.WriteLine($"  Перехвачено исключение: {ex.Message}");
            }

            try
            {
                Console.WriteLine("Попытка нормализовать нулевой вектор...");
                Vector zeroVector = new Vector(new double[] { 0, 0, 0 });
                zeroVector.Normalize();
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"  Перехвачено исключение: {ex.Message}");
            }

            try
            {
                Console.WriteLine("Попытка сложить векторы разной размерности...");
                Vector v2d = new Vector(new double[] { 1, 2 });
                Vector v3d = new Vector(new double[] { 1, 2, 3 });
                Vector badSum = v2d + v3d;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"  Перехвачено исключение: {ex.Message}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Необработанное исключение: {ex.Message}");
        }

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}