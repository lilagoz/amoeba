using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;


namespace Amoeba.GUI
{
    static class Program
    {
        static public Amoeba.World.StoryTeller storyTeller;
        static public GUIHID guihid;
        static public MI.MI mi;
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ResetUniverse();
            
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new GUI());
        }

        public static void ResetUniverse()
        {
            //if (storyTeller != null)
            //{
            //    storyTeller.Dispose();
            //    storyTeller = null;
            //}
            //if (guihid != null)
            //{
            //    guihid = null;
            //}
            //if (mi != null)
            //{
            //    mi = null;
            //}


            storyTeller = new World.StoryTeller(25, 25);
            guihid = new GUIHID();
            mi = new MI.MI();

            storyTeller.AddPlayer(guihid);
            storyTeller.AddPlayer( mi );
//            storyTeller.AddPlayer( new MI.MI() );
//            storyTeller.AddPlayer( new MI.MI() );
        }

    }
}
