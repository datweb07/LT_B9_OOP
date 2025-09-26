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
            Points = new List<Point>();
            for(int i = 0; i < points.Count; i++)
            {
                Points.Add(points[i]);
            }
        }

        public static double Distance(Cluster c1, Cluster c2)
        {
            if (c1 == null || c2 == null || (c1.Points.Count == 0) || (c2.Points.Count == 0))
            {
                return double.PositiveInfinity;
            }

            double minDistance = double.PositiveInfinity;
            //foreach (Point p1 in c1.Points)
            //{
            //    foreach (Point p2 in c2.Points)
            //    {
            //        double temp = p1.Distance(p2);
            //        if (temp < minDistance)
            //        {
            //            minDistance = temp;
            //        }
            //    }
            //}

            for (int i = 0; i < c1.Points.Count; i ++)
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
            List<Point> mergePoint = new List<Point>();
            mergePoint.AddRange(c1.Points);
            mergePoint.AddRange(c2.Points);
            return new Cluster(mergePoint);

            //for (int i = 0; i < c1.Points.Count;i++)
            //{
            //    bool duplicate = false;
            //    for (int j = 0; j < mergePoint.Count; j++)
            //    {
            //        if (c1.Points[i].Equals(mergePoint[j]))
            //        {
            //            duplicate = true; 
            //            break;
            //        }
            //    }
            //    if (!duplicate)
            //    {
            //        mergePoint.Add(c1.Points[i]);
            //    }
            //}

            //for (int i = 0;i < c2.Points.Count; i++)
            //{
            //    bool duplicate = false;
            //    for (int j = 0; j < mergePoint.Count; j++)
            //    {
            //        if (c2.Points[i].Equals(mergePoint[j]))
            //        {
            //            duplicate = false;
            //            break;
            //        }
            //    }

            //    if (!duplicate)
            //    {
            //        mergePoint.Add(c2.Points[i]);
            //    }
            //}
            //return new Cluster(mergePoint);
        }

        public override string ToString()
        {
            List<string> pointStrings = new List<string>();
            char label = 'A';

            foreach (Point point in Points)
            {
                pointStrings.Add($"{label}{point}");
                label++;
            }

            return $"{{{string.Join(", ", pointStrings)}}}";
        }
    }
}