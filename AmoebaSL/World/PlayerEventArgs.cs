using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Amoeba.World
{
    public class PlayerEventArgs : System.EventArgs
    {
        public int PlayerNr;
        public PlayerEventArgs()
        {
        }
        public PlayerEventArgs(int PlayerNr)
        {
            this.PlayerNr = PlayerNr;
        }
    }
}
