namespace LT_B9_OOP
{
    public class Point
    {
        public string Label;
        public double X { get; set; }
        public double Y { get; set; }

        public Point(string label, double x, double y)
        {
            Label = label;
            X = x;
            Y = y;
        }

        public override string ToString()
        {
            return Label + $"({X}, {Y})";
        }

        public double Distance(Point other)
        {
            if (other == null)
            {
                return double.PositiveInfinity; // vô cực dương
            }

            if (this.X == other.X && this.Y == other.Y) // trùng nhau
            {
                return 0;
            }

            return Math.Sqrt(Math.Pow(X - other.X, 2) + Math.Pow(Y - other.Y, 2));
        }

        public override bool Equals(object? obj)
        {
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }

            Point other = (Point)obj;
            return this.X == other.X && this.Y == other.Y;
        }

        public override int GetHashCode()
        {
            return X.GetHashCode() ^ Y.GetHashCode();
        }
    }
}