using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Amoeba.MI
{
    public enum WarFare
    {
        Attack,
        Defense
    }
    enum CalcProcess
    {
        SuperPower,
        BackgroundRadiation
    }
    public enum Direction
    {
        NS,
        WE,
        NESW,
        NWSE
    }

    internal class HitList : List<HitClass>
    {
    }

    internal class HitClass
    {
        public int Hit { get; set; }
        public int Space { get; set; }
        public double Base { get; set; }
        public int Level { get; set; }
        public WarFare warfare { get; set; }
        public Direction direction { get; set; }
        public HitClass(int Hit, int Space, double Base, int Level, WarFare warfare, Direction direction)
        {
            this.Hit = Hit;
            this.Space = Space;
            this.Base = Base;
            this.Level = Level;
            this.warfare = warfare;
            this.direction = direction;
        }
        public static HitClass operator +(HitClass a, HitClass b)
        {
            return new HitClass(a.Hit + b.Hit, a.Space + b.Space, a.Base, a.Level, a.warfare, a.direction);
        }
        public override string ToString()
        {
            return string.Format("Hit:{0} Space:{1} Level:{2} Base:{3} WF:{4} Dir:{5}", new object[] { Hit, Space, Level, Base, warfare, direction });
        }
    }
}
