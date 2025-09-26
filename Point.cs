namespace LT_B9_OOP
{
    public class Point
    {
        public double X { get; set; }
        public double Y { get; set; }

        public Point(double x, double y)
        {
            X = x;
            Y = y;
        }

        public override string ToString()
        {
            return $"({X}, {Y})";
        }

        public double Distance(Point other)
        {
            if (other == null)
            {
                return double.PositiveInfinity; // vô cực dương
            }

            if (this.X == other.X || this.Y == other.Y) return 0;
            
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
    }
}