using System;
using System.Globalization;
using System.Linq;
using System.Text;

namespace GeometryLab
{
    public sealed class Point2D
    {
        private double _x;
        private double _y;

        public double X
        {
            get { return _x; }
            set { ValidateCoordinate(value, "X"); _x = value; }
        }
        public double Y
        {
            get { return _y; }
            set { ValidateCoordinate(value, "Y"); _y = value; }
        }

        public Point2D() : this(0.0, 0.0)
        {
        }

        public Point2D(double x, double y)
        {
            if (double.IsNaN(x) || double.IsInfinity(x) ||
                double.IsNaN(y) || double.IsInfinity(y))
            {
                throw new ArgumentException("Координаты точки должны быть конечными числами.");
            }

            ValidateCoordinate(x, "X");
            ValidateCoordinate(y, "Y");
            _x = x;
            _y = y;
        }

        public static void ValidateCoordinate(double value, string name)
        {
            if (double.IsNaN(value) || double.IsInfinity(value) || value < -200.0 || value > 200.0)
                throw new ArgumentOutOfRangeException(name, "Координата должна находиться в диапазоне от -200 до 200.");
        }

        public static void ValidateFinite(double value, string name)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
                throw new ArgumentOutOfRangeException(name, "Значение должно быть конечным числом.");
        }

        public static double Distance(Point2D first, Point2D second)
        {
            double dx = second.X - first.X;
            double dy = second.Y - first.Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        public static double Cross(Point2D first, Point2D second, Point2D point)
        {
            return (second.X - first.X) * (point.Y - first.Y) -
                   (second.Y - first.Y) * (point.X - first.X);
        }

        public override string ToString()
        {
            return "(" + _x.ToString("F2") + "; " + _y.ToString("F2") + ")";
        }
    }

}
