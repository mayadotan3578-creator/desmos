using System;

namespace desmos.Components.Pages
{
    public class Parbulat
    {
        private double a;
        private double b;
        private double c;

        public Parbulat(double a, double b, double c)
        {
            this.a = a;
            this.b = b;
            this.c = c;
        }

        public double GetA() => a;
        public double GetB() => b;
        public double GetC() => c;

        public void SetA(double a) => this.a = a;
        public void SetB(double b) => this.b = b;
        public void SetC(double c) => this.c = c;

        public double GetY(double x)
        {
            return a * x * x + b * x + c;
        }

        public Point Yintercept()
        {
            return new Point(0, c);
        }

        public Point[] Xintercept()
        {
            double delta = b * b - 4 * a * c;

            if (delta < 0)
                return null;

            if (delta == 0)
            {
                return new Point[]
                {
                    new Point(-b/(2*a),0)
                };
            }

            double x1 =
                (-b + Math.Sqrt(delta)) / (2 * a);

            double x2 =
                (-b - Math.Sqrt(delta)) / (2 * a);

            return new Point[]
            {
                new Point(x1,0),
                new Point(x2,0)
            };
        }

        public bool IsOnParabula(Point p)
        {
            return Math.Abs(
                GetY(p.Getx()) - p.Gety()
            ) < 0.0001;
        }

        public Point Extreme()
        {
            double x = -b / (2 * a);

            return new Point(x, GetY(x));
        }

        public Line Tangent(double x)
        {
            double m = 2 * a * x + b;

            double y = GetY(x);

            double intercept = y - m * x;

            return new Line(m, intercept);
        }

        public Point[] InterceptLine(Line line)
        {
            Parbulat p =
                new Parbulat(
                    a,
                    b - line.Getm(),
                    c - line.Getb());

            Point[] arr = p.Xintercept();

            if (arr == null)
                return null;

            for (int i = 0; i < arr.Length; i++)
            {
                arr[i].Sety(GetY(arr[i].Getx()));
            }

            return arr;
        }

        public Point[] InterceptParabola(Parbulat p)
        {
            Parbulat temp =
                new Parbulat(
                    a - p.a,
                    b - p.b,
                    c - p.c);

            Point[] arr = temp.Xintercept();

            if (arr == null)
                return null;

            for (int i = 0; i < arr.Length; i++)
            {
                arr[i].Sety(GetY(arr[i].Getx()));
            }

            return arr;
        }

        public Point[] Getpoints()
        {
            Point[] Points = new Point[3000];

            double x = -10;

            for (int i = 0; i < Points.Length; i++)
            {
                double y = this.GetY(x);
                Points[i] = new Point(x, y);
                x = x + 0.02;
            }
            return Points;
        }

        public override string ToString()
        {
            return $"y = {a}x² + {b}x + {c}";
        }
    }
}
