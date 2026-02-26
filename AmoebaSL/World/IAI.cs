using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Amoeba.World
{
    public interface IAI
    {
        string Name{get;}
        int PlayerNumber { get; set; }
        World world { get; set; }

        Point YourStep();
    }
}
