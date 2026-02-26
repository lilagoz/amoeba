using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Amoeba.World
{
    public class Point
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Num { get; set; }
        public int Att { get; set; }
        public int Def { get; set; }
        public int Rnd { get; private set; }
        public Point()
        {
            Random rnd = new Random((int)DateTime.Now.Ticks);
            Rnd = rnd.Next(10000);
        }
        public Point(int x, int y) : this()
        {
            this.X = x;
            this.Y = y;
        }
        public Point(int x, int y, int Num)
            : this(x, y)
        {
            this.Num = Num;
        }
        public Point(int x, int y, int Num, int Att, int Def)
            : this(x, y, Num)
        {
            this.Att = Att;
            this.Def = Def;
        }
        public static Point operator +(Point a, Point b) 
        {
            return new Point(a.X + b.X, a.Y + b.Y, a.Num + b.Num); //
        }
        public static Point operator +(Point a, int b)
        {
            return new Point(a.X, a.Y, b);
        }
        public static Point operator -(Point a, Point b)
        {
            return new Point(a.X - b.X, a.Y - b.Y, a.Num - b.Num);//
        }
        public static Point operator *(Point a, Point b)
        {
            return new Point(a.X * b.X, a.Y * b.Y, a.Num * b.Num);//
        }
        public static Point operator !(Point a)
        {
            return new Point(a.X * -1, a.Y * -1, a.Num * -1);//
        }
        public override string ToString()
        {
            return string.Format("({0};{1})=(Att:{2} Def:{3} Num:{4}, Rnd:{5})", new object[] { X, Y, Att, Def, Num, Rnd});
        }

        public override bool Equals(object obj)
        {
            if (obj != null)
            {
                Point a = obj as Point;
                return (a.X == this.X && a.Y == this.Y) ? true : false;
            }
            return base.Equals(obj);
        }
        public override int GetHashCode()
        {
            return base.GetHashCode();
        }
    }
}
