using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.ServiceModel;

namespace Amoeba.World
{
    public class StoryTeller : IDisposable
    {
        public World world;
        private List<IAI> Players = new List<IAI>();
        private Thread threadGame;
        private bool isRunning = false;

        public event PlayerEventHandler Win;

        public StoryTeller(int Width, int Height)
        {
            world = new World(Width, Height);
        }

        #region Public Properties
        public string PlayerName(int PlayerNumber)
        {
            if ((PlayerNumber <= Players.Count + 1) && (PlayerNumber >= 1))
            {
                return Players[PlayerNumber - 1].Name;
            }
            return "Unknown";
        }
        #endregion

        #region Private Method
        private int CheckWinning(Point point)
        {
            if (point != null)
            {
                int player = world[point];
                int hit;
                Point NS = new Point(0, 1);
                Point WE = new Point(1, 0);
                Point NESW = new Point(-1, 1);
                Point NWSE = new Point(1, 1);
                #region ÉD    |   NS
                hit = CalcHit(point, NS, player);
                if (hit>=5)
                {
                    return player;
                }
                #endregion
                #region NyK   -   WE
                hit = CalcHit(point, WE, player);
                if (hit >= 5)
                {
                    return player;
                }
                #endregion
                #region ÉKDNy /   NESW
                hit = CalcHit(point, NESW, player);
                if (hit >= 5)
                {
                    return player;
                }
                #endregion
                #region ÉNyDK \   NWSE
                hit = CalcHit(point, NWSE, player);
                if (hit >= 5)
                {
                    return player;
                }
                #endregion
            }
            return 0;
        }
        private int CalcHit(Point point, Point direction, int player)
        {
            int hit = 1;
            Point temppoint;

            temppoint = point + direction;
            while (world[temppoint]==player)
            {
                hit++;
                temppoint += direction;
            }
            direction = !direction;
            temppoint = point + direction;
            while (world[temppoint] == player)
            {
                hit++;
                temppoint += direction;
            }

            return hit;
        }
        private void Game()
        {
            int CurrentPlayer = 0;
            int MaxPlayer = Players.Count;
            Point point = null;
            int winner = 0;
            while (winner==0 && isRunning)
            {
                point = Players[CurrentPlayer].YourStep();
                if (point != null)
                {
                    if (point.X >= 0 && point.X < world.Width && point.Y >= 0 && point.Y < world.Height)
                    {
                        if (world[point.X, point.Y] > 0)
                        {
                            throw new Exception("This cell is not empty.");
                        }
                        world[point.X, point.Y] = CurrentPlayer + 1;
                        CurrentPlayer = (CurrentPlayer == MaxPlayer - 1) ? 0 : CurrentPlayer + 1;
                    }
                    else
                    {
                        throw new Exception("Out of area.");
                    }
                    winner = CheckWinning(point);
                }
            }
            if (Win != null && winner > 0)
            {
                Win(this, new PlayerEventArgs(winner));
            }
        }
        private void ResetGame()
        {
            world.Clear();
        }
        private void LogGame(string log)
        {
            try
            {
                AmoebaSL.AmoebaLogSR.AmoebaLogServiceSoapClient cl = new AmoebaSL.AmoebaLogSR.AmoebaLogServiceSoapClient();
                cl.InsertLogAsync(log);
            }
            catch (Exception e)
            {
                string a = e.Message;
            }        
        }
        #endregion

        #region Public Methods
        public void AddPlayer(IAI Player)
        {
            Players.Add(Player);
            Player.world = this.world;
            Player.PlayerNumber = Players.IndexOf(Player) + 1;
        }
        public void BeginGameAsync()
        {
            isRunning = true;
            threadGame = new Thread(new ThreadStart(Game));
            threadGame.Start();
            LogGame("szia");
        }
        public void InterruptGameAsync()
        {
            isRunning = false;
            //if (threadGame!=null) threadGame.Interrupt();
        }
        #endregion

        public void Dispose()
        {
            world = null;
            isRunning = false;
            if (threadGame != null)
            {
                //threadGame.Interrupt();
                while (threadGame.IsAlive) ;
            }
        }
    }
}
