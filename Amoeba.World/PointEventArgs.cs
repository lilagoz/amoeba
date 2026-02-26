using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Amoeba.World
{
    public class PointEventArgs : System.EventArgs
    {
        public Point point;
        public List<Point> pointList;
        public PointEventArgs()
        {
        }
        public PointEventArgs(Point point)
        {
            this.point = point;
        }
        public PointEventArgs(int X, int Y)
        {
            point = new Point(X, Y);
        }
        public PointEventArgs(List<Point> pointList)
        {
            this.pointList = pointList;
        }
    }
}
