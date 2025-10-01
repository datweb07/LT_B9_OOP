namespace LT_B9_OOP
{
    public class Cluster
    {
        public List<Point> Points { get; set; }

        public Cluster()
        {
            Points = new List<Point>();
        }

        public Cluster(Point point)
        {
            Points = new List<Point>();
            Points.Add(point);
        }

        public Cluster(List<Point> points)
        {
            if (points == null)
            {
                throw new ArgumentNullException("Danh sách các Point không thể null");
            }

            Points = new List<Point>();
            for (int i = 0; i < points.Count; i++)
            {
                if (points[i] != null)
                {
                    Points.Add(points[i]);
                }
            }
        }

        public static double Distance(Cluster c1, Cluster c2)
        {
            if (c1 == null || c2 == null || (c1.Points.Count == 0) || (c2.Points.Count == 0))
            {
                return double.PositiveInfinity;
            }

            double minDistance = double.PositiveInfinity;

            for (int i = 0; i < c1.Points.Count; i++)
            {
                Point p1 = c1.Points[i];
                for (int j = 0; j < c2.Points.Count; j++)
                {
                    Point p2 = c2.Points[j];

                    // kiểm tra nếu hai điểm trùng nhau (cùng cụm hoặc khác cụm)
                    if (p1.Equals(p2))
                    {
                        minDistance = 0;
                        break;
                    }

                    double temp = p1.Distance(p2);
                    if (temp < minDistance)
                    {
                        minDistance = temp;
                    }

                    if (minDistance == 0)
                    {
                        break;
                    }
                }
            }
            return minDistance;
        }

        public static Cluster operator +(Cluster c1, Cluster c2)
        {
            if (c1 == null || c2 == null)
            {
                throw new ArgumentNullException("Clusters không thể null");
            }

            Cluster cluster = new Cluster();
            cluster.Points.AddRange(c1.Points);
            cluster.Points.AddRange(c2.Points);
            return cluster;
        }

        public override string ToString()
        {
            List<string> pointStrings = new List<string>();

            foreach (Point point in Points)
            {
                pointStrings.Add($"{point}");
            }

            return $"{{{string.Join(", ", pointStrings)}}}";
        }
    }
}