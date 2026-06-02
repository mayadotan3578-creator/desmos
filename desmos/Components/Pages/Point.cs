using System;

namespace desmos.Components.Pages
{
    public class Point
    {
        private double x;
        private double y;

        public Point(double x, double y)
        {
            this.x = x;
            this.y = y;
        }

        public Point() : this(0, 0)
        {
        }

        public Point(Point p) : this(p.x, p.y)
        {
        }

        public void Setx(double x)
        {
            this.x = x;
        }

        public double Getx()
        {
            return this.x;
        }

        public void Sety(double y)
        {
            this.y = y;
        }

        public double Gety()
        {
            return this.y;
        }

        public double Distance(Point p)
        {
            double dx = this.x - p.x;
            double dy = this.y - p.y;

            return Math.Sqrt(dx * dx + dy * dy);
        }

        public Point Middel(Point p)
        {
            return new Point(
                (this.x + p.x) / 2,
                (this.y + p.y) / 2
            );
        }

        public override string ToString()
        {
            return $"({x},{y})";
        }
    }
}
