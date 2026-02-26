using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Amoeba.World;

namespace Amoeba.MI
{
    public class MI : Amoeba.World.IAI
    {
        private CalcProcess calcprocess = CalcProcess.BackgroundRadiation;
        private const double StartBase = 80;
        private const int BullsEye = 1000000;
        private const double BaseDecrace = 15;
        private const double HitWeight = 1D;
        private const double SpaceWeight = 0.8D;

        #region Constructor
        public MI()
        {
            DebugedPoints = new List<Point>();
        }
        #endregion

        #region Events
#if DEBUG
        public event Amoeba.World.PointEventHandler Debug;
#endif
        #endregion

        #region Privates
        List<Point> Possibilitys;
        #endregion
        
        #region Properties
        private Amoeba.World.World _world;
        public World.World world
        {
            get { return _world; }
            set 
            { 
                _world = value;
            }
        }
        public string Name
        {
            get { return "SzuperGábor"; }
        }
        public int PlayerNumber { get; set; }

        private Random rnd = new Random(DateTime.Now.Millisecond);
        public List<Point> DebugedPoints { get; set; }
        #endregion
        
        #region Methods

        private int HitCalculator(int Hit, int Space, double Base)
        {
            double result = 0;
            switch (calcprocess)
            {
                case CalcProcess.SuperPower:
                   result += (Hit > 0 ? Math.Pow(Base / 10, (Hit + 1)) : 0);
                   result += (Space > 0 ? Math.Pow(Base / 10, (Space)) : 0);
                   break;
                case CalcProcess.BackgroundRadiation:
                    result += Math.Pow(Base / 10, (Hit * HitWeight + Space * SpaceWeight) );
                    break;
                default:
                    break;
            }

            return (int)result;
        }
        private int HitCalculator(HitClass hit)
        {
            return HitCalculator(hit.Hit, hit.Space, hit.Base);
        }
        private bool ChechEnoughSpace(Point point, Point direction, int Scanned)
        {
            Point temppoint;
            int mustSpace = 4;
            temppoint = point + direction;
            while (world[temppoint] == Scanned || world[temppoint] == 0)
            {
                temppoint += direction;
                mustSpace--;
                if (mustSpace == 0)
                {
                    return true;
                }
            }

            direction = !direction;
            temppoint = point + direction;
            while (world[temppoint] == Scanned || world[temppoint] == 0)
            {
                temppoint += direction;
                mustSpace--;
                if (mustSpace == 0)
                {
                    return true;
                }
            }

            return false;
        }
        private int CalcBlockRecur(Point point, Point Direction, int Scanned, double Base, int Level, ref HitList hitlist, WarFare warfare, Direction direction)
        {
            Point temppoint;
            int e = 0, v = 0;
            int hit = 0;
            double tBase = Base;

            temppoint = point + Direction;
            while (world[temppoint] == Scanned)
            {
                e++;
                temppoint += Direction;
                if (world[temppoint] == 0)
                {
                    v++;
                    tBase -= BaseDecrace;
                    if (tBase > 1)
                    {
                        hit = CalcBlockRecur(temppoint, Direction, Scanned, tBase, Level + 1, ref hitlist, warfare, direction);
                    }
                }
            }
            if (e == 0 && world[temppoint] == 0 && Level == 0)
            {
                v++;
            }
            if (e>0 || v>0)
            {
                hitlist.Add(new HitClass(e, v, Base, Level, warfare, direction));
            }
            return 0; // reserved
        }
        private int CalcDir(Point point, HitList hitlist, Direction direction, WarFare warfare)
        {
            int scanned = 0;

//            HitList hitlist = new HitList();
            Point directionvector = null;
            #region init
            switch (direction)
            {
                case Direction.NS:
                    directionvector = new Point(0, 1);
                    break;
                case Direction.WE:
                    directionvector = new Point(1, 0);
                    break;
                case Direction.NESW:
                    directionvector = new Point(-1, 1);
                    break;
                case Direction.NWSE:
                    directionvector = new Point(1, 1);
                    break;
                default:
                    break;
            }
            #endregion
            #region WarFare
            if (warfare == WarFare.Attack)
            {
                if (world[point + directionvector] == PlayerNumber || world[point - directionvector] == PlayerNumber)
                {
                    scanned = PlayerNumber;
                }
                else
                {
                    return -1;
                }                
            }
            else if (warfare == WarFare.Defense)
            {
                scanned = world[point + directionvector];
                if (scanned <= 0 || scanned == PlayerNumber)
                {
                    scanned = world[point - directionvector];
                }
                if (scanned <= 0 || scanned == PlayerNumber)
                {
                    return -1;
                }
            }
            #endregion
            #region preprocessor
            if (!ChechEnoughSpace(point,directionvector,scanned))
            {
                return -2;
            }
            #endregion

            CalcBlockRecur(point, directionvector,  scanned, StartBase, 0, ref hitlist, warfare, direction);
            CalcBlockRecur(point, !directionvector, scanned, StartBase, 0, ref hitlist, warfare, direction);

            return 0;
        }
        public Point YourStep()
        {
            Possibilitys = new List<Point>();

            //int hit = 0;
            int hit = 0;
            int spc = 0;
            int iTmp = 0;
            int iAtt = 0;
            int iDef = 0;
            //Point NS = new Point(0, 1);
            //Point WE = new Point(1, 0);
            //Point NESW = new Point(-1, 1);
            //Point NWSE = new Point(1, 1);
            WarFare Dwarfare;
            HitList hitlist = new HitList();

            var cleararea = world.GetPoints.Where(a => a.Num == 0);
            #region Scan Area
            foreach (Point point in cleararea)
            {
                #region debug processes
#if DEBUG
                if (DebugedPoints.Where( p=> p.Equals(point) ).Count() > 0)
                {
                    iDef = 0;
                }
#endif
                #endregion
                #region Scan Position
                hitlist.Clear();
                foreach (WarFare warfare in Enum.GetValues(typeof(WarFare)))
                {
                    foreach (Direction SAdirection in Enum.GetValues(typeof(Direction)))
                    {
                        CalcDir(point, hitlist, SAdirection, warfare);
                    }
                }
                #endregion
                #region postprocessor
                iDef = 0;
                iAtt = 0;
                IEnumerable<IGrouping<Direction, HitClass>> PPList = hitlist.Where(d => d.warfare == WarFare.Attack).GroupBy(d => d.direction);
                foreach (IGrouping<Direction, HitClass> dirgroup in PPList)
                {
                    hit = dirgroup.Where(h => h.Level == 0).Sum(h => h.Hit);
                    spc = dirgroup.Where(h => h.Level == 0).Sum(h => h.Space);
                    if (hit >= 4)
                    {
                        iAtt = BullsEye;
                    }
                }
                #endregion
                #region Attack Defense Score Calculator
                foreach (WarFare warfare in Enum.GetValues(typeof(WarFare)))
                {
                    iTmp = 0;
                    IEnumerable<IGrouping<Direction,HitClass>> TmpList = hitlist.Where(d=>d.warfare == warfare).GroupBy(d=>d.direction);
                    foreach (IGrouping<Direction,HitClass> dirgroup in TmpList)
                    {
                        hit = dirgroup.Where(h => h.Level == 0).Sum(h => h.Hit);
                        spc = dirgroup.Where(h => h.Level == 0).Sum(h => h.Space);
                        iTmp += HitCalculator(hit, spc, StartBase);
                        var tobbi = dirgroup.Where(h => h.Level > 0);
                        foreach (HitClass item in tobbi )
                        {
                            iTmp += HitCalculator(item);
                        }
                    }
                    switch (warfare)
                    {
                        case WarFare.Attack:
                            iAtt += iTmp;
                            break;
                        case WarFare.Defense:
                            iDef += iTmp;
                            break;
                        default:
                            break;
                    }
                }


                #endregion
                
                if (iDef>0 || iAtt>0)
                {
                    Possibilitys.Add(new Point(point.X, point.Y, 0, iAtt, iDef));
                }
            }
            #endregion
            #region "judgement day"
            if (Possibilitys.Count() == 0)
            {
                //Cheetah begin
                Random rnd = new Random((int)DateTime.Now.Ticks);
                int x;
                int y;
                do
                {
                    x = rnd.Next(world.Width);
                    y = rnd.Next(world.Width);
                } while (world[x, y] > 0);

                Possibilitys.Add(new Point(x, y, 0, 1, 0));
            }
            
            int maxatt = Possibilitys.Max(d => d.Att);
            int maxdef = Possibilitys.Max(d => d.Def);
            IEnumerable<Point> BestPossibility;
            if (maxatt>=maxdef)
            {
                Dwarfare = WarFare.Attack;
                BestPossibility = Possibilitys.Where(d => d.Att == maxatt).OrderBy(d => d.Rnd).Take(1);
            }
            else
            {
                Dwarfare = WarFare.Defense;
                BestPossibility = Possibilitys.Where(d => d.Def == maxdef).OrderBy(d => d.Rnd).Take(1);
            }

            foreach (var item in BestPossibility)
            {
#if DEBUG
                if (Debug != null)
                {
                    Possibilitys[Possibilitys.IndexOf(item)].Num = ((int)Dwarfare) + 1;
                    Debug(this, new PointEventArgs(Possibilitys.ToList()));
                }
#endif               
                return item;
            }
            throw new Exception("Na ilyenkor mi a fasz van??");
            #endregion
        }

        #endregion



        public List<Point> possibilitys { get; set; }
    }
}
