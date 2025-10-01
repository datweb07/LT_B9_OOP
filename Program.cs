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
            points.Add(new Point("A", 1, 1));
            points.Add(new Point("B", 1, 2));
            points.Add(new Point("C", 2, 1));
            points.Add(new Point("D", 5, 4));
            points.Add(new Point("E", 5, 5));
            points.Add(new Point("F", 6, 4));
            points.Add(new Point("G", 10, 8));
            points.Add(new Point("H", 10, 9));


            Console.WriteLine("Danh sách các Point: ");
            foreach (Point p in points)
            {
                Console.WriteLine(p.ToString());
            }
            Console.WriteLine();


            // khoảng cách giữa các điểm
            Console.WriteLine($"Khoảng cách giữa {points[4]} và {points[7]} là {points[4].Distance(points[7])}");
            Console.WriteLine($"Khoảng cách giữa {points[0]} và {points[2]} là {points[0].Distance(points[2])}");
            Console.WriteLine();


            // tạo cụm
            List<Point> clusterPoint1 = new List<Point>();
            clusterPoint1.Add(points[0]);
            clusterPoint1.Add(points[1]);
            clusterPoint1.Add(points[2]);


            List<Point> clusterPoint2 = new List<Point>();
            clusterPoint2.Add(points[4]);
            clusterPoint2.Add(points[5]);
            clusterPoint2.Add(points[6]);


            Cluster cluster1 = new Cluster(clusterPoint1);
            Cluster cluster2 = new Cluster(clusterPoint2);

            Console.WriteLine($"Cluster 1: {cluster1.ToString()}");
            Console.WriteLine($"Cluster 2: {cluster2.ToString()}");


            Console.WriteLine($"Khoảng cách giữa hai cluster 1 và 2: {Cluster.Distance(cluster1, cluster2)}");


            Cluster mergeCluster = cluster1 + cluster2;
            Console.WriteLine($"Cluster sau khi hợp nhất: {mergeCluster}");
            Console.WriteLine();


            Console.WriteLine("--- HIERARCHICAL CLUSTERING ---");
            HierarchicalClustering hierarchicalClustering = new HierarchicalClustering(points);
            Console.WriteLine($"Số điểm dữ liệu: {hierarchicalClustering.DataPoint.Count}");
            for (int i = 0; i < hierarchicalClustering.DataPoint.Count; i++)
            {
                Console.WriteLine($"{hierarchicalClustering.DataPoint[i]}");
            }

            Console.WriteLine();

            //for (int h = 3; h >= 1; h--)
            //{
            //    try
            //    {
            //        List<Cluster> clusters = hierarchicalClustering.Hierarchical_Clustering(h);
            //        Console.WriteLine($"Kết quả với {h} cụm:");
            //        for (int i = 0; i < clusters.Count; i++)
            //        {
            //            Console.WriteLine($"  Cụm {i + 1}: {clusters[i]}");
            //        }
            //        Console.WriteLine();
            //    }
            //    catch (Exception ex)
            //    {
            //        Console.WriteLine($"Lỗi khi tạo {h} cụm: {ex.Message}");
            //    }
            //}

            List<Cluster> clusters = hierarchicalClustering.Hierarchical_Clustering(3);
            Console.WriteLine($"Kết quả với {3} cụm:");
            for (int i = 0; i < clusters.Count; i++)
            {
                Console.WriteLine($"  Cụm {i + 1}: {clusters[i]}");
            }
            Console.WriteLine();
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
