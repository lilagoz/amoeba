using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Amoeba.GUI
{
    public class GUIHID : Amoeba.World.IAI
    {
        public event Amoeba.World.PointEventHandler MustStep;
        public int PlayerNumber { get; set; }
        public string Name
        {
            get { return "Human Interface Device"; }
        }

        public World.World world { get; set; }

        public World.Point YourStep()
        {
            if (MustStep != null)
            {
                Amoeba.World.PointEventArgs result = new Amoeba.World.PointEventArgs();
                MustStep(this, result);
                return result.point;
            }
            if (Debug != null)
            {
                throw new NotImplementedException();
            }
            return null;
        }


        public event World.PointEventHandler Debug;
    }



}
