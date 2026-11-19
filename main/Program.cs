using System;
using System.Globalization;
using System.Linq;
using System.Text;

namespace GeometryLab
{
    internal static class Program
    {
        private static Triangle _triangle;
        private static Rectangle _rectangle;

        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            bool exitRequested = false;
            while (!exitRequested)
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("       ЛАБОРАТОРНАЯ РАБОТА № 4");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Работа с треугольником");
                Console.WriteLine("2. Работа с прямоугольником");
                Console.WriteLine("0. Выход из программы");

                string choice = ReadMenuChoice(new string[] { "1", "2" }, "Ваш выбор: ");
                if (choice == "0")
                    exitRequested = true;
                else if (choice == "1")
                    RunTriangleMenu();
                else if (choice == "2")
                    RunRectangleMenu();
            }

            Console.WriteLine("Работа программы завершена.");
        }

        private static void RunTriangleMenu()
        {
            bool returnToMainMenu = false;
            while (!returnToMainMenu)
            {
                Console.Clear();
                Console.WriteLine("========== ТРЕУГОЛЬНИК ==========");
                if (_triangle == null)
                    Console.WriteLine("Треугольник ещё не создан. Сначала выберите создание.");
                else
                    Console.WriteLine(_triangle.GetState());

                Console.WriteLine("1. Создать / заменить треугольник");
                Console.WriteLine("2. Переместить треугольник");
                Console.WriteLine("3. Изменить размер треугольника");
                Console.WriteLine("4. Повернуть треугольник");
                Console.WriteLine("5. Проверить принадлежность точки");
                Console.WriteLine("0. Вернуться в главное меню");

                string choice = ReadMenuChoice(new string[] { "1", "2", "3", "4", "5" }, "Ваш выбор: ");
                if (choice == "0")
                    returnToMainMenu = true;
                else if (choice == "1")
                    ExecuteWithRetry(CreateTriangle);
                else if (choice == "2")
                    ExecuteWithRetry(MoveTriangle);
                else if (choice == "3")
                    ExecuteWithRetry(ResizeTriangle);
                else if (choice == "4")
                    ExecuteWithRetry(RotateTriangle);
                else if (choice == "5")
                    ExecuteWithRetry(CheckTrianglePoint);
            }
        }

        private static void RunRectangleMenu()
        {
            bool returnToMainMenu = false;
            while (!returnToMainMenu)
            {
                Console.Clear();
                Console.WriteLine("========== ПРЯМОУГОЛЬНИК ==========");
                if (_rectangle == null)
                    Console.WriteLine("Прямоугольник ещё не создан. Сначала выберите создание.");
                else
                    Console.WriteLine(_rectangle.GetState());

                Console.WriteLine("1. Создать / заменить прямоугольник");
                Console.WriteLine("2. Переместить прямоугольник");
                Console.WriteLine("3. Изменить размер прямоугольника");
                Console.WriteLine("4. Повернуть прямоугольник");
                Console.WriteLine("5. Проверить принадлежность точки");
                Console.WriteLine("0. Вернуться в главное меню");

                string choice = ReadMenuChoice(new string[] { "1", "2", "3", "4", "5" }, "Ваш выбор: ");
                if (choice == "0")
                    returnToMainMenu = true;
                else if (choice == "1")
                    ExecuteWithRetry(CreateRectangle);
                else if (choice == "2")
                    ExecuteWithRetry(MoveRectangle);
                else if (choice == "3")
                    ExecuteWithRetry(ResizeRectangle);
                else if (choice == "4")
                    ExecuteWithRetry(RotateRectangle);
                else if (choice == "5")
                    ExecuteWithRetry(CheckRectanglePoint);
            }
        }

        private static void ExecuteWithRetry(Action action)
        {
            bool operationFinished = false;
            while (!operationFinished)
            {
                try
                {
                    action();
                    operationFinished = true;
                }
                catch (UserCancelledException)
                {
                    operationFinished = true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine();
                    Console.WriteLine("ОШИБКА: " + ex.Message);
                    if (!AskRetryOrBack("1. Повторить операцию", "0. Вернуться в меню фигуры"))
                        operationFinished = true;
                }
            }
        }

        private static void CreateTriangle()
        {
            Console.WriteLine();
            Console.WriteLine("Создание треугольника:");
            Console.WriteLine("1. Создать треугольник по умолчанию");
            Console.WriteLine("2. Задать координаты трех вершин");
            Console.WriteLine("3. Задать длины трех сторон");
            Console.WriteLine("0. Назад");
            string choice = ReadMenuChoice(new string[] { "1", "2", "3" }, "Ваш выбор: ");

            Triangle created;
            if (choice == "0") throw new UserCancelledException();

            if (choice == "1")
                created = new Triangle();
            else if (choice == "2")
            {
                Console.WriteLine("Введите координаты вершин A, B и C.");
                Point2D a = ReadPoint("A");
                Point2D b = ReadPoint("B");
                Point2D c = ReadPoint("C");
                created = new Triangle(a, b, c);
            }
            else
            {
                Console.WriteLine("Стороны обозначаются так: a = BC, b = AC, c = AB.");
                double a = ReadSide("Введите длину стороны a = BC: ");
                double b = ReadSide("Введите длину стороны b = AC: ");
                double c = ReadSide("Введите длину стороны c = AB: ");
                created = new Triangle(a, b, c);
            }

            _triangle = created;
            Console.WriteLine("Треугольник успешно создан.");
            Console.WriteLine(_triangle.GetState());
            Pause();
        }

        private static void CreateRectangle()
        {
            Console.WriteLine();
            Console.WriteLine("Создание прямоугольника:");
            Console.WriteLine("1. Создать прямоугольник по умолчанию");
            Console.WriteLine("2. Задать координаты трех вершин F, G, H");
            Console.WriteLine("3. Задать вершину F и длины двух сторон");
            Console.WriteLine("0. Назад");
            string choice = ReadMenuChoice(new string[] { "1", "2", "3" }, "Ваш выбор: ");

            Rectangle created;
            if (choice == "0") throw new UserCancelledException();

            if (choice == "1")
                created = new Rectangle();
            else if (choice == "2")
            {
                Console.WriteLine("F — общая вершина двух сторон. G и H — соседние с F вершины.");
                Point2D f = ReadPoint("F");
                Point2D g = ReadPoint("G");
                Point2D h = ReadPoint("H");
                created = new Rectangle(f, g, h);
            }
            else
            {
                Console.WriteLine("Сторона FG будет направлена вдоль +X, сторона FH — вдоль +Y.");
                double x = ReadCoordinate("Введите X вершины F: ");
                double y = ReadCoordinate("Введите Y вершины F: ");
                double width = ReadSide("Введите длину стороны FG: ");
                double height = ReadSide("Введите длину стороны FH: ");
                created = new Rectangle(x, y, width, height);
            }

            _rectangle = created;
            Console.WriteLine("Прямоугольник успешно создан.");
            Console.WriteLine(_rectangle.GetState());
            Pause();
        }

        private static void MoveTriangle()
        {
            EnsureTriangle();
            double dx = ReadFiniteNumber("Введите смещение по X (dx): ");
            double dy = ReadFiniteNumber("Введите смещение по Y (dy): ");
            _triangle.Move(dx, dy);
            Console.WriteLine("Треугольник перемещён.");
            Console.WriteLine(_triangle.GetState());
            Pause();
        }

        private static void MoveRectangle()
        {
            EnsureRectangle();
            double dx = ReadFiniteNumber("Введите смещение по X (dx): ");
            double dy = ReadFiniteNumber("Введите смещение по Y (dy): ");
            _rectangle.Move(dx, dy);
            Console.WriteLine("Прямоугольник перемещён.");
            Console.WriteLine(_rectangle.GetState());
            Pause();
        }

        private static void ResizeTriangle()
        {
            EnsureTriangle();
            double factor = ReadPositiveFactor();
            Point2D pivot = ReadResizePivot(_triangle);
            _triangle.Resize(factor, pivot);
            Console.WriteLine("Размер треугольника изменён.");
            Console.WriteLine(_triangle.GetState());
            Pause();
        }

        private static void ResizeRectangle()
        {
            EnsureRectangle();
            double factor = ReadPositiveFactor();
            Point2D pivot = ReadResizePivot(_rectangle);
            _rectangle.Resize(factor, pivot);
            Console.WriteLine("Размер прямоугольника изменён.");
            Console.WriteLine(_rectangle.GetState());
            Pause();
        }

        private static void RotateTriangle()
        {
            EnsureTriangle();
            double angle = ReadFiniteNumber("Введите угол поворота в градусах (против часовой стрелки — положительный): ");
            Point2D pivot = ReadRotationPivot(_triangle);
            _triangle.Rotate(angle, pivot);
            Console.WriteLine("Треугольник повёрнут.");
            Console.WriteLine(_triangle.GetState());
            Pause();
        }

        private static void RotateRectangle()
        {
            EnsureRectangle();
            double angle = ReadFiniteNumber("Введите угол поворота в градусах (против часовой стрелки — положительный): ");
            Point2D pivot = ReadRotationPivot(_rectangle);
            _rectangle.Rotate(angle, pivot);
            Console.WriteLine("Прямоугольник повёрнут.");
            Console.WriteLine(_rectangle.GetState());
            Pause();
        }

        private static void CheckTrianglePoint()
        {
            EnsureTriangle();
            Point2D p = ReadPoint("P");
            Console.WriteLine(_triangle.ContainsPoint(p.X, p.Y)
                ? "Точка принадлежит треугольнику (находится внутри или на границе)."
                : "Точка не принадлежит треугольнику.");
            Pause();
        }

        private static void CheckRectanglePoint()
        {
            EnsureRectangle();
            Point2D p = ReadPoint("P");
            Console.WriteLine(_rectangle.ContainsPoint(p.X, p.Y)
                ? "Точка принадлежит прямоугольнику (находится внутри или на границе)."
                : "Точка не принадлежит прямоугольнику.");
            Pause();
        }

        private static void EnsureTriangle()
        {
            if (_triangle == null)
                throw new InvalidOperationException("Сначала необходимо создать треугольник.");
        }

        private static void EnsureRectangle()
        {
            if (_rectangle == null)
                throw new InvalidOperationException("Сначала необходимо создать прямоугольник.");
        }

        private static Point2D ReadPoint(string label)
        {
            double x = ReadCoordinate("Введите X точки " + label + ": ");
            double y = ReadCoordinate("Введите Y точки " + label + ": ");
            return new Point2D(x, y);
        }

        private static double ReadCoordinate(string prompt)
        {
            return ReadNumber(prompt,
                delegate(double value) { return value >= Triangle.MinCoordinate && value <= Triangle.MaxCoordinate; },
                "Координата должна находиться в диапазоне от -200 до 200.");
        }

        private static double ReadSide(string prompt)
        {
            return ReadNumber(prompt,
                delegate(double value) { return value > Triangle.MinSideLength; },
                "Длина стороны должна быть больше 0,01.");
        }

        private static double ReadFiniteNumber(string prompt)
        {
            return ReadNumber(prompt,
                delegate(double value) { return !double.IsNaN(value) && !double.IsInfinity(value); },
                "Необходимо ввести конечное число.");
        }

        private static double ReadPositiveFactor()
        {
            return ReadNumber("Введите коэффициент масштабирования k (> 0): ",
                delegate(double value) { return value > 0.0; },
                "Коэффициент масштабирования должен быть больше нуля. Диапазон сверху не ограничен, но итоговые координаты должны остаться в пределах от -200 до 200.");
        }

        private static double ReadNumber(string prompt, Func<double, bool> validator, string validationError)
        {
            double result = 0.0;
            bool numberRead = false;

            while (!numberRead)
            {
                Console.Write(prompt + "[B — назад]: ");
                string input = Console.ReadLine();

                if (input == null || input.Trim().Equals("B", StringComparison.OrdinalIgnoreCase))
                    throw new UserCancelledException();

                double value;
                string normalized = input.Trim().Replace(',', '.');
                bool parsed = double.TryParse(normalized, NumberStyles.Float,
                    CultureInfo.InvariantCulture, out value);

                if (!parsed || double.IsNaN(value) || double.IsInfinity(value))
                {
                    Console.WriteLine("ОШИБКА: введено некорректное число.");
                    if (!AskRetryOrBack("1. Повторить ввод", "0. Вернуться в меню фигуры"))
                        throw new UserCancelledException();
                }
                else if (!validator(value))
                {
                    Console.WriteLine("ОШИБКА: " + validationError);
                    if (!AskRetryOrBack("1. Повторить ввод", "0. Вернуться в меню фигуры"))
                        throw new UserCancelledException();
                }
                else
                {
                    result = value;
                    numberRead = true;
                }
            }

            return result;
        }

        private static Point2D ReadResizePivot(Triangle figure)
        {
            Console.WriteLine();
            Console.WriteLine("Относительно какой точки изменить размер?");
            Console.WriteLine("1. Относительно центра фигуры");
            Console.WriteLine("2. Относительно вершины");
            Console.WriteLine("0. Назад");
            string choice = ReadMenuChoice(new string[] { "1", "2" }, "Ваш выбор: ");

            if (choice == "0") throw new UserCancelledException();
            if (choice == "1") return figure.Center;
            return ReadVertexPivot(figure);
        }

        private static Point2D ReadRotationPivot(Triangle figure)
        {
            Console.WriteLine();
            Console.WriteLine("Относительно какой точки повернуть фигуру?");
            Console.WriteLine("1. Относительно центра фигуры");
            Console.WriteLine("2. Относительно вершины");
            Console.WriteLine("3. Относительно произвольной точки");
            Console.WriteLine("0. Назад");
            string choice = ReadMenuChoice(new string[] { "1", "2", "3" }, "Ваш выбор: ");

            if (choice == "0") throw new UserCancelledException();
            if (choice == "1") return figure.Center;
            if (choice == "2") return ReadVertexPivot(figure);
            return ReadPoint("D (центр вращения)");
        }

        private static Point2D ReadVertexPivot(Triangle figure)
        {
            Console.WriteLine("Выберите вершину:");
            for (int i = 0; i < figure.VertexCount; i++)
                Console.WriteLine((i + 1) + ". " + figure.GetVertexLabel(i) + " = " + figure.GetVertexAt(i));
            Console.WriteLine("0. Назад");

            string[] options = Enumerable.Range(1, figure.VertexCount)
                .Select(delegate(int value) { return value.ToString(CultureInfo.InvariantCulture); })
                .ToArray();
            string choice = ReadMenuChoice(options, "Номер вершины: ");
            if (choice == "0") throw new UserCancelledException();
            int index = int.Parse(choice, CultureInfo.InvariantCulture) - 1;
            return figure.GetVertexAt(index);
        }

        private static string ReadMenuChoice(string[] allowed, string prompt)
        {
            string selectedChoice = "0";
            bool choiceRead = false;

            while (!choiceRead)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (input == null)
                {
                    selectedChoice = "0";
                    choiceRead = true;
                }
                else
                {
                    input = input.Trim();
                    if (input == "0" || allowed.Contains(input))
                    {
                        selectedChoice = input;
                        choiceRead = true;
                    }
                    else
                    {
                        Console.WriteLine("ОШИБКА: такого пункта меню нет.");
                        if (!AskRetryOrBack("1. Повторить выбор", "0. Вернуться в предыдущее меню"))
                        {
                            selectedChoice = "0";
                            choiceRead = true;
                        }
                    }
                }
            }

            return selectedChoice;
        }

        private static bool AskRetryOrBack(string retryText, string backText)
        {
            bool answerReceived = false;
            bool retry = false;

            while (!answerReceived)
            {
                Console.WriteLine();
                Console.WriteLine(retryText);
                Console.WriteLine(backText);
                Console.Write("Ваш выбор: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    retry = true;
                    answerReceived = true;
                }
                else if (choice == "0" || choice == null)
                {
                    retry = false;
                    answerReceived = true;
                }
                else
                {
                    Console.WriteLine("ОШИБКА: введите 1 для повтора или 0 для возврата.");
                }
            }

            return retry;
        }

        private static void Pause()
        {
            bool pauseFinished = false;

            while (!pauseFinished)
            {
                Console.WriteLine();
                Console.WriteLine("Нажмите Enter или введите 0, чтобы вернуться в меню фигуры.");
                string input = Console.ReadLine();
                if (input == null || input.Trim() == String.Empty || input.Trim() == "0")
                {
                    pauseFinished = true;
                }
                else
                {
                    Console.WriteLine("ОШИБКА: нажмите Enter или введите 0 для возврата.");
                    if (!AskRetryOrBack("1. Повторить", "0. Вернуться в меню фигуры"))
                        pauseFinished = true;
                }
            }
        }
    }
}
