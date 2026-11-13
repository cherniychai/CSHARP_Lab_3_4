using System;
using System.Globalization;
using System.Linq;
using System.Text;

namespace GeometryLab
{
    public class Triangle
    {
        public const double MinCoordinate = -200.0;
        public const double MaxCoordinate = 200.0;
        public const double MinSideLength = 0.01;

        protected const double Epsilon = 1e-9;

        private Point2D _a;
        private Point2D _b;
        private Point2D _c;

        public Point2D A { get { return new Point2D(_a.X, _a.Y); } set { SetBaseVertices(value, _b, _c); } }
        public Point2D B { get { return new Point2D(_b.X, _b.Y); } set { SetBaseVertices(_a, value, _c); } }
        public Point2D C { get { return new Point2D(_c.X, _c.Y); } set { SetBaseVertices(_a, _b, value); } }

        public virtual Point2D Center
        {
            get
            {
                return new Point2D(
                    (_a.X + _b.X + _c.X) / 3.0,
                    (_a.Y + _b.Y + _c.Y) / 3.0);
            }
        }

        public int VertexCount { get { return GetVerticesInternal().Length; } }

        public Triangle() : this(new Point2D(), new Point2D(4, 0), new Point2D(0, 3))
        {
        }

        // Создание треугольника по координатам трех вершин
        public Triangle(Point2D a, Point2D b, Point2D c)
        {
            SetBaseVertices(a, b, c);
        }

        // Создание треугольника по координатам трех вершин
        public Triangle(double x1, double y1, double x2, double y2, double x3, double y3)
            : this(new Point2D(x1, y1), new Point2D(x2, y2), new Point2D(x3, y3))
        {
        }

        // Создание треугольника по длинам сторон
        public Triangle(double sideA, double sideB, double sideC)
            : this(CreateVerticesFromSides(sideA, sideB, sideC))
        {
        }

        private Triangle(Point2D[] vertices)
            : this(vertices[0], vertices[1], vertices[2])
        {
        }

        private static Point2D[] CreateVerticesFromSides(double sideA, double sideB, double sideC)
        {
            ValidateSideLength(sideA, "Сторона a");
            ValidateSideLength(sideB, "Сторона b");
            ValidateSideLength(sideC, "Сторона c");

            if (sideA + sideB <= sideC || sideA + sideC <= sideB || sideB + sideC <= sideA)
            {
                throw new ArgumentException("Треугольник с такими длинами сторон не существует: сумма любых двух сторон должна быть больше третьей.");
            }

            double xC = (sideB * sideB + sideC * sideC - sideA * sideA) / (2.0 * sideC);
            double ySquared = sideB * sideB - xC * xC;

            if (ySquared <= 0.0)
            {
                throw new ArgumentException("Не удалось построить невырожденный треугольник по заданным сторонам.");
            }

            double yC = Math.Sqrt(ySquared);
            return new Point2D[]
            {
                new Point2D(0, 0),
                new Point2D(sideC, 0),
                new Point2D(xC, yC)
            };
        }

        protected static void ValidateSideLength(double length, string name)
        {
            if (double.IsNaN(length) || double.IsInfinity(length) || length <= MinSideLength)
            {
                throw new ArgumentOutOfRangeException(name,
                    "Длина каждой стороны должна быть больше " + MinSideLength.ToString("F2") + ".");
            }
        }

        protected static Point2D ValidateFigurePoint(Point2D point, string name)
        {
            if (point == null) throw new ArgumentNullException(name, "Точка не задана.");
            Point2D.ValidateCoordinate(point.X, name + ".X");
            Point2D.ValidateCoordinate(point.Y, name + ".Y");
            return new Point2D(point.X, point.Y);
        }

        protected virtual void SetBaseVertices(Point2D a, Point2D b, Point2D c)
        {
            Point2D checkedA = ValidateFigurePoint(a, "A");
            Point2D checkedB = ValidateFigurePoint(b, "B");
            Point2D checkedC = ValidateFigurePoint(c, "C");

            ValidateSideLength(Point2D.Distance(checkedB, checkedC), "BC");
            ValidateSideLength(Point2D.Distance(checkedA, checkedC), "AC");
            ValidateSideLength(Point2D.Distance(checkedA, checkedB), "AB");

            double twiceArea = Math.Abs(Point2D.Cross(checkedA, checkedB, checkedC));
            if (twiceArea <= 1e-12)
            {
                throw new ArgumentException("Треугольник не существует: три вершины лежат на одной прямой.");
            }

            // Поля меняются только после полной проверки всех новых значений.
            _a = checkedA;
            _b = checkedB;
            _c = checkedC;
        }

        // Возвращает вершины в порядке обхода границы фигуры
        protected virtual Point2D[] GetVerticesInternal()
        {
            return new Point2D[] { _a, _b, _c };
        }

        // Устанавливает новые вершины. В производном классе метод переопределяется
        protected virtual void SetVerticesInternal(Point2D[] vertices)
        {
            if (vertices == null || vertices.Length != 3)
                throw new ArgumentException("Для треугольника необходимо задать ровно три вершины.");

            SetBaseVertices(vertices[0], vertices[1], vertices[2]);
        }

        public Point2D GetVertexAt(int index)
        {
            Point2D[] vertices = GetVerticesInternal();
            if (index < 0 || index >= vertices.Length)
                throw new ArgumentOutOfRangeException("index", "Неверный номер вершины.");
            return vertices[index];
        }

        public virtual string GetVertexLabel(int index)
        {
            string[] labels = { "A", "B", "C" };
            if (index < 0 || index >= labels.Length)
                throw new ArgumentOutOfRangeException("index", "Неверный номер вершины.");
            return labels[index];
        }

        public void Move(double dx, double dy)
        {
            Point2D.ValidateFinite(dx, "dx");
            Point2D.ValidateFinite(dy, "dy");

            Point2D[] oldVertices = GetVerticesInternal();
            Point2D[] newVertices = new Point2D[oldVertices.Length];
            for (int i = 0; i < oldVertices.Length; i++)
                newVertices[i] = new Point2D(oldVertices[i].X + dx, oldVertices[i].Y + dy);

            SetVerticesInternal(newVertices);
        }

        public void Resize(double factor, Point2D pivot)
        {
            Point2D.ValidateFinite(factor, "k");
            if (factor <= 0.0)
                throw new ArgumentOutOfRangeException("factor", "Коэффициент масштабирования должен быть больше нуля.");
            if (pivot == null)
                throw new ArgumentNullException("pivot");

            Point2D[] oldVertices = GetVerticesInternal();
            Point2D[] newVertices = new Point2D[oldVertices.Length];

            for (int i = 0; i < oldVertices.Length; i++)
            {
                double x = pivot.X + factor * (oldVertices[i].X - pivot.X);
                double y = pivot.Y + factor * (oldVertices[i].Y - pivot.Y);
                newVertices[i] = new Point2D(x, y);
            }

            SetVerticesInternal(newVertices);
        }

        public void Rotate(double angleDegrees, Point2D pivot)
        {
            Point2D.ValidateFinite(angleDegrees, "angleDegrees");
            if (pivot == null)
                throw new ArgumentNullException("pivot");

            double radians = angleDegrees * Math.PI / 180.0;
            double cos = Math.Cos(radians);
            double sin = Math.Sin(radians);

            Point2D[] oldVertices = GetVerticesInternal();
            Point2D[] newVertices = new Point2D[oldVertices.Length];

            for (int i = 0; i < oldVertices.Length; i++)
            {
                double dx = oldVertices[i].X - pivot.X;
                double dy = oldVertices[i].Y - pivot.Y;
                double x = pivot.X + dx * cos - dy * sin;
                double y = pivot.Y + dx * sin + dy * cos;
                newVertices[i] = new Point2D(x, y);
            }

            SetVerticesInternal(newVertices);
        }

        
        // Для треугольника используются три векторных произведения.
        public bool ContainsPoint(double x, double y) // Проверка принадлежности точки выпуклому многоугольнику.
        {
            Point2D p = ValidateFigurePoint(new Point2D(x, y), "P");
            Point2D[] vertices = GetVerticesInternal();
            bool hasPositive = false;
            bool hasNegative = false;

            for (int i = 0; i < vertices.Length; i++)
            {
                Point2D start = vertices[i];
                Point2D end = vertices[(i + 1) % vertices.Length];
                double value = Point2D.Cross(start, end, p);

                if (value > Epsilon) hasPositive = true;
                if (value < -Epsilon) hasNegative = true;
            }

            // Если знаки смешанные, точка снаружи. Нулевое значение означает границу.
            return !(hasPositive && hasNegative);
        }

        public virtual string GetTypeBySides()
        {
            double a = Point2D.Distance(_b, _c);
            double b = Point2D.Distance(_a, _c);
            double c = Point2D.Distance(_a, _b);

            bool ab = NearlyEqual(a, b);
            bool ac = NearlyEqual(a, c);
            bool bc = NearlyEqual(b, c);

            if (ab && ac) return "Равносторонний";
            if (ab || ac || bc) return "Равнобедренный";
            return "Разносторонний";
        }

        public virtual string GetTypeByAngles()
        {
            double a = Point2D.Distance(_b, _c);
            double b = Point2D.Distance(_a, _c);
            double c = Point2D.Distance(_a, _b);

            double[] sides = { a, b, c };
            Array.Sort(sides);

            double left = sides[0] * sides[0] + sides[1] * sides[1];
            double right = sides[2] * sides[2];
            double tolerance = Epsilon * Math.Max(1.0, right);

            if (Math.Abs(left - right) <= tolerance) return "Прямоугольный";
            if (left > right) return "Остроугольный";
            return "Тупоугольный";
        }

        public virtual string GetState()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Координаты вершин:");
            sb.AppendLine("  A = " + A);
            sb.AppendLine("  B = " + B);
            sb.AppendLine("  C = " + C);
            sb.AppendLine("Тип по сторонам: " + GetTypeBySides());
            sb.AppendLine("Тип по углам: " + GetTypeByAngles());
            return sb.ToString();
        }

        protected static bool NearlyEqual(double first, double second)
        {
            return Math.Abs(first - second) <= Epsilon * Math.Max(1.0, Math.Max(Math.Abs(first), Math.Abs(second)));
        }

    }

}
