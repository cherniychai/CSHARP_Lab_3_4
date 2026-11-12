using System;
using System.Globalization;

namespace Lab4
{
    // Константы ограничений (перенесены из C++ версии для единообразия)
    public static class Constraints
    {
        public const double MinCoord = -200.0;
        public const double MaxCoord = 200.0;
        public const double MinSide = 0.01;
        public const double MaxSide = 565.68; // ~400 * sqrt(2)
        public const double Eps = 1e-9;       // Для сравнения чисел
        public const double TypeEps = 1e-6;   // Для определения типов углов/сторон
        public const double BorderEps = 1e-7; // Для проверки границы точки
    }

    // Базовый класс фигуры (Треугольник)
    public class Triangle
    {
        protected double x1, y1; // Вершина A
        protected double x2, y2; // Вершина B
        protected double x3, y3; // Вершина C

        // Конструкторы
        public Triangle() : this(0, 0, 3, 0, 0, 4) { }

        public Triangle(double a, double b, double c)
            : this(0, 0, c, 0, CalcCx(a, b, c), CalcCy(a, b, c)) { }

        public Triangle(double ax, double ay, double bx, double by, double cx, double cy)
        {
            SetVertices(ax, ay, bx, by, cx, cy);
        }

        // Свойства вершин с валидацией при изменении
        public double X1 { get => x1; set => SetVertex(0, value, "X1"); }
        public double Y1 { get => y1; set => SetVertex(1, value, "Y1"); }
        public double X2 { get => x2; set => SetVertex(2, value, "X2"); }
        public double Y2 { get => y2; set => SetVertex(3, value, "Y2"); }
        public double X3 { get => x3; set => SetVertex(4, value, "X3"); }
        public double Y3 { get => y3; set => SetVertex(5, value, "Y3"); }

        private void SetVertex(int index, double val, string name)
        {
            CheckCoord(val, name);
            double[] xs = { x1, x2, x3 };
            double[] ys = { y1, y2, y3 };

            if (index == 0) xs[0] = val;
            else if (index == 1) ys[0] = val;
            else if (index == 2) xs[1] = val;
            else if (index == 3) ys[1] = val;
            else if (index == 4) xs[2] = val; else if (index == 5) ys[2] = val;

            ValidateShape(xs, ys);

            if (index == 0) x1 = val;
            else if (index == 1) y1 = val;
            else if (index == 2) x2 = val;
            else if (index == 3) y2 = val;
            else if (index == 4) x3 = val; else if (index == 5) y3 = val;
        }

        protected void SetVertices(double ax, double ay, double bx, double by, double cx, double cy)
        {
            double[] xs = { ax, bx, cx };
            double[] ys = { ay, by, cy };
            CheckCoords(xs, ys);
            ValidateShape(xs, ys);
            x1 = ax; y1 = ay; x2 = bx; y2 = by; x3 = cx; y3 = cy;
        }

        // Геометрические свойства
        public double SideA => Distance(x2, y2, x3, y3); // BC
        public double SideB => Distance(x3, y3, x1, y1); // AC
        public double SideC => Distance(x1, y1, x2, y2); // AB

        public virtual double CentroidX => (x1 + x2 + x3) / 3.0;
        public virtual double CentroidY => (y1 + y2 + y3) / 3.0;

        public string AngleType
        {
            get
            {
                double a = SideA, b = SideB, c = SideC;
                double largest = Math.Max(a, Math.Max(b, c));
                double p, q;
                if (largest == a) { p = b; q = c; }
                else if (largest == b) { p = a; q = c; }
                else { p = a; q = b; }

                double lhs = largest * largest;
                double rhs = p * p + q * q;
                double diff = lhs - rhs;

                if (Math.Abs(diff) <= Constraints.TypeEps * Math.Max(lhs, rhs)) return "Прямоугольный";
                return diff > 0 ? "Тупоугольный" : "Остроугольный";
            }
        }

        public string SideType
        {
            get
            {
                bool ab = Equal(SideA, SideB);
                bool bc = Equal(SideB, SideC);
                bool ac = Equal(SideA, SideC);
                if (ab && bc) return "Равносторонний";
                if (ab || bc || ac) return "Равнобедренный";
                return "Разносторонний";
            }
        }

        // Трансформации
        public virtual void Move(double dx, double dy)
        {
            ApplyTransform(new double[] { x1 + dx, x2 + dx, x3 + dx },
                           new double[] { y1 + dy, y2 + dy, y3 + dy });
        }

        public virtual void RotateAroundPoint(double xD, double yD, double angleDeg)
        {
            CheckCoord(xD, "xD"); CheckCoord(yD, "yD");
            double theta = angleDeg * Math.PI / 180.0;
            double cos = Math.Cos(theta), sin = Math.Sin(theta);

            double[] nx = new double[3], ny = new double[3];
            double[] ox = { x1, x2, x3 }, oy = { y1, y2, y3 };

            for (int i = 0; i < 3; i++)
            {
                double rx = ox[i] - xD;
                double ry = oy[i] - yD;
                nx[i] = xD + rx * cos - ry * sin;
                ny[i] = yD + rx * sin + ry * cos;
            }
            ApplyTransform(nx, ny);
        }

        public virtual void RotateAroundVertex(int vertex, double angleDeg)
        {
            CheckVertexIndex(vertex);
            double[] xs = { x1, x2, x3 }, ys = { y1, y2, y3 };
            RotateAroundPoint(xs[vertex - 1], ys[vertex - 1], angleDeg);
        }

        public virtual void RotateAroundCentroid(double angleDeg)
        {
            RotateAroundPoint(CentroidX, CentroidY, angleDeg);
        }

        public virtual void ScaleAroundPoint(double xE, double yE, double k)
        {
            CheckCoord(xE, "xE"); CheckCoord(yE, "yE");
            CheckScaleFactor(k);

            double[] nx = { xE + (x1 - xE) * k, xE + (x2 - xE) * k, xE + (x3 - xE) * k };
            double[] ny = { yE + (y1 - yE) * k, yE + (y2 - yE) * k, yE + (y3 - yE) * k };
            ApplyTransform(nx, ny);
        }

        public virtual void ScaleAroundVertex(int vertex, double k)
        {
            CheckVertexIndex(vertex);
            double[] xs = { x1, x2, x3 }, ys = { y1, y2, y3 };
            ScaleAroundPoint(xs[vertex - 1], ys[vertex - 1], k);
        }

        public virtual void ScaleAroundCentroid(double k)
        {
            ScaleAroundPoint(CentroidX, CentroidY, k);
        }

        // Проверка принадлежности точки
        public virtual bool Contains(double xP, double yP)
        {
            CheckCoord(xP, "xP"); CheckCoord(yP, "yP");
            double z1 = Cross(x1, y1, x2, y2, xP, yP);
            double z2 = Cross(x2, y2, x3, y3, xP, yP);
            double z3 = Cross(x3, y3, x1, y1, xP, yP);

            bool hasPos = z1 > Constraints.BorderEps || z2 > Constraints.BorderEps || z3 > Constraints.BorderEps;
            bool hasNeg = z1 < -Constraints.BorderEps || z2 < -Constraints.BorderEps || z3 < -Constraints.BorderEps;
            return !(hasPos && hasNeg);
        }

        public virtual string GetState()
        {
            return $"Вершины: A({F(x1)};{F(y1)}) B({F(x2)};{F(y2)}) C({F(x3)};{F(y3)})\n" +
                   $"Стороны: a={F(SideA)}, b={F(SideB)}, c={F(SideC)}\n" +
                   $"Центроид: ({F(CentroidX)}; {F(CentroidY)})\n" +
                   $"Тип: {AngleType}, {SideType}";
        }

        virtual public string VerticesLine() => $"A({F(x1)};{F(y1)}) B({F(x2)};{F(y2)}) C({F(x3)};{F(y3)})";

        // Вспомогательные методы
        virtual protected void ApplyTransform(double[] nx, double[] ny)
        {
            try
            {
                CheckCoords(nx, ny);
                ValidateShape(nx, ny);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Преобразование невозможно: " + ex.Message, ex);
            }
            x1 = nx[0]; y1 = ny[0]; x2 = nx[1]; y2 = ny[1]; x3 = nx[2]; y3 = ny[2];
        }

        protected static void ValidateShape(double[] xs, double[] ys)
        {
            double a = Distance(xs[1], ys[1], xs[2], ys[2]);
            double b = Distance(xs[2], ys[2], xs[0], ys[0]);
            double c = Distance(xs[0], ys[0], xs[1], ys[1]);
            CheckSides(a, b, c);
        }

        protected static void CheckSides(double a, double b, double c)
        {
            CheckLength(a, "a"); CheckLength(b, "b"); CheckLength(c, "c");
            if (a + b <= c + Constraints.Eps || a + c <= b + Constraints.Eps || b + c <= a + Constraints.Eps)
                throw new ArgumentException("Нарушено неравенство треугольника.");
        }

        protected static void CheckLength(double len, string name)
        {
            if (len < Constraints.MinSide - Constraints.Eps)
                throw new ArgumentOutOfRangeException(name, $"Слишком короткая сторона: {len}");
            if (len > Constraints.MaxSide + Constraints.Eps)
                throw new ArgumentOutOfRangeException(name, $"Слишком длинная сторона: {len}");
        }

        protected static void CheckCoord(double v, string name)
        {
            if (double.IsNaN(v) || double.IsInfinity(v))
                throw new ArgumentException($"{name} не является числом.");
            if (v < Constraints.MinCoord - Constraints.Eps || v > Constraints.MaxCoord + Constraints.Eps)
                throw new ArgumentOutOfRangeException(name, $"Координата {v} вне диапазона [{Constraints.MinCoord}; {Constraints.MaxCoord}]");
        }

        protected static void CheckCoords(double[] xs, double[] ys)
        {
            CheckCoord(xs[0], "x1"); CheckCoord(ys[0], "y1");
            CheckCoord(xs[1], "x2"); CheckCoord(ys[1], "y2");
            CheckCoord(xs[2], "x3"); CheckCoord(ys[2], "y3");
        }

        protected virtual void CheckScaleFactor(double k)
        {
            if (k <= 0) throw new ArgumentOutOfRangeException("k", "Коэффициент должен быть > 0");
        }

        protected static void CheckVertexIndex(int v)
        {
            if (v < 1 || v > 3) throw new ArgumentOutOfRangeException("vertex", "Номер вершины 1..3");
        }

        protected static double Distance(double x1, double y1, double x2, double y2)
            => Math.Sqrt((x2 - x1) * (x2 - x1) + (y2 - y1) * (y2 - y1));

        protected static double Cross(double xa, double ya, double xb, double yb, double xp, double yp)
            => (xb - xa) * (yp - ya) - (yb - ya) * (xp - xa);

        protected static bool Equal(double u, double v)
            => Math.Abs(u - v) <= Constraints.TypeEps * Math.Max(Math.Max(u, v), 1.0);

        protected static string F(double v) => v.ToString("F2", CultureInfo.InvariantCulture);

        private static double CalcCx(double a, double b, double c)
        {
            CheckSides(a, b, c);
            return (b * b + c * c - a * a) / (2.0 * c);
        }

        private static double CalcCy(double a, double b, double c)
        {
            double x = CalcCx(a, b, c);
            double y2 = b * b - x * x;
            return y2 < 0 ? 0 : Math.Sqrt(y2);
        }
    }

    // Класс Прямоугольник (наследник Треугольника)
    public class Rectangle : Triangle
    {

        public Rectangle() : this(0, 0, 3, 2) { }

        public Rectangle(double xF, double yF, double d, double e)
            : base(xF, yF, xF + d, yF, xF + d, yF + e)
        {
            CheckSideValue(d, "d"); CheckSideValue(e, "e");
            ValidateRectState();
        }

        public Rectangle(double xF, double yF, double xG, double yG, double xH, double yH)
            : base(xF, yF, xG, yG, xH, yH)
        {
            CheckRightAngle(xF, yF, xG, yG, xH, yH);
            ValidateRectState();
        }

        // Четвертая вершина I вычисляется динамически
        public double X4 => x1 + x3 - x2;
        public double Y4 => y1 + y3 - y2;
        public double SideD => SideC; // FG
        public double SideE => SideA; // GH

        public override double CentroidX => (x1 + x2 + x3 + X4) / 4.0;
        public override double CentroidY => (y1 + y2 + y3 + Y4) / 4.0;

        // Переопределяем проверку масштаба: только k > 0
        protected override void CheckScaleFactor(double k)
        {
            if (k <= 0) throw new ArgumentOutOfRangeException("k", "Коэффициент должен быть строго больше 0");
        }

        public override void RotateAroundVertex(int vertex, double angleDeg)
        {
            if (vertex < 1 || vertex > 4) throw new ArgumentOutOfRangeException("vertex", "Номер вершины 1..4");
            if (vertex == 4)
            {
                RotateAroundPoint(X4, Y4, angleDeg);
                return;
            }
            base.RotateAroundVertex(vertex, angleDeg);
        }

        public override void ScaleAroundVertex(int vertex, double k)
        {
            if (vertex < 1 || vertex > 4) throw new ArgumentOutOfRangeException("vertex", "Номер вершины 1..4");
            if (vertex == 4)
            {
                ScaleAroundPoint(X4, Y4, k);
                return;
            }
            base.ScaleAroundVertex(vertex, k);
        }

        protected override void ApplyTransform(double[] nx, double[] ny)
        {
            // Базовая проверка треугольника
            try { CheckCoords(nx, ny); ValidateShape(nx, ny); }
            catch (Exception ex) { throw new InvalidOperationException("Ошибка преобразования: " + ex.Message, ex); }

            // Проверка 4й вершины
            double x4New = nx[0] + nx[2] - nx[1];
            double y4New = ny[0] + ny[2] - ny[1];
            try { CheckCoord(x4New, "x4"); CheckCoord(y4New, "y4"); }
            catch (Exception ex) { throw new InvalidOperationException("4-я вершина выходит за границы: " + ex.Message, ex); }

            // Проверка сохранения прямого угла
            double gx1 = nx[0] - nx[1], gy1 = ny[0] - ny[1]; // F-G
            double gx2 = nx[2] - nx[1], gy2 = ny[2] - ny[1]; // H-G
            double dot = gx1 * gx2 + gy1 * gy2;
            if (Math.Abs(dot) > Constraints.TypeEps)
                throw new InvalidOperationException("Нарушен прямой угол при трансформации.");

            x1 = nx[0]; y1 = ny[0]; x2 = nx[1]; y2 = ny[1]; x3 = nx[2]; y3 = ny[2];
        }

        public override bool Contains(double xP, double yP)
        {
            CheckCoord(xP, "xP"); CheckCoord(yP, "yP");
            // Проверка 4 сторон
            double z1 = Cross(x1, y1, x2, y2, xP, yP);
            double z2 = Cross(x2, y2, x3, y3, xP, yP);
            double z3 = Cross(x3, y3, X4, Y4, xP, yP);
            double z4 = Cross(X4, Y4, x1, y1, xP, yP);

            bool hasPos = z1 > Constraints.BorderEps || z2 > Constraints.BorderEps || z3 > Constraints.BorderEps || z4 > Constraints.BorderEps;
            bool hasNeg = z1 < -Constraints.BorderEps || z2 < -Constraints.BorderEps || z3 < -Constraints.BorderEps || z4 < -Constraints.BorderEps;
            return !(hasPos && hasNeg);
        }

        public override string GetState()
        {
            return $"Вершины: F({F(x1)};{F(y1)}) G({F(x2)};{F(y2)}) H({F(x3)};{F(y3)}) I({F(X4)};{F(Y4)})\n" +
                   $"Стороны: d={F(SideD)}, e={F(SideE)}\nЦентроид: ({F(CentroidX)}; {F(CentroidY)})";
        }

        public override string VerticesLine()
            => $"F({F(x1)};{F(y1)}) G({F(x2)};{F(y2)}) H({F(x3)};{F(y3)}) I({F(X4)};{F(Y4)})";

        private void ValidateRectState()
        {
            CheckCoord(X4, "x4"); CheckCoord(Y4, "y4");
        }

        private static double CheckSideValue(double v, string name)
        {
            if (v < Constraints.MinSide || v > Constraints.MaxSide)
                throw new ArgumentOutOfRangeException(name, "Длина стороны недопустима");
            return v;
        }

        private static void CheckRightAngle(double xF, double yF, double xG, double yG, double xH, double yH)
        {
            double gx1 = xF - xG;
            double gy1 = yF - yG;
            double gx2 = xH - xG;
            double gy2 = yH - yG;

            double dLen = Math.Sqrt(gx1 * gx1 + gy1 * gy1);
            double eLen = Math.Sqrt(gx2 * gx2 + gy2 * gy2);

            if (dLen < Constraints.MinSide || eLen < Constraints.MinSide)
                throw new ArgumentException("Стороны слишком малы для построения прямоугольника.");

            double dot = gx1 * gx2 + gy1 * gy2;

            if (Math.Abs(dot) >= 1e-5)
            {
                throw new ArgumentException("Угол при вершине G не является прямым (90°).");
            }
        }
    }
}