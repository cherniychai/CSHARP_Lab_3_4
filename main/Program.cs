using System;
using System.Globalization;
using Lab4;

namespace Lab4
{
    class Program
    {
        private static Triangle triangle = null;
        private static Rectangle rectangle = null;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;

            while (true)
            {
                Console.WriteLine("\n================ ГЛАВНОЕ МЕНЮ ================");
                Console.WriteLine("1 - Работа с Треугольником");
                Console.WriteLine("2 - Работа с Прямоугольником");
                Console.WriteLine("0 - Выход");

                int choice = ReadMenuChoice(2);
                if (choice == 1) TriangleMenu();
                else if (choice == 2) RectangleMenu();
                else break;
            }
        }

        // Меню для работы с треугольником
        private static void TriangleMenu()
        {
            while (true)
            {
                Console.WriteLine("\n\n================ ТРЕУГОЛЬНИК ================");

                if (triangle == null)
                    Console.WriteLine("Статус: Треугольник ещё не создан.");
                else
                {
                    Console.WriteLine("Текущее состояние:");
                    Console.WriteLine(triangle.GetState()); // Показываем тип, стороны и координаты сразу
                }

                Console.WriteLine("\nДействия:");
                Console.WriteLine("1 - Создать треугольник");
                Console.WriteLine("2 - Переместить");
                Console.WriteLine("3 - Повернуть");
                Console.WriteLine("4 - Масштабировать");
                Console.WriteLine("5 - Проверить точку внутри");
                Console.WriteLine("0 - Назад");

                int c = ReadMenuChoice(5);
                switch (c)
                {
                    case 1: CreateTriangle(); break;
                    case 2: if (RequireTriangle()) RunOp(() => MoveFigure(triangle)); break;
                    case 3: if (RequireTriangle()) RotateTriangle(); break;
                    case 4: if (RequireTriangle()) ScaleTriangle(); break;
                    case 5: if (RequireTriangle()) CheckPoint(triangle); break;
                    default: return;
                }
            }
        }

        private static bool RequireTriangle()
        {
            if (triangle != null) return true;
            Pause("\nОшибка: Сначала создайте треугольник (пункт 1).");
            return false;
        }

        private static void CreateTriangle()
        {
            Console.WriteLine("\n--- Создание треугольника ---");
            Console.WriteLine("1 - По координатам вершин A, B, C");
            Console.WriteLine("2 - По длинам сторон a, b, c");
            Console.WriteLine("0 - Отмена");
            int way = ReadMenuChoice(2);
            if (way == 0) return;

            RunOp(() =>
            {
                if (way == 1)
                {
                    double x1, y1, x2, y2, x3, y3;
                    if (!ReadDouble("x1 (A)", out x1) || !ReadDouble("y1 (A)", out y1) ||
                        !ReadDouble("x2 (B)", out x2) || !ReadDouble("y2 (B)", out y2) ||
                        !ReadDouble("x3 (C)", out x3) || !ReadDouble("y3 (C)", out y3))
                        return false;

                    triangle = new Triangle(x1, y1, x2, y2, x3, y3);
                    Console.WriteLine("\nТреугольник успешно создан!");
                    return true;
                }
                else
                {
                    double a, b, c;
                    if (!ReadDouble("Сторона a", out a) || !ReadDouble("Сторона b", out b) || !ReadDouble("Сторона c", out c))
                        return false;

                    triangle = new Triangle(a, b, c);
                    Console.WriteLine("\nТреугольник успешно создан!");
                    return true;
                }
            });
        }

        // Меню для работы с прямоугольником
        private static void RectangleMenu()
        {
            while (true)
            {
                Console.WriteLine("\n\n================ ПРЯМОУГОЛЬНИК ================");

                if (rectangle == null)
                    Console.WriteLine("Статус: Прямоугольник ещё не создан.");
                else
                {
                    Console.WriteLine("Текущее состояние:");
                    Console.WriteLine(rectangle.GetState());
                }

                Console.WriteLine("\nДействия:");
                Console.WriteLine("1 - Создать прямоугольник");
                Console.WriteLine("2 - Переместить");
                Console.WriteLine("3 - Повернуть");
                Console.WriteLine("4 - Масштабировать (k > 0)");
                Console.WriteLine("5 - Проверить точку внутри");
                Console.WriteLine("0 - Назад");

                int c = ReadMenuChoice(5);
                switch (c)
                {
                    case 1: CreateRectangle(); break;
                    case 2: if (RequireRectangle()) RunOp(() => MoveFigure(rectangle)); break;
                    case 3: if (RequireRectangle()) RotateRectangle(); break;
                    case 4: if (RequireRectangle()) ScaleRectangle(); break;
                    case 5: if (RequireRectangle()) CheckPoint(rectangle); break;
                    default: return;
                }
            }
        }

        private static bool RequireRectangle()
        {
            if (rectangle != null) return true;
            Pause("\nОшибка: Сначала создайте прямоугольник (пункт 1).");
            return false;
        }

        private static void CreateRectangle()
        {
            Console.WriteLine("\n--- Создание прямоугольника ---");
            Console.WriteLine("1 - По трём вершинам F, G, H (прямой угол при G)");
            Console.WriteLine("2 - По вершине F и сторонам d, e");
            Console.WriteLine("0 - Отмена");
            int way = ReadMenuChoice(2);
            if (way == 0) return;

            RunOp(() =>
            {
                if (way == 1)
                {
                    double xf, yf, xg, yg, xh, yh;
                    if (!ReadDouble("xF (F)", out xf) || !ReadDouble("yF (F)", out yf) ||
                        !ReadDouble("xG (G)", out xg) || !ReadDouble("yG (G)", out yg) ||
                        !ReadDouble("xH (H)", out xh) || !ReadDouble("yH (H)", out yh))
                        return false;

                    rectangle = new Rectangle(xf, yf, xg, yg, xh, yh);
                    Console.WriteLine("\nПрямоугольник успешно создан!");
                    return true;
                }
                else
                {
                    double xf, yf, d, e;
                    if (!ReadDouble("xF (F)", out xf) || !ReadDouble("yF (F)", out yf) ||
                        !ReadDouble("Сторона d", out d) || !ReadDouble("Сторона e", out e))
                        return false;

                    rectangle = new Rectangle(xf, yf, d, e);
                    Console.WriteLine("\nПрямоугольник успешно создан!");
                    return true;
                }
            });
        }

        // общее

        private static bool MoveFigure(Triangle fig)
        {
            double dx, dy;
            if (!ReadDouble("Δx (смещение X)", out dx)) return false;
            if (!ReadDouble("Δy (смещение Y)", out dy)) return false;
            fig.Move(dx, dy);
            Console.WriteLine("\nФигура перемещена.");
            return true;
        }

        private static void RotateTriangle()
        {
            Console.WriteLine("\n--- Поворот ---");
            Console.WriteLine("1 - Вокруг вершины");
            Console.WriteLine("2 - Вокруг центроида");
            Console.WriteLine("3 - Вокруг произвольной точки");
            Console.WriteLine("0 - Отмена");
            int way = ReadMenuChoice(3);
            if (way == 0) return;

            RunOp(() =>
            {
                double angle;
                if (!ReadDouble("Угол (градусы)", out angle)) return false;

                if (way == 1)
                {
                    int v; if (!ReadInt("Номер вершины (1-3)", 1, 3, out v)) return false;
                    triangle.RotateAroundVertex(v, angle);
                }
                else if (way == 2)
                {
                    triangle.RotateAroundCentroid(angle);
                }
                else
                {
                    double xd, yd;
                    if (!ReadDouble("xD центра", out xd) || !ReadDouble("yD центра", out yd)) return false;
                    triangle.RotateAroundPoint(xd, yd, angle);
                }
                Console.WriteLine("\nПоворот выполнен.");
                return true;
            });
        }

        private static void RotateRectangle()
        {
            Console.WriteLine("\n--- Поворот ---");
            Console.WriteLine("1 - Вокруг вершины (1-4)");
            Console.WriteLine("2 - Вокруг центроида");
            Console.WriteLine("3 - Вокруг произвольной точки");
            Console.WriteLine("0 - Отмена");
            int way = ReadMenuChoice(3);
            if (way == 0) return;

            RunOp(() =>
            {
                double angle;
                if (!ReadDouble("Угол (градусы)", out angle)) return false;

                if (way == 1)
                {
                    int v; if (!ReadInt("Номер вершины (1-4)", 1, 4, out v)) return false;
                    rectangle.RotateAroundVertex(v, angle);
                }
                else if (way == 2)
                {
                    rectangle.RotateAroundCentroid(angle);
                }
                else
                {
                    double xd, yd;
                    if (!ReadDouble("xD центра", out xd) || !ReadDouble("yD центра", out yd)) return false;
                    rectangle.RotateAroundPoint(xd, yd, angle);
                }
                Console.WriteLine("\nПоворот выполнен.");
                return true;
            });
        }

        private static void ScaleTriangle()
        {
            Console.WriteLine("\n--- Масштабирование ---");
            Console.WriteLine("1 - Относительно вершины");
            Console.WriteLine("2 - Относительно центроида");
            Console.WriteLine("0 - Отмена");
            int way = ReadMenuChoice(3);
            if (way == 0) return;

            RunOp(() =>
            {
                double k;
                if (!ReadDouble("Коэффициент k (>0)", out k)) return false;

                if (way == 1)
                {
                    int v; if (!ReadInt("Номер вершины (1-3)", 1, 3, out v)) return false;
                    triangle.ScaleAroundVertex(v, k);
                }
                else
                {
                    triangle.ScaleAroundCentroid(k);
                }
                Console.WriteLine("\nМасштабирование выполнено.");
                return true;
            });
        }

        private static void ScaleRectangle()
        {
            Console.WriteLine("\n--- Масштабирование ---");
            Console.WriteLine("1 - Относительно вершины");
            Console.WriteLine("2 - Относительно центроида");
            Console.WriteLine("0 - Отмена");
            int way = ReadMenuChoice(3);
            if (way == 0) return;

            RunOp(() =>
            {
                double k;
                if (!ReadDouble("Коэффициент k (>0)", out k)) return false;

                if (way == 1)
                {
                    int v; if (!ReadInt("Номер вершины (1-4)", 1, 4, out v)) return false;
                    rectangle.ScaleAroundVertex(v, k);
                }
                else
                {
                    rectangle.ScaleAroundCentroid(k);
                }
                Console.WriteLine("\nМасштабирование выполнено.");
                return true;
            });
        }

        private static void CheckPoint(Triangle fig)
        {
            double xp, yp;
            if (!ReadDouble("xP (точка)", out xp)) return;
            if (!ReadDouble("yP (точка)", out yp)) return;

            bool inside = fig.Contains(xp, yp);
            Console.WriteLine();
            if (inside)
                Console.WriteLine($"Точка ({F(xp)}; {F(yp)}) ПРИНАДЛЕЖИТ фигуре.");
            else
                Console.WriteLine($"Точка ({F(xp)}; {F(yp)}) НЕ принадлежит фигуре.");
            Pause();
        }

        // утиль

        private static int ReadMenuChoice(int max)
        {
            while (true)
            {
                Console.Write($"Выберите пункт (0-{max}): ");
                string s = Console.ReadLine()?.Trim();
                if (string.IsNullOrEmpty(s)) continue;
                if (s.ToLower() == "b" || s.ToLower() == "назад") return 0;
                if (int.TryParse(s, out int val) && val >= 0 && val <= max)
                    return val;
                Console.WriteLine("Ошибка ввода. Попробуйте снова.");
            }
        }

        private static bool ReadDouble(string prompt, out double value)
        {
            while (true)
            {
                Console.Write($"{prompt} (или 'b' для отмены): ");
                string s = Console.ReadLine()?.Trim();
                if (string.IsNullOrEmpty(s)) continue;
                if (s.ToLower() == "b" || s.ToLower() == "назад") { value = 0; return false; }
                s = s.Replace(',', '.');
                if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
                    return true;
                Console.WriteLine("Ошибка: введите корректное число.");
            }
        }

        private static bool ReadInt(string prompt, int min, int max, out int value)
        {
            while (true)
            {
                Console.Write($"{prompt} [{min}..{max}] (или 'b'): ");
                string s = Console.ReadLine()?.Trim();
                if (string.IsNullOrEmpty(s)) continue;
                if (s.ToLower() == "b" || s.ToLower() == "назад") { value = 0; return false; }
                if (int.TryParse(s, out value) && value >= min && value <= max)
                    return true;
                Console.WriteLine($"Ошибка: введите целое число от {min} до {max}.");
            }
        }

        private static void RunOp(Func<bool> operation)
        {
            try
            {
                if (!operation()) return;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[ОШИБКА]: {ex.Message}");
                Pause("Нажмите Enter, чтобы вернуться в меню...");
            }
        }

        private static void Pause(string msg = "\nНажмите Enter для продолжения...")
        {
            Console.Write(msg);
            Console.ReadLine();
        }

        private static string F(double v) => v.ToString("F2", CultureInfo.InvariantCulture);
    }
}