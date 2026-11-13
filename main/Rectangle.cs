using System;
using System.Globalization;
using System.Linq;
using System.Text;

namespace GeometryLab
{
    public class Rectangle : Triangle
    {
        public Point2D F { get { return A; } set { SetRectangleVertices(value, G, H); } }
        public Point2D G { get { return B; } set { SetRectangleVertices(F, value, H); } }
        public Point2D H { get { return C; } set { SetRectangleVertices(F, G, value); } }

        // функция установки координат вершин
        private void SetRectangleVertices(Point2D f, Point2D g, Point2D h)
        {
            Point2D checkedF = ValidateFigurePoint(f, "F");
            Point2D checkedG = ValidateFigurePoint(g, "G");
            Point2D checkedH = ValidateFigurePoint(h, "H");
            Point2D fourth = new Point2D(checkedG.X + checkedH.X - checkedF.X,
                                         checkedG.Y + checkedH.Y - checkedF.Y);
            ValidateRectangle(checkedF, checkedG, checkedH, fourth);
            SetBaseVertices(checkedF, checkedG, checkedH);
        }
        // четвертая вершина
        public Point2D I
        {
            get
            {
                return new Point2D(G.X + H.X - F.X, G.Y + H.Y - F.Y);
            }
        }

        public override Point2D Center
        {
            get
            {
                Point2D fourth = I;
                return new Point2D((F.X + fourth.X) / 2.0, (F.Y + fourth.Y) / 2.0);
            }
        }

        public Rectangle() : this(new Point2D(), new Point2D(4, 0), new Point2D(0, 3))
        {
        }

        // Создание прямоугольника по трем вершинам F, G, H.
        // F — общая вершина двух соседних сторон FG и FH.
        public Rectangle(Point2D f, Point2D g, Point2D h) : base(f, g, h)
        {
            ValidateRectangle(F, G, H, I);
        }

        public Rectangle(double xF, double yF, double xG, double yG, double xH, double yH)
            : this(new Point2D(xF, yF), new Point2D(xG, yG), new Point2D(xH, yH))
        {
        }

        // Создание прямоугольника по вершине F и длинам его сторон.
        // Сторона FG направлена вдоль положительной оси X,
        // сторона FH — вдоль положительной оси Y.
        public Rectangle(double xF, double yF, double width, double height)
            : this(CreateAxisAlignedVertices(xF, yF, width, height))
        {
        }

        private Rectangle(Point2D[] vertices)
            : this(vertices[0], vertices[1], vertices[2])
        {
        }

        private static Point2D[] CreateAxisAlignedVertices(double xF, double yF, double width, double height)
        {
            Point2D.ValidateFinite(width, "width");
            Point2D.ValidateFinite(height, "height");
            ValidateSideLength(width, "Ширина");
            ValidateSideLength(height, "Высота");

            return new Point2D[]
            {
                new Point2D(xF, yF),
                new Point2D(xF + width, yF),
                new Point2D(xF, yF + height)
            };
        }

        protected override Point2D[] GetVerticesInternal()
        {
            return new Point2D[] { F, G, I, H };
        }

        protected override void SetVerticesInternal(Point2D[] vertices)
        {
            if (vertices == null || vertices.Length != 4)
                throw new ArgumentException("Для прямоугольника необходимо задать четыре вершины.");

            ValidateRectangle(vertices[0], vertices[1], vertices[3], vertices[2]);
            SetBaseVertices(vertices[0], vertices[1], vertices[3]);
        }

        protected override void SetBaseVertices(Point2D f, Point2D g, Point2D h)
        {
            Point2D checkedF = ValidateFigurePoint(f, "F");
            Point2D checkedG = ValidateFigurePoint(g, "G");
            Point2D checkedH = ValidateFigurePoint(h, "H");
            Point2D fourth = new Point2D(checkedG.X + checkedH.X - checkedF.X,
                                         checkedG.Y + checkedH.Y - checkedF.Y);
            ValidateRectangle(checkedF, checkedG, checkedH, fourth);
            base.SetBaseVertices(checkedF, checkedG, checkedH);
        }

        private static void ValidateRectangle(Point2D f, Point2D g, Point2D h, Point2D i)
        {
            Point2D checkedF = ValidateFigurePoint(f, "F");
            Point2D checkedG = ValidateFigurePoint(g, "G");
            Point2D checkedH = ValidateFigurePoint(h, "H");
            Point2D checkedI = ValidateFigurePoint(i, "I");

            double width = Point2D.Distance(checkedF, checkedG);
            double height = Point2D.Distance(checkedF, checkedH);
            ValidateSideLength(width, "FG");
            ValidateSideLength(height, "FH");

            double ux = checkedG.X - checkedF.X;
            double uy = checkedG.Y - checkedF.Y;
            double vx = checkedH.X - checkedF.X;
            double vy = checkedH.Y - checkedF.Y;
            double dot = ux * vx + uy * vy;
            double tolerance = 1e-8 * Math.Max(1.0, width * height);

            if (Math.Abs(dot) > tolerance)
                throw new ArgumentException("Прямоугольник не существует: стороны FG и FH должны быть перпендикулярны (угол F равен 90 градусам).");

            double expectedX = checkedG.X + checkedH.X - checkedF.X;
            double expectedY = checkedG.Y + checkedH.Y - checkedF.Y;
            if (Math.Abs(expectedX - checkedI.X) > 1e-7 || Math.Abs(expectedY - checkedI.Y) > 1e-7)
                throw new ArgumentException("Четвертая вершина I не соответствует заданным трем вершинам.");
        }

        public override string GetVertexLabel(int index)
        {
            string[] labels = { "F", "G", "H", "I" };
            if (index < 0 || index >= labels.Length)
                throw new ArgumentOutOfRangeException("index", "Неверный номер вершины.");
            return labels[index];
        }

        public override string GetTypeBySides()
        {
            throw new NotSupportedException("Определение типа треугольника неприменимо к прямоугольнику.");
        }

        public override string GetTypeByAngles()
        {
            throw new NotSupportedException("Определение типа треугольника неприменимо к прямоугольнику.");
        }

        public override string GetState()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Координаты вершин:");
            sb.AppendLine("  F = " + F);
            sb.AppendLine("  G = " + G);
            sb.AppendLine("  H = " + H);
            sb.AppendLine("  I = " + I);
            return sb.ToString();
        }
    }


}
