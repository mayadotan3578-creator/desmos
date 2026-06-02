using System;

namespace desmos.Components.Pages
{
    public class Line
    {
        private double m;
        private double b;

        public Line(double m, double b)
        {
            this.m = m;
            this.b = b;
        }

        public Line() : this(1, 0)
        {
        }

        public Line(Point p, double m)
        {
            this.m = m;
            this.b = p.Gety() - m * p.Getx();
        }

        public Line(Point p1, Point p2)
        {
            this.m = (p2.Gety() - p1.Gety()) /
                     (p2.Getx() - p1.Getx());

            this.b = p1.Gety() - this.m * p1.Getx();
        }

        public double Getm()
        {
            return m;
        }

        public double Getb()
        {
            return b;
        }

        public void Setm(double m)
        {
            this.m = m;
        }

        public void Setb(double b)
        {
            this.b = b;
        }

        public Point Yintercept()
        {
            return new Point(0, b);
        }

        public Point Xintercept()
        {
            if (m == 0)
                return null;

            return new Point(-b / m, 0);
        }

        public double GetY(double x)
        {
            return m * x + b;
        }

        public bool IsOnLine(Point p)
        {
            return Math.Abs(GetY(p.Getx()) - p.Gety()) < 0.0001;
        }

        public int LineStatus(Line line)
        {
            if (m == line.m && b == line.b)
                return -1;

            if (m == line.m)
                return 0;

            return 1;
        }

        public Point LineIntercept(Line line)
        {
            if (LineStatus(line) != 1)
                return null;

            double x = (line.b - this.b) /
                       (this.m - line.m);

            double y = GetY(x);

            return new Point(x, y);
        }

        public Line Perpendicular(Point p)
        {
            double newM = -1 / this.m;

            return new Line(p, newM);
        }

        public override string ToString()
        {
            return $"y = {m}x + {b}";
        }
    }
}

