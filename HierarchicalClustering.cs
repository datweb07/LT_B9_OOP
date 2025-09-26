using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LT_B9_OOP
{
    public class HierarchicalClustering
    {
        public List<Point> DataPoint {  get; set; }

        public HierarchicalClustering(List<Point> points) 
        { 
            DataPoint = new List<Point>(); 

            for (int i = 0; i < points.Count; i++)
            {
                bool duplicate = false;
                for (int j = 0; j < DataPoint.Count; j++)
                {
                    if (points[i].Equals(DataPoint[j]))
                    {
                        duplicate = true;
                        break;
                    }
                }
                if (!duplicate)
                {
                    DataPoint.Add(points[i]);
                }
            }
        }

        public List<Cluster> Hierarchical_Clustering(int targetCluter = 1)
        {
            // bắt đầu với mỗi điểm là một cụm
            List<Cluster> clusters = new List<Cluster>();
            for (int i = 0; i < DataPoint.Count; i ++)
            {
                clusters.Add(new Cluster(DataPoint[i]));
            }

            while (clusters.Count > targetCluter)
            {
                // tìm hai cụm gần nhất
                double minDis = double.PositiveInfinity;
                int clusIndex1 = -1; int clusIndex2 = -1;

                for (int i = 0; i < clusters.Count; i ++)
                {
                    for (int j = i + 1; j < clusters.Count; j ++)
                    {
                        double temp = Cluster.Distance(clusters[i], clusters[j]);
                        if (temp < minDis)
                        {
                            minDis = temp;
                            clusIndex1 = i;
                            clusIndex2 = j;
                        }
                    }
                }

                // hợp nhất hai cụm gần nhất
                if (clusIndex1 >= 0 && clusIndex2 >= 0)
                {
                    Cluster mergeCluster = clusters[clusIndex1] + clusters[clusIndex2];

                    // xóa hai cụm cũ và thêm cụm mới
                    if (clusIndex1 < clusIndex2)
                    {
                        clusters.RemoveAt(clusIndex2);
                        clusters.RemoveAt(clusIndex1);
                    }
                    else
                    {
                        clusters.RemoveAt(clusIndex1);
                        clusters.RemoveAt(clusIndex2);
                    }
                    clusters.Add(mergeCluster);
                }
                else
                {
                    break; // không thể hợp nhất thêm
                }
            }
            return clusters;
        }
    }
}
