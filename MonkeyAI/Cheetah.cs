using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MonkeyAI
{
    public class Cheetah : Amoeba.World.IAI
    {
        private Random rnd = new Random((int)DateTime.Now.Ticks);

        public string Name
        {
            get { return "Cheetah"; }
        }

        public int PlayerNumber { get; set; }

        public Amoeba.World.World world { get; set; }

        public Amoeba.World.Point YourStep()
        {
            int x;
            int y;
            do
            {
                x = rnd.Next(world.Width);
                y = rnd.Next(world.Width);
            } while (world[x, y] > 0);

            if (Debug != null)
            {
                throw new NotImplementedException();
            }

            return new Amoeba.World.Point(x, y);
        }


        public event Amoeba.World.PointEventHandler Debug;
    }
}
