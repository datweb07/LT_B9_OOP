using System.Text;

namespace LT_B9_OOP
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Clear();

            List<Point> points = new List<Point>();
            points.Add(new Point(1, 1));
            points.Add(new Point(1, 2));
            points.Add(new Point(1, 1)); // Trùng với điểm đầu tiên
            points.Add(new Point(2, 1));
            points.Add(new Point(5, 4));
            points.Add(new Point(5, 5));
            points.Add(new Point(5, 4)); // Trùng với điểm thứ 5
            points.Add(new Point(6, 4));
            points.Add(new Point(10, 8));
            points.Add(new Point(10, 9));


            Console.WriteLine("Danh sách các Point: ");
            foreach (Point p in points)
            {
                Console.WriteLine(p.ToString());
            }
            Console.WriteLine();


            // khoảng cách giữa các điểm
            Console.WriteLine($"Khoảng cách giữa điểm 1 {{{points[0].X}, {points[0].Y}}} và điểm 10 {{{points[9].X}, {points[9].Y}}} là {points[0].Distance(points[9])}");
            Console.WriteLine($"Khoảng cách giữa điểm 1 {{{points[0].X}, {points[0].Y}}} và điểm 3 {{{points[2].X}, {points[2].Y}}} là {points[0].Distance(points[2])}");
            Console.WriteLine();


            // tạo cụm
            List<Point> clusterPoint1 = new List<Point>();
            clusterPoint1.Add(points[0]);
            clusterPoint1.Add(points[1]);
            clusterPoint1.Add(points[2]);


            List<Point> clusterPoint2 = new List<Point>();
            clusterPoint1.Add(points[4]);
            clusterPoint1.Add(points[5]);
            clusterPoint2.Add(points[6]);


            Cluster cluster1 = new Cluster(clusterPoint1);
            Cluster cluster2 = new Cluster(clusterPoint2);

            Console.WriteLine($"Khoảng cách giữa hai cluster 1 và 2: {Cluster.Distance(cluster1, cluster2)}");


            Cluster mergeCluster = cluster1 + cluster2;
            Console.WriteLine($"Cluster sau khi hợp nhất: {mergeCluster}");
            Console.WriteLine();


            Console.WriteLine("Algorithm: ");
            HierarchicalClustering hierarchicalClustering = new HierarchicalClustering(points);

            for (int h = 3; h >=1; h--)
            {
                List<Cluster> clusters = hierarchicalClustering.Hierarchical_Clustering(h);
                Console.WriteLine($"Số cụm: {h}");
                for (int i = 0; i < clusters.Count; i++)
                {
                    Console.WriteLine($"Cụm {i + 1}: {clusters[i]}");
                }
                Console.WriteLine();
            }
        }
    }
}

/*
Một lớp Point trong hệ tọa độ Descartes 2 chiều gồm các thuộc tính: x, y. Một lớp Cluster chứa một List các Point.
1/ Xây dựng lớp Point.
2/ Bổ sung vào Point: ToString dạng A(x, y), distance tính khoảng cách giữa hai điểm theo Euclidean.
3/ Bổ sung vào lớp Cluster: ToString dạng {A(x, y), B(x, y), C(x, y)}
4/ Bổ sung phương thức distance cho CLuster để tính khoảng cách giữa các cụm theo single linkage (theo khoảng cách nhỏ nhất giữa các cặp điểm của hai cụm).
5/ Bổ sung operator + để hợp 2 Cluster
6/ Cài đặt thuật toán hierarchical clustering để phân cụm (với single linkage)
    - public List<Cluster> HierarchicalClustering()
7/ Triển khai kết quả trong hàm Main.
*/
