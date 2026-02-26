using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;

namespace Amoeba.World
{
    public class World //: System.Collections.Generic.IEnumerable<Point>
    {
        #region Events
        public event PointEventHandler WorldChanged;
        #endregion

        #region Properties
        public int Width { get; private set; }
        public int Height { get; private set; }
        private int [,] world;
        public int this[int x, int y]
        {
            get
            {
                if (x >= Width || y >= Height || x < 0 || y < 0)
                {
                    return -1;
                }
                return world[x, y];
            }
            internal set
            {
                if (x > Width || y > Height || x < 0 || y < 0)
                {
                    return;
                }
                world[x, y] = value;
                if (WorldChanged != null)
                {
                    WorldChanged(this, new PointEventArgs(x, y));
                }
            }
        }
        public int this[Point point]
        {
            get
            {
                return this[point.X, point.Y];
            }
            set
            {
                this[point.X, point.Y] = value;
            }
        }
        #endregion

        #region Constructor
        public World(int Width, int Height)
        {
            if (Width < 1 || Height < 1)
            {
                throw new Exception("Minimum world is 1*1");
            }
            this.Width = Width;
            this.Height = Height;
            world = new int[Width, Height];
        }
        #endregion

        #region Methods
        internal void Clear()
        {
            world = new int[Width, Height];
        }


        #endregion

        #region IEnumerable<T>
        public IEnumerable<Point> GetPoints
        {
            get
            {
                int X = 0;
                int Y = 0;
                while (true)
                {
                    if (X>=this.Width)
                    {
                        Y++;
                        X = 0;
                        if (Y>=this.Height)
                        {
                            yield break;
                        }
                    }
                    yield return new Point(X, Y, world[X, Y]);
                    X++;                    
                }
            }
        }
        #endregion

    }
}
